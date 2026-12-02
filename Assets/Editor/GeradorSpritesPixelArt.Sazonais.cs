using System.Collections.Generic;
using UnityEngine;

public static partial class GeradorSpritesPixelArt
{
    private static readonly Color32 ContornoEscuro = new Color32(26, 21, 38, 255); // #1A1526

    private static void GerarSpritesSazonaisEInimigos(bool sobrescrever)
    {
        GerarTileColisaoSolida(sobrescrever);
        GerarArvoresSazonais(sobrescrever);
        GerarArbustosSazonais(sobrescrever);
        GerarRochasSazonais(sobrescrever);
        GerarCristaisSazonais(sobrescrever);
        GerarIngredientesSazonais(sobrescrever);
        GerarPontesNaturais(sobrescrever);
        GerarDecoracoesSazonais(sobrescrever);
        GerarExtrasMecanicas(sobrescrever);
        GerarProjeteis(sobrescrever);
    }

    private static void FillEllipse(Texture2D tex, float cx, float cy, float rx, float ry, Color32 cor)
    {
        int xMin = Mathf.Max(1, Mathf.FloorToInt(cx - rx));
        int xMax = Mathf.Min(tex.width - 2, Mathf.CeilToInt(cx + rx));
        int yMin = Mathf.Max(1, Mathf.FloorToInt(cy - ry));
        int yMax = Mathf.Min(tex.height - 2, Mathf.CeilToInt(cy + ry));

        for (int y = yMin; y <= yMax; y++)
        {
            for (int x = xMin; x <= xMax; x++)
            {
                float dx = (x - cx) / Mathf.Max(0.1f, rx);
                float dy = (y - cy) / Mathf.Max(0.1f, ry);
                if (dx * dx + dy * dy <= 1f) tex.SetPixel(x, y, cor);
            }
        }
    }

    private static void DrawLinePx(Texture2D tex, int x0, int y0, int x1, int y1, Color32 cor)
    {
        int steps = Mathf.Max(1, Mathf.Max(Mathf.Abs(x1 - x0), Mathf.Abs(y1 - y0)));
        for (int i = 0; i <= steps; i++)
        {
            float t = (float)i / steps;
            int x = Mathf.RoundToInt(Mathf.Lerp(x0, x1, t));
            int y = Mathf.RoundToInt(Mathf.Lerp(y0, y1, t));
            SetPx(tex, x, y, cor);
        }
    }

    private static void GerarTileColisaoSolida(bool sobrescrever)
    {
        Texture2D tex = CriarTexturaLimpa(16, 16);
        FillRect(tex, 0, 0, 16, 16, new Color32(42, 110, 166, 255));
        SalvarTextura($"{PastaPixelArt}/Tile_ColisaoSolida.png", tex, sobrescrever);
    }

    private static void GerarArvoresSazonais(bool sobrescrever)
    {
        // 1. Arvore_Primavera.png (32x32 grounded at y=2)
        {
            Texture2D tex = CriarTexturaLimpa(32, 32);
            Color32 trD = new Color32(98, 56, 32, 255);
            Color32 trM = new Color32(138, 84, 48, 255);
            Color32 trL = new Color32(174, 112, 66, 255);
            Color32 flD = new Color32(34, 108, 48, 255);
            Color32 flM = new Color32(58, 162, 66, 255);
            Color32 flL = new Color32(106, 208, 86, 255);
            Color32 flH = new Color32(162, 236, 118, 255);
            Color32 flor = new Color32(255, 168, 204, 255);

            // Tronco + raízes firmes na base (y = 2)
            FillRect(tex, 12, 2, 8, 2, trD);
            FillRect(tex, 13, 2, 6, 11, trM);
            FillRect(tex, 14, 3, 2, 9, trL);
            FillRect(tex, 17, 2, 2, 9, trD);

            // Copa frondosa em 4 camadas
            FillEllipse(tex, 16, 18, 11.5f, 9.5f, flD);
            FillEllipse(tex, 13, 19, 8f, 7f, flM);
            FillEllipse(tex, 20, 18, 7f, 6.5f, flM);
            FillEllipse(tex, 15, 22, 8.5f, 5.5f, flL);
            FillEllipse(tex, 12, 24, 4.5f, 3f, flH);
            // Flores sutis
            SetPx(tex, 10, 20, flor); SetPx(tex, 11, 20, flor);
            SetPx(tex, 18, 24, flor); SetPx(tex, 21, 17, flor);
            SetPx(tex, 14, 15, flor);

            AplicarContorno(tex, ContornoEscuro);
            SalvarTextura($"{PastaPixelArt}/Arvore_Primavera.png", tex, sobrescrever);
        }

        // 2. Arvore_Verao.png (Palmeira tropical estilizada 32x32, base y=2)
        {
            Texture2D tex = CriarTexturaLimpa(32, 32);
            Color32 trD = new Color32(118, 70, 36, 255);
            Color32 trM = new Color32(164, 106, 54, 255);
            Color32 trL = new Color32(204, 142, 78, 255);
            Color32 frD = new Color32(36, 118, 48, 255);
            Color32 frM = new Color32(68, 174, 62, 255);
            Color32 frL = new Color32(124, 218, 84, 255);
            Color32 frH = new Color32(178, 244, 124, 255);
            Color32 cocoD = new Color32(88, 48, 24, 255);
            Color32 cocoL = new Color32(138, 82, 42, 255);

            // Base de raízes na areia y=2 e tronco curvado segmentado
            FillRect(tex, 11, 2, 6, 2, trD);
            for (int y = 2; y <= 20; y++)
            {
                int cx = 13 + Mathf.RoundToInt(Mathf.Sin((y - 2) * 0.16f) * 2.5f);
                Color32 baseC = (y % 3 == 0) ? trD : trM;
                FillRect(tex, cx - 1, y, 4, 1, baseC);
                SetPx(tex, cx - 1, y, trL);
                SetPx(tex, cx + 2, y, trD);
            }
            // 5 folhas longas em arcos suaves
            FillEllipse(tex, 8, 21, 6.2f, 2.2f, frD);
            FillEllipse(tex, 8, 22, 5.4f, 1.5f, frM);
            FillEllipse(tex, 7, 23, 3.8f, 1.0f, frL);

            FillEllipse(tex, 24, 21, 6.0f, 2.2f, frD);
            FillEllipse(tex, 24, 22, 5.2f, 1.5f, frM);
            FillEllipse(tex, 23, 23, 3.5f, 1.0f, frL);

            FillEllipse(tex, 10, 17, 4.5f, 2.0f, frD);
            FillEllipse(tex, 22, 17, 4.5f, 2.0f, frD);

            FillEllipse(tex, 16, 25, 6.5f, 2.4f, frM);
            FillEllipse(tex, 15, 26, 5.0f, 1.5f, frL);
            FillEllipse(tex, 14, 27, 2.8f, 0.9f, frH);

            // 2 cocos sob a copa
            FillEllipse(tex, 13.5f, 19.5f, 1.7f, 1.7f, cocoD);
            SetPx(tex, 13, 20, cocoL);
            FillEllipse(tex, 17.5f, 19.5f, 1.7f, 1.7f, cocoD);
            SetPx(tex, 17, 20, cocoL);

            AplicarContorno(tex, ContornoEscuro);
            SalvarTextura($"{PastaPixelArt}/Arvore_Verao.png", tex, sobrescrever);
        }

        // 3. Arvore_Outono.png (Bordo frondoso dourado/laranja/carmesim + folhas na base y=2)
        {
            Texture2D tex = CriarTexturaLimpa(32, 32);
            Color32 trD = new Color32(94, 52, 30, 255);
            Color32 trM = new Color32(136, 78, 44, 255);
            Color32 trL = new Color32(168, 104, 58, 255);
            Color32 fD = new Color32(168, 44, 32, 255);
            Color32 fM = new Color32(226, 98, 34, 255);
            Color32 fL = new Color32(248, 162, 46, 255);
            Color32 fH = new Color32(255, 218, 92, 255);

            FillRect(tex, 12, 2, 8, 2, trD);
            FillRect(tex, 13, 2, 6, 11, trM);
            FillRect(tex, 14, 3, 2, 9, trL);
            FillRect(tex, 17, 2, 2, 9, trD);

            FillEllipse(tex, 16, 18, 11.5f, 9.5f, fD);
            FillEllipse(tex, 12, 19, 7.5f, 6.8f, fM);
            FillEllipse(tex, 20, 18, 7.2f, 6.2f, fM);
            FillEllipse(tex, 15, 22, 8.2f, 5.2f, fL);
            FillEllipse(tex, 13, 24, 4.5f, 2.8f, fH);
            // Folhinhas caídas na base
            SetPx(tex, 10, 2, fM); SetPx(tex, 11, 2, fL);
            SetPx(tex, 21, 2, fD); SetPx(tex, 20, 3, fM);

            AplicarContorno(tex, ContornoEscuro);
            SalvarTextura($"{PastaPixelArt}/Arvore_Outono.png", tex, sobrescrever);
        }

        // 4. Arvore_Inverno.png (Pinheiro 3 camadas com neve espessa, base y=2)
        {
            Texture2D tex = CriarTexturaLimpa(32, 32);
            Color32 trD = new Color32(84, 48, 30, 255);
            Color32 trM = new Color32(118, 72, 44, 255);
            Color32 pinD = new Color32(28, 86, 74, 255);
            Color32 pinM = new Color32(46, 124, 102, 255);
            Color32 pinL = new Color32(74, 156, 126, 255);
            Color32 nvD = new Color32(168, 208, 240, 255);
            Color32 nvM = new Color32(218, 238, 255, 255);
            Color32 nvH = new Color32(248, 252, 255, 255);

            FillRect(tex, 13, 2, 6, 7, trM);
            FillRect(tex, 16, 2, 3, 7, trD);

            for (int tier = 0; tier < 3; tier++)
            {
                int yBase = 7 + tier * 6;
                int halfW = 11 - tier * 2;
                for (int dy = 0; dy < 9; dy++)
                {
                    int w = Mathf.Max(1, halfW - dy);
                    for (int x = 16 - w; x < 16 + w; x++)
                    {
                        bool ladoEsq = x < 16;
                        Color32 c = dy >= 5 ? (ladoEsq ? nvH : nvM)
                                  : (dy == 4 ? nvD : (ladoEsq ? (dy > 1 ? pinL : pinM) : pinD));
                        SetPx(tex, x, yBase + dy, c);
                    }
                }
            }
            FillRect(tex, 15, 27, 2, 3, nvH);

            AplicarContorno(tex, ContornoEscuro);
            SalvarTextura($"{PastaPixelArt}/Arvore_Inverno.png", tex, sobrescrever);
        }

        // 5. Arvore_Vulcao.png (Petrificada cinza-carvão com rachaduras & folhas/brasas, base y=2)
        {
            Texture2D tex = CriarTexturaLimpa(32, 32);
            Color32 cD = new Color32(78, 72, 86, 255);
            Color32 cM = new Color32(114, 108, 126, 255);
            Color32 cL = new Color32(148, 140, 160, 255);
            Color32 brD = new Color32(224, 62, 24, 255);
            Color32 brM = new Color32(255, 132, 36, 255);
            Color32 brH = new Color32(255, 224, 92, 255);

            // Tronco largo retorcido com raízes no y=2
            FillRect(tex, 11, 2, 10, 3, cD);
            FillRect(tex, 13, 2, 6, 14, cM);
            FillRect(tex, 13, 3, 2, 12, cL);
            FillRect(tex, 17, 2, 2, 13, cD);

            // Galhos espessos + pequenas pontas incandescentes
            DrawLinePx(tex, 14, 14, 7, 22, cM); DrawLinePx(tex, 15, 14, 8, 23, cL);
            DrawLinePx(tex, 17, 14, 24, 21, cM); DrawLinePx(tex, 16, 15, 23, 22, cL);
            DrawLinePx(tex, 16, 16, 16, 25, cM);
            FillEllipse(tex, 8, 22, 4.2f, 3.2f, cD);
            FillEllipse(tex, 23, 21, 4.2f, 3.2f, cD);
            FillEllipse(tex, 16, 25, 4.8f, 3.5f, cM);

            // Rachaduras de brasa no tronco e faíscas nas pontas
            DrawLinePx(tex, 15, 4, 16, 11, brD);
            SetPx(tex, 15, 7, brM); SetPx(tex, 16, 9, brH);
            FillEllipse(tex, 8, 23, 1.5f, 1.2f, brM); SetPx(tex, 8, 23, brH);
            FillEllipse(tex, 23, 22, 1.5f, 1.2f, brM); SetPx(tex, 23, 22, brH);
            FillEllipse(tex, 16, 26, 2.0f, 1.4f, brM); SetPx(tex, 15, 26, brH);

            AplicarContorno(tex, ContornoEscuro);
            SalvarTextura($"{PastaPixelArt}/Arvore_Vulcao.png", tex, sobrescrever);
        }
    }

    private static void GerarArbustosSazonais(bool sobrescrever)
    {
        GerarParArbusto("Arbusto_Verao_Vazio.png", "Arbusto_Verao_Cheio.png",
            new Color32(42, 134, 52, 255), new Color32(78, 184, 64, 255), new Color32(138, 226, 94, 255),
            new Color32(255, 136, 30, 255), new Color32(255, 222, 108, 255), sobrescrever);

        GerarParArbusto("Arbusto_Outono_Vazio.png", "Arbusto_Outono_Cheio.png",
            new Color32(134, 78, 38, 255), new Color32(178, 108, 48, 255), new Color32(218, 152, 74, 255),
            new Color32(162, 52, 204, 255), new Color32(232, 146, 255, 255), sobrescrever);

        GerarParArbusto("Arbusto_Inverno_Vazio.png", "Arbusto_Inverno_Cheio.png",
            new Color32(58, 122, 148, 255), new Color32(118, 192, 224, 255), new Color32(236, 248, 255, 255),
            new Color32(32, 112, 242, 255), new Color32(168, 232, 255, 255), sobrescrever);

        GerarParArbusto("Arbusto_Vulcao_Vazio.png", "Arbusto_Vulcao_Cheio.png",
            new Color32(116, 104, 124, 255), new Color32(158, 146, 168, 255), new Color32(196, 184, 206, 255),
            new Color32(255, 92, 24, 255), new Color32(255, 232, 92, 255), sobrescrever);
    }

    private static void GerarParArbusto(
        string nomeVazio,
        string nomeCheio,
        Color32 folhaD,
        Color32 folhaM,
        Color32 folhaH,
        Color32 fruta,
        Color32 frutaBrilho,
        bool sobrescrever)
    {
        var pal = new Dictionary<char, Color32>
        {
            ['.'] = new Color32(0, 0, 0, 0),
            ['k'] = ContornoEscuro,
            ['d'] = folhaD,
            ['m'] = folhaM,
            ['h'] = folhaH,
            ['f'] = fruta,
            ['b'] = frutaBrilho,
        };
        string[] vazio = {
            "................",
            "................",
            "....kkkkkkkk....",
            "..kkhhhhhhhhkk..",
            ".khhmmmmmmmmhhk.",
            ".kmmmmmmmmmmmmk.",
            "khmmmmmmmmmmmmmk",
            "kmmmmmhhhhmmmmmk",
            "kmmmmmmmmmmmmmmd",
            "kmmmdddddddddddk",
            "kddddddddddddddk",
            ".kddddddddddddk.",
            ".kddddddddddddk.",
            "..kkkkkkkkkkkk..",
            "................",
            "................"
        };
        string[] cheio = {
            "................",
            "................",
            "....kkkkkkkk....",
            "..kkhhhhhhhhkk..",
            ".khhmmbfmmmmhhk.",
            ".kmmmmffmmmmmmk.",
            "khmmmmmmmmbfmmmk",
            "kmmbfmmmmmfmmmmk",
            "kmmffmmmmmmmmbmd",
            "kmmmdddddddmffdk",
            "kddddddddddddddk",
            ".kddddbfddddddk.",
            ".kddddffddddddk.",
            "..kkkkkkkkkkkk..",
            "................",
            "................"
        };
        SalvarTexturaDeMapa(PastaPixelArt, nomeVazio, vazio, pal, sobrescrever);
        SalvarTexturaDeMapa(PastaPixelArt, nomeCheio, cheio, pal, sobrescrever);
    }

    private static void GerarRochasSazonais(bool sobrescrever)
    {
        // Rocha 32x32 grounded at y=2 com facetas e base do bioma
        DesenharRocha32("Rocha_Verao.png",
            new Color32(166, 118, 68, 255), new Color32(208, 162, 102, 255),
            new Color32(236, 198, 134, 255), new Color32(252, 232, 178, 255),
            new Color32(242, 210, 139, 255), false, Color.clear, false, sobrescrever);

        DesenharRocha32("Rocha_Outono.png",
            new Color32(102, 102, 112, 255), new Color32(142, 144, 156, 255),
            new Color32(182, 184, 196, 255), new Color32(214, 216, 224, 255),
            new Color32(226, 118, 42, 255), false, Color.clear, true, sobrescrever);

        DesenharRocha32("Rocha_Inverno.png",
            new Color32(82, 108, 142, 255), new Color32(124, 156, 192, 255),
            new Color32(214, 236, 255, 255), new Color32(248, 252, 255, 255),
            new Color32(198, 226, 248, 255), false, Color.clear, false, sobrescrever);

        DesenharRocha32("Rocha_Vulcao.png",
            new Color32(58, 52, 72, 255), new Color32(88, 80, 106, 255),
            new Color32(124, 116, 144, 255), new Color32(158, 148, 178, 255),
            new Color32(114, 106, 126, 255), true, new Color32(255, 112, 32, 255), false, sobrescrever);
    }

    private static void DesenharRocha32(
        string nome,
        Color32 corD,
        Color32 corM,
        Color32 corL,
        Color32 corH,
        Color32 corBaseChao,
        bool veioLava,
        Color32 corVeio,
        bool musgoOutono,
        bool sobrescrever)
    {
        Texture2D tex = CriarTexturaLimpa(32, 32);
        // Base achatada encaixada no chão y=2
        FillEllipse(tex, 16, 5.5f, 11.5f, 3.6f, corD);
        FillEllipse(tex, 16, 11.5f, 11.2f, 9.2f, corD);
        FillEllipse(tex, 15, 13.0f, 9.6f, 7.6f, corM);
        FillEllipse(tex, 13.5f, 15.5f, 6.8f, 4.8f, corL);
        FillEllipse(tex, 12.0f, 17.8f, 3.6f, 2.0f, corH);
        // Sub-pedra lateral
        FillEllipse(tex, 24, 7.5f, 4.2f, 3.5f, corD);
        FillEllipse(tex, 23.5f, 8.5f, 3.0f, 2.4f, corM);

        // Detalhes na base encaixada
        FillRect(tex, 7, 2, 18, 2, corBaseChao);

        if (musgoOutono)
        {
            FillEllipse(tex, 11, 5, 3, 1.5f, new Color32(96, 146, 54, 255));
            SetPx(tex, 20, 4, new Color32(246, 172, 48, 255));
        }

        if (veioLava)
        {
            DrawLinePx(tex, 9, 13, 14, 10, corVeio);
            DrawLinePx(tex, 14, 10, 19, 14, corVeio);
            DrawLinePx(tex, 14, 10, 15, 5, new Color32(255, 224, 88, 255));
            SetPx(tex, 23, 8, corVeio);
        }

        AplicarContorno(tex, ContornoEscuro);
        SalvarTextura($"{PastaPixelArt}/{nome}", tex, sobrescrever);
    }

    private static void GerarCristaisSazonais(bool sobrescrever)
    {
        DesenharCristal32("Cristal_Verao.png",
            new Color32(146, 104, 62, 255), new Color32(198, 122, 22, 255),
            new Color32(255, 196, 46, 255), new Color32(255, 236, 128, 255), sobrescrever);

        DesenharCristal32("Cristal_Outono.png",
            new Color32(114, 82, 62, 255), new Color32(184, 52, 28, 255),
            new Color32(246, 132, 38, 255), new Color32(255, 214, 112, 255), sobrescrever);

        DesenharCristal32("Cristal_Inverno.png",
            new Color32(84, 118, 154, 255), new Color32(62, 168, 222, 255),
            new Color32(158, 232, 255, 255), new Color32(248, 254, 255, 255), sobrescrever);

        DesenharCristal32("Cristal_Vulcao.png",
            new Color32(74, 66, 86, 255), new Color32(178, 34, 34, 255),
            new Color32(255, 108, 32, 255), new Color32(255, 228, 102, 255), sobrescrever);
    }

    private static void DesenharCristal32(string nome, Color32 rochaBase, Color32 esc, Color32 med, Color32 bri, bool sobrescrever)
    {
        Texture2D tex = CriarTexturaLimpa(32, 32);
        Color32 branco = new Color32(255, 255, 255, 255);

        // Base rochosa firme em y=2
        FillEllipse(tex, 16, 5.2f, 10.5f, 3.2f, rochaBase);

        // Ponta central prismática alta (y=5..28)
        for (int y = 5; y <= 28; y++)
        {
            int hw = y > 21 ? Mathf.Max(1, (29 - y) / 2) : 4;
            FillRect(tex, 16 - hw, y, hw, 1, bri);
            FillRect(tex, 16, y, hw, 1, med);
            SetPx(tex, 16 + hw - 1, y, esc);
        }
        // Ponta esquerda inclinada
        for (int y = 5; y <= 19; y++)
        {
            int hw = y > 15 ? Mathf.Max(1, 20 - y) : 3;
            int cx = 9;
            FillRect(tex, cx - hw, y, hw, 1, med);
            FillRect(tex, cx, y, hw, 1, esc);
        }
        // Ponta direita inclinada
        for (int y = 5; y <= 21; y++)
        {
            int hw = y > 16 ? Mathf.Max(1, 21 - y) : 3;
            int cx = 22;
            FillRect(tex, cx - hw, y, hw, 1, med);
            FillRect(tex, cx, y, hw, 1, esc);
        }
        // Brilho especular branco nítido
        DrawLinePx(tex, 14, 14, 14, 22, branco);
        SetPx(tex, 8, 14, branco);
        SetPx(tex, 21, 15, branco);

        AplicarContorno(tex, ContornoEscuro);
        SalvarTextura($"{PastaPixelArt}/{nome}", tex, sobrescrever);
    }

    private static void GerarIngredientesSazonais(bool sobrescrever)
    {
        // 1. Outono: No_Raiz.png (28x28) + Drop_Raiz.png (16x16)
        {
            Texture2D tex = CriarTexturaLimpa(28, 28);
            Color32 terraD = new Color32(74, 46, 27, 255);
            Color32 terraM = new Color32(110, 71, 43, 255);
            Color32 raizD = new Color32(143, 82, 34, 255);
            Color32 raizM = new Color32(217, 138, 46, 255);
            Color32 raizH = new Color32(255, 210, 90, 255);
            Color32 folM = new Color32(82, 184, 62, 255);
            Color32 folH = new Color32(204, 244, 108, 255);

            FillEllipse(tex, 14, 5.2f, 10.5f, 3.2f, terraD);
            FillEllipse(tex, 14, 6.2f, 8.5f, 2.2f, terraM);
            FillEllipse(tex, 14, 11.5f, 4.5f, 4.5f, raizM);
            FillEllipse(tex, 13, 12.8f, 2.5f, 2.5f, raizH);
            DrawLinePx(tex, 11, 10, 7, 5, raizD);
            DrawLinePx(tex, 17, 10, 21, 5, raizD);
            DrawLinePx(tex, 14, 15, 14, 23, folM); SetPx(tex, 14, 24, folH);
            DrawLinePx(tex, 13, 15, 8, 21, folM); SetPx(tex, 8, 21, folH);
            DrawLinePx(tex, 15, 15, 20, 21, folM); SetPx(tex, 20, 21, folH);

            AplicarContorno(tex, ContornoEscuro);
            SalvarTextura($"{PastaPixelArt}/No_Raiz.png", tex, sobrescrever);

            var palDropRaiz = new Dictionary<char, Color32>
            {
                ['.'] = new Color32(0, 0, 0, 0), ['k'] = ContornoEscuro,
                ['h'] = new Color32(228, 255, 146, 255), ['l'] = new Color32(152, 230, 82, 255),
                ['g'] = new Color32(74, 182, 62, 255), ['y'] = raizH, ['a'] = raizM, ['b'] = raizD,
            };
            string[] dropRaiz = {
                "......kk.kk.....",".....khhkhhk....",".....kllkggk....","......kgggk.....",
                ".....kkyyykk....","....khyyyyayk...","....khyyyyyak...","...khyyayyyyabk.",
                "...kyyabkyyyabk.","...kyabk.kyyabk.","...kbbk..kbbabk.","....kk...kbbk...",
                ".........kbk....","..........k.....","................","................"
            };
            SalvarTexturaDeMapa(PastaPixelArt, "Drop_Raiz.png", dropRaiz, palDropRaiz, sobrescrever);
        }

        // 2. Verão: No_FlorSolar.png (28x28) + Drop_FlorSolar.png (16x16)
        {
            Texture2D tex = CriarTexturaLimpa(28, 28);
            Color32 folD = new Color32(42, 136, 52, 255);
            Color32 folL = new Color32(102, 206, 78, 255);
            Color32 petD = new Color32(238, 146, 28, 255);
            Color32 petM = new Color32(255, 212, 54, 255);
            Color32 petH = new Color32(255, 246, 158, 255);
            Color32 miolo = new Color32(182, 74, 24, 255);

            // Folhas na base y=2 e caule firme
            FillEllipse(tex, 9, 4.5f, 4.5f, 2.2f, folD);
            FillEllipse(tex, 19, 4.5f, 4.5f, 2.2f, folL);
            FillRect(tex, 13, 2, 2, 12, folD);
            // Pétalas radiantes
            FillEllipse(tex, 14, 17, 7.5f, 7.0f, petD);
            FillEllipse(tex, 14, 17, 6.0f, 5.5f, petM);
            FillEllipse(tex, 12, 19, 3.2f, 2.8f, petH);
            FillEllipse(tex, 14, 17, 2.8f, 2.6f, miolo);
            SetPx(tex, 13, 18, petH);

            AplicarContorno(tex, ContornoEscuro);
            SalvarTextura($"{PastaPixelArt}/No_FlorSolar.png", tex, sobrescrever);

            var palFlor = new Dictionary<char, Color32>
            {
                ['.'] = new Color32(0, 0, 0, 0), ['k'] = ContornoEscuro,
                ['h'] = petH, ['y'] = petM, ['o'] = petD, ['c'] = miolo, ['g'] = folD, ['l'] = folL,
            };
            string[] dropFlor = {
                ".....kkkkkk.....","...kkhyyyyhkk...","..khyyyooyyyhk..",".khyyoooccooyhk.",
                ".kyyooccccooyyk.",".kyyoochccooyyk.","..kyyoooccooyk..","...kkoyyyyokk...",
                ".....kkggkk.....","...kkllggllkk...","..kllggggggllk..","...kkkkggkkkk...",
                ".......kk.......","................","................","................"
            };
            SalvarTexturaDeMapa(PastaPixelArt, "Drop_FlorSolar.png", dropFlor, palFlor, sobrescrever);
        }

        // 3. Inverno: No_LotusGlacial.png (28x28) + Drop_LotusGlacial.png (16x16)
        {
            Texture2D tex = CriarTexturaLimpa(28, 28);
            Color32 nvB = new Color32(182, 218, 248, 255);
            Color32 petD = new Color32(54, 152, 224, 255);
            Color32 petM = new Color32(142, 224, 255, 255);
            Color32 petH = new Color32(240, 252, 255, 255);

            FillEllipse(tex, 14, 4.8f, 10f, 3.0f, nvB);
            FillEllipse(tex, 8, 11, 4.5f, 3.8f, petD);
            FillEllipse(tex, 20, 11, 4.5f, 3.8f, petD);
            FillEllipse(tex, 14, 14, 5.5f, 6.2f, petM);
            FillEllipse(tex, 14, 15, 3.0f, 4.2f, petH);

            AplicarContorno(tex, ContornoEscuro);
            SalvarTextura($"{PastaPixelArt}/No_LotusGlacial.png", tex, sobrescrever);

            var palLotus = new Dictionary<char, Color32>
            {
                ['.'] = new Color32(0, 0, 0, 0), ['k'] = ContornoEscuro,
                ['h'] = petH, ['m'] = petM, ['d'] = petD,
            };
            string[] dropLotus = {
                "......kkkk......",".....khhhhk.....","....khhmmhhk....",".kkkkhmmhhmkkkk.",
                "kddmhmmmmmmhmddk","kddmmhhhhhhmmddk",".kdddmmmmmmdddk.","..kddddmmddddk..",
                "...kkkkkkkkkk...","................","................","................",
                "................","................","................","................"
            };
            SalvarTexturaDeMapa(PastaPixelArt, "Drop_LotusGlacial.png", dropLotus, palLotus, sobrescrever);
        }

        // 4. Vulcânica: No_Enxofre.png (28x28) + Drop_Enxofre.png (16x16)
        {
            Texture2D tex = CriarTexturaLimpa(28, 28);
            Color32 basD = new Color32(72, 64, 84, 255);
            Color32 enxD = new Color32(204, 152, 22, 255);
            Color32 enxM = new Color32(248, 218, 46, 255);
            Color32 enxH = new Color32(255, 252, 168, 255);
            Color32 fum = new Color32(255, 198, 92, 220);

            FillEllipse(tex, 14, 5.0f, 10.5f, 3.2f, basD);
            // Aglomerado cristalino amarelo-enxofre
            FillRect(tex, 9, 6, 4, 8, enxD);
            FillRect(tex, 12, 6, 5, 13, enxM);
            FillRect(tex, 13, 12, 2, 6, enxH);
            FillRect(tex, 16, 6, 4, 9, enxD);
            SetPx(tex, 17, 13, enxM);
            // Fumaça leve
            SetPx(tex, 13, 22, fum); SetPx(tex, 15, 24, enxH);

            AplicarContorno(tex, ContornoEscuro);
            SalvarTextura($"{PastaPixelArt}/No_Enxofre.png", tex, sobrescrever);

            var palEnx = new Dictionary<char, Color32>
            {
                ['.'] = new Color32(0, 0, 0, 0), ['k'] = ContornoEscuro,
                ['h'] = enxH, ['y'] = enxM, ['d'] = enxD,
            };
            string[] dropEnx = {
                "......kkkk......",".....khhhhk.....","....khyyyyhk....","..kkhyyyyyyhkk..",
                ".khyyyyddyyyyhk.",".kyyyddddddyyyk.",".kddyyyyyyyyddk.","..kddddddddddk..",
                "...kkkkkkkkkk...","................","................","................",
                "................","................","................","................"
            };
            SalvarTexturaDeMapa(PastaPixelArt, "Drop_Enxofre.png", dropEnx, palEnx, sobrescrever);
        }
    }

    private static void GerarPontesNaturais(bool sobrescrever)
    {
        // Madeira H (tábuas verticais, corrimão topo/baixo) e V (tábuas horizontais, corrimão esq/dir)
        var palMad = new Dictionary<char, Color32>
        {
            ['.'] = new Color32(0, 0, 0, 0), ['k'] = ContornoEscuro,
            ['h'] = new Color32(204, 152, 88, 255), ['m'] = new Color32(166, 114, 58, 255), ['d'] = new Color32(118, 74, 34, 255),
        };
        string[] madH = {
            "kkkkkkkkkkkkkkkk","hhhhhhhhhhhhhhhh","mmmmmmmmmmmmmmmm","dddddddddddddddd",
            "mhmdmhmdmhmdmhmd","mmmdmmmdmmmdmmmd","mhmdmhmdmhmdmhmd","mmmdmmmdmmmdmmmd",
            "mhmdmhmdmhmdmhmd","mmmdmmmdmmmdmmmd","mhmdmhmdmhmdmhmd","mmmmmmmmmmmmmmmm",
            "dddddddddddddddd","hhhhhhhhhhhhhhhh","mmmmmmmmmmmmmmmm","kkkkkkkkkkkkkkkk"
        };
        string[] madV = {
            "khmmdmmmmmmddmhk","khmmdmmmmmmddmhk","khmmdhhhhhhddmhk","khmmdmmmmmmddmhk",
            "khmmddddddddmhhk","khmmdmmmmmmddmhk","khmmdhhhhhhddmhk","khmmdmmmmmmddmhk",
            "khmmddddddddmhhk","khmmdmmmmmmddmhk","khmmdhhhhhhddmhk","khmmdmmmmmmddmhk",
            "khmmddddddddmhhk","khmmdmmmmmmddmhk","khmmdhhhhhhddmhk","khmmdmmmmmmddmhk"
        };
        SalvarTexturaDeMapa(PastaPixelArt, "Tile_PonteMadeira_H.png", madH, palMad, sobrescrever);
        SalvarTexturaDeMapa(PastaPixelArt, "Tile_PonteMadeira_V.png", madV, palMad, sobrescrever);

        // Pedra H e V
        var palPed = new Dictionary<char, Color32>
        {
            ['.'] = new Color32(0, 0, 0, 0), ['k'] = ContornoEscuro,
            ['h'] = new Color32(198, 192, 212, 255), ['m'] = new Color32(154, 146, 168, 255), ['d'] = new Color32(102, 94, 116, 255),
        };
        string[] pedV = {
            "khmmdmmmmmmddmhk","khmmdhhhhhhddmhk","khmmdmmmmmmddmhk","khmmddddddddmhhk",
            "khmmdmmkmmdmmdhk","khmmdhhkhhdmmdhk","khmmdmmkmmddddhk","khmmdmmkmmmmddhk",
            "khmmddddddddmhhk","khmmdmmmmmmddmhk","khmmdhhhhhhddmhk","khmmdmmkmmmmddhk",
            "khmmdmmkmmddddhk","khmmdhhkhhdmmdhk","khmmdmmmmmmddmhk","khmmddddddddmhhk"
        };
        SalvarTexturaDeMapa(PastaPixelArt, "Tile_PontePedra_H.png", madH, palPed, sobrescrever);
        SalvarTexturaDeMapa(PastaPixelArt, "Tile_PontePedra_V.png", pedV, palPed, sobrescrever);

        // Pontas de ponte quebrada (Esq, Dir, Cima, Baixo) com água visível onde quebrou
        string[] pontaEsq = {
            "kkkkkkkk........","hhhhhhhhkkk.....","mmmmmmmm........","ddddddddkkk.....",
            "mhmdmhmdmhmd....","mmmdmmmdmm......","mhmdmhmdmhmdk...","mmmdmmmdmm......",
            "mhmdmhmdmhmd....","mmmdmmmdmmm.....","mhmdmhmdm.......","mmmmmmmmkkk.....",
            "dddddddd........","hhhhhhhhkk......","mmmmmmmm........","kkkkkkkk........"
        };
        string[] pontaDir = {
            "........kkkkkkkk",".....kkkhhhhhhhh","........mmmmmmmm",".....kkkdddddddd",
            "....mhmdmhmdmhmd","......mmmdmmmdmm","...kmhmdmhmdmhmd","......mmmdmmmdmm",
            "....mhmdmhmdmhmd",".....mmmmdmmmdmm",".......mdmhmdmhm",".....kkkmmmmmmmm",
            "........dddddddd","......kkhhhhhhhh","........mmmmmmmm","........kkkkkkkk"
        };
        string[] pontaCima = {
            "khmmdmmmmmmddmhk","khmmdhhhhhhddmhk","khmmdmmmmmmddmhk","khmmddddddddmhhk",
            "khmmdmmmmmmddmhk","khmmdhhhhhhddmhk","khmm.mmmm..ddmhk","khmm..mm...ddmhk",
            "kh....m.....dmhk","k............mhk","................","................",
            "................","................","................","................"
        };
        string[] pontaBaixo = {
            "................","................","................","................",
            "................","k............mhk","kh....m.....dmhk","khmm..mm...ddmhk",
            "khmm.mmmm..ddmhk","khmmdhhhhhhddmhk","khmmdmmmmmmddmhk","khmmddddddddmhhk",
            "khmmdmmmmmmddmhk","khmmdhhhhhhddmhk","khmmdmmmmmmddmhk","khmmddddddddmhhk"
        };
        SalvarTexturaDeMapa(PastaPixelArt, "PonteQuebrada_PontaEsq.png", pontaEsq, palMad, sobrescrever);
        SalvarTexturaDeMapa(PastaPixelArt, "PonteQuebrada_PontaDir.png", pontaDir, palMad, sobrescrever);
        SalvarTexturaDeMapa(PastaPixelArt, "PonteQuebrada_PontaCima.png", pontaCima, palMad, sobrescrever);
        SalvarTexturaDeMapa(PastaPixelArt, "PonteQuebrada_PontaBaixo.png", pontaBaixo, palMad, sobrescrever);
    }

    private static void GerarDecoracoesSazonais(bool sobrescrever)
    {
        var palConcha = new Dictionary<char, Color32>
        {
            ['.'] = new Color32(0, 0, 0, 0), ['k'] = ContornoEscuro,
            ['h'] = new Color32(255, 238, 212, 255), ['m'] = new Color32(246, 198, 168, 255), ['d'] = new Color32(204, 138, 114, 255),
        };
        string[] concha = {
            "................","................","......kkkk......","....kkhhhhkk....",
            "...khhmhhmhhk...","..khhmmhhmmhhk..","..khdmhddmdmdk..","..kddmmddmmddk..",
            "...kddddddddk...","....kddmmddk....",".....kkkkkk.....","................",
            "................","................","................","................"
        };
        SalvarTexturaDeMapa(PastaPixelArt, "Decor_Concha.png", concha, palConcha, sobrescrever);

        var palLapide = new Dictionary<char, Color32>
        {
            ['.'] = new Color32(0, 0, 0, 0), ['k'] = ContornoEscuro,
            ['h'] = new Color32(198, 204, 214, 255), ['m'] = new Color32(148, 154, 166, 255), ['d'] = new Color32(98, 102, 114, 255),
        };
        string[] lapide = {
            "................",".....kkkkkk.....","....khhhhhhk....","...khhmmmmhhk...",
            "...khmmddmmhk...","...khmddddmhk...","...khmmddmmhk...","...khmmddmmhk...",
            "...kmmmmmmmmk...","...kmddddddmk...","..kddddddddddk..","..kkkkkkkkkkkk..",
            "................","................","................","................"
        };
        SalvarTexturaDeMapa(PastaPixelArt, "Decor_Lapide.png", lapide, palLapide, sobrescrever);

        var palAbob = new Dictionary<char, Color32>
        {
            ['.'] = new Color32(0, 0, 0, 0), ['k'] = ContornoEscuro,
            ['g'] = new Color32(78, 152, 48, 255), ['h'] = new Color32(255, 192, 68, 255),
            ['m'] = new Color32(242, 126, 32, 255), ['d'] = new Color32(188, 76, 22, 255),
        };
        string[] abobora = {
            "................",".......kk.......","......kggk......","....kkkggkkk....",
            "..kkhhmmmmhhkk..",".khhmmhmmhmmhhk.",".khmddmhhmdmmhk.",".khmddmhhmdmmdk.",
            ".kdmddmhhmdmmdd.","..kdmddmmddmmdk.","...kkkkkkkkkkk..","................",
            "................","................","................","................"
        };
        SalvarTexturaDeMapa(PastaPixelArt, "Decor_Abobora.png", abobora, palAbob, sobrescrever);

        var palEst = new Dictionary<char, Color32>
        {
            ['.'] = new Color32(0, 0, 0, 0), ['k'] = ContornoEscuro,
            ['h'] = new Color32(242, 252, 255, 255), ['m'] = new Color32(162, 224, 252, 255), ['d'] = new Color32(92, 168, 214, 255),
        };
        string[] estalag = {
            ".......kk.......","......khhk......","......khmhk.....",".....khmmdk.....",
            "...kkkhmmdk.....","..khhkhmmdk.kk..","..khmhhmmdkkhhk.","..khmddmmdkhmhk.",
            ".khmddmmmdkhmmd.",".kdmddmmmmddmmd.","..kkkkkkkkkkkk..","................",
            "................","................","................","................"
        };
        SalvarTexturaDeMapa(PastaPixelArt, "Decor_Estalagmite.png", estalag, palEst, sobrescrever);

        var palCranio = new Dictionary<char, Color32>
        {
            ['.'] = new Color32(0, 0, 0, 0), ['k'] = ContornoEscuro,
            ['h'] = new Color32(244, 238, 224, 255), ['m'] = new Color32(204, 196, 182, 255), ['d'] = new Color32(52, 42, 56, 255),
        };
        string[] cranio = {
            "................","....kkkkkkkk....","...khhhhhhhhk...","..khhhhhhhhhhk..",
            "..khhddhhddhhk..","..khhddhhddhhk..","..khhhhddhhhhk..","...kmmddddmmk...",
            "...kmmmmmmmmk...","....kkmkmkmk....",".....kkkkkk.....","................",
            "................","................","................","................"
        };
        SalvarTexturaDeMapa(PastaPixelArt, "Decor_Cranio.png", cranio, palCranio, sobrescrever);
    }

    private static void GerarExtrasMecanicas(bool sobrescrever)
    {
        var palPonteQ = new Dictionary<char, Color32>
        {
            ['.'] = new Color32(0, 0, 0, 0), ['k'] = ContornoEscuro,
            ['l'] = new Color32(186, 134, 78, 255), ['m'] = new Color32(146, 98, 52, 255), ['d'] = new Color32(102, 66, 34, 255),
        };
        string[] ponteQ = {
            "kkkkkkkkkkkkkkkk","llllllllllllllll","dddddddddddddddd","mmkmmmm..mmkmmmm",
            "dmkdmmm..dmkmmmm","mmkmmmm..mmkmdmm","..k..kk..ddkdddd","................",
            ".........kk..kk.","mmkmm....mmkmmmm","dmkdd....dmkdmmm","kkkkkkkkkkkkkkkk",
            "dddddddddddddddd","llllllllllllllll","mmmmmmmmmmmmmmmm","kkkkkkkkkkkkkkkk"
        };
        SalvarTexturaDeMapa(PastaPixelArt, "Tile_PonteQuebrada.png", ponteQ, palPonteQ, sobrescrever);

        var palGelo = new Dictionary<char, Color32>
        {
            ['a'] = new Color32(142, 212, 248, 255), ['m'] = new Color32(178, 232, 255, 255), ['h'] = new Color32(236, 252, 255, 255),
        };
        string[] geloEsc = {
            "aaahhaaaaaaaaaaa","aahhaaaaaammmmaa","ahhaaaaaammhhmaa","aaaaaaaaaaaaaaaa",
            "aaammmmaaaaaaaaa","aammhhmaaaaaahha","aaammaaaaaaahhaa","aaaaaaaaaaaaaaaa",
            "aaaaaaaahhaaaaaa","aaaaaaahhaaaaamm","aaaaaaaaaaaaammh","aaaaaaaaaaaaaaaa",
            "aahhaaaaaaaaaaaa","ahhaaaaammmmaaaa","aaaaaaaaammmaaaa","aaaaaaaaaaaaaaaa"
        };
        SalvarTexturaDeMapa(PastaPixelArt, "Tile_GeloEscorregadio.png", geloEsc, palGelo, sobrescrever);

        DesenharGeiser("Geiser_Inativo.png", false, false, sobrescrever);
        DesenharGeiser("Geiser_Aviso.png", true, false, sobrescrever);
        DesenharGeiser("Geiser_Erupcao.png", true, true, sobrescrever);
    }

    private static void DesenharGeiser(string nome, bool aviso, bool erupcao, bool sobrescrever)
    {
        Texture2D tex = CriarTexturaLimpa(24, 24);
        Color32 pedraD = new Color32(78, 72, 88, 255);
        Color32 pedraM = new Color32(118, 110, 130, 255);
        Color32 centro = aviso ? new Color32(255, 128, 32, 255) : new Color32(42, 34, 48, 255);

        FillEllipse(tex, 12, 7, 8, 4.5f, pedraD);
        FillEllipse(tex, 12, 8, 7, 3.5f, pedraM);
        FillEllipse(tex, 12, 8.5f, 4, 2f, centro);

        if (aviso && !erupcao)
        {
            FillEllipse(tex, 12, 11, 2.5f, 1.5f, new Color32(255, 210, 82, 255));
        }
        if (erupcao)
        {
            FillRect(tex, 9, 9, 6, 13, new Color32(255, 112, 28, 255));
            FillRect(tex, 10, 9, 4, 14, new Color32(255, 206, 68, 255));
            FillEllipse(tex, 12, 21, 5, 2.5f, new Color32(255, 244, 152, 255));
        }

        AplicarContorno(tex, ContornoEscuro);
        SalvarTextura($"{PastaPixelArt}/{nome}", tex, sobrescrever);
    }

    private static void GerarProjeteis(bool sobrescrever)
    {
        var palOsso = new Dictionary<char, Color32>
        {
            ['.'] = new Color32(0, 0, 0, 0), ['k'] = ContornoEscuro,
            ['w'] = new Color32(248, 244, 232, 255), ['s'] = new Color32(204, 196, 182, 255),
        };
        string[] osso = {
            "............","............","..kk....kk..",".kwwk..kwwk.",
            ".kwwkkkkwwk.","..kwwwwwwk..","..kssssssk..",".ksskkkkssk.",
            ".kssk..kssk.","..kk....kk..","............","............"
        };
        SalvarTexturaDeMapa(PastaPixelArt, "Projetil_Osso.png", osso, palOsso, sobrescrever);

        var palFogo = new Dictionary<char, Color32>
        {
            ['.'] = new Color32(0, 0, 0, 0), ['k'] = ContornoEscuro,
            ['r'] = new Color32(236, 68, 24, 255), ['o'] = new Color32(255, 146, 32, 255), ['y'] = new Color32(255, 236, 112, 255),
        };
        string[] fogo = {
            "....kkkk....","..kkrrrrkk..",".krrrooorrk.","krrrooyyoork",
            "krooyyyyyork","kroyyyyyyoyk","krooyyyyyork","krrrooyyyork",
            ".krrooooork.","..kkrrrrkk..","....kkkk....","............"
        };
        SalvarTexturaDeMapa(PastaPixelArt, "Projetil_BolaFogo.png", fogo, palFogo, sobrescrever);
    }
}
