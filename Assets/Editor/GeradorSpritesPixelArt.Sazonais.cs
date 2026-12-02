using System.Collections.Generic;
using UnityEngine;

public static partial class GeradorSpritesPixelArt
{
    private static readonly Color32 ContornoEscuro = new Color32(27, 21, 37, 255); // #1B1525

    private static void GerarSpritesSazonaisEInimigos(bool sobrescrever)
    {
        GerarTileColisaoSolida(sobrescrever);
        GerarArvoresSazonais(sobrescrever);
        GerarArbustosSazonais(sobrescrever);
        GerarRochasSazonais(sobrescrever);
        GerarCristaisSazonais(sobrescrever);
        GerarDecoracoesSazonais(sobrescrever);
        GerarExtrasMecanicas(sobrescrever);
        GerarProjeteis(sobrescrever);
        GerarQuatroInimigosSazonais(sobrescrever);
    }

    private static void FillEllipse(Texture2D tex, float cx, float cy, float rx, float ry, Color32 cor)
    {
        int xMin = Mathf.Max(0, Mathf.FloorToInt(cx - rx));
        int xMax = Mathf.Min(tex.width - 1, Mathf.CeilToInt(cx + rx));
        int yMin = Mathf.Max(0, Mathf.FloorToInt(cy - ry));
        int yMax = Mathf.Min(tex.height - 1, Mathf.CeilToInt(cy + ry));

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
        // 1. Arvore_Verao.png (Palmeira tropical 32x32)
        {
            Texture2D tex = CriarTexturaLimpa(32, 32);
            Color32 trD = new Color32(138, 88, 46, 255);
            Color32 trL = new Color32(178, 122, 68, 255);
            Color32 frD = new Color32(46, 138, 52, 255);
            Color32 frM = new Color32(78, 186, 68, 255);
            Color32 frH = new Color32(132, 224, 92, 255);
            Color32 coco = new Color32(110, 66, 34, 255);

            for (int y = 3; y <= 19; y++)
            {
                int cx = 15 + Mathf.RoundToInt(Mathf.Sin((y - 3) * 0.2f) * 1.5f);
                FillRect(tex, cx - 1, y, 3, 1, (y % 3 == 0) ? trD : trL);
                SetPx(tex, cx - 1, y, trD);
            }
            // Folhas da palmeira em 5 arcos
            FillEllipse(tex, 9, 21, 6, 2, frM);
            FillEllipse(tex, 8, 22, 5, 1, frH);
            FillEllipse(tex, 23, 21, 6, 2, frM);
            FillEllipse(tex, 22, 22, 5, 1, frH);
            FillEllipse(tex, 16, 25, 6, 2, frM);
            FillEllipse(tex, 15, 26, 4, 1, frH);
            FillEllipse(tex, 11, 18, 4, 2, frD);
            FillEllipse(tex, 21, 18, 4, 2, frD);
            // Cocos
            FillEllipse(tex, 14, 19, 1.4f, 1.4f, coco);
            FillEllipse(tex, 18, 19, 1.4f, 1.4f, coco);

            AplicarContorno(tex, ContornoEscuro);
            SalvarTextura($"{PastaPixelArt}/Arvore_Verao.png", tex, sobrescrever);
        }

        // 2. Arvore_Outono.png (Bordo laranja/avermelhado 32x32)
        {
            Texture2D tex = CriarTexturaLimpa(32, 32);
            FillRect(tex, 14, 3, 4, 11, new Color32(126, 74, 42, 255));
            FillRect(tex, 15, 4, 2, 9, new Color32(162, 102, 58, 255));
            Color32 fD = new Color32(184, 58, 32, 255);
            Color32 fM = new Color32(232, 112, 36, 255);
            Color32 fH = new Color32(252, 184, 58, 255);
            FillEllipse(tex, 16, 18, 10, 9, fD);
            FillEllipse(tex, 12, 20, 6, 6, fM);
            FillEllipse(tex, 20, 19, 6, 6, fM);
            FillEllipse(tex, 16, 22, 7, 5, fM);
            FillEllipse(tex, 14, 24, 4, 3, fH);
            FillEllipse(tex, 19, 21, 3, 2, fH);
            AplicarContorno(tex, ContornoEscuro);
            SalvarTextura($"{PastaPixelArt}/Arvore_Outono.png", tex, sobrescrever);
        }

        // 3. Arvore_Inverno.png (Pinheiro com neve 32x32)
        {
            Texture2D tex = CriarTexturaLimpa(32, 32);
            FillRect(tex, 14, 2, 4, 7, new Color32(108, 68, 42, 255));
            Color32 pinD = new Color32(36, 98, 78, 255);
            Color32 pinL = new Color32(58, 138, 108, 255);
            Color32 neve = new Color32(236, 248, 255, 255);
            Color32 neveS = new Color32(184, 220, 245, 255);

            for (int tier = 0; tier < 3; tier++)
            {
                int yBase = 8 + tier * 6;
                int halfW = 10 - tier * 2;
                for (int dy = 0; dy < 8; dy++)
                {
                    int w = Mathf.Max(1, halfW - dy);
                    FillRect(tex, 16 - w, yBase + dy, w * 2, 1, (dy > 4) ? neve : (dy > 2 ? pinL : pinD));
                    if (dy == 4 && w > 2) FillRect(tex, 16 - w + 1, yBase + dy, w * 2 - 2, 1, neveS);
                }
            }
            FillRect(tex, 15, 26, 2, 3, neve);
            AplicarContorno(tex, ContornoEscuro);
            SalvarTextura($"{PastaPixelArt}/Arvore_Inverno.png", tex, sobrescrever);
        }

        // 4. Arvore_Vulcao.png (Árvore petrificada cinza com brasas laranjas 32x32)
        {
            Texture2D tex = CriarTexturaLimpa(32, 32);
            Color32 cinD = new Color32(94, 88, 102, 255);
            Color32 cinM = new Color32(128, 122, 138, 255);
            Color32 cinL = new Color32(162, 156, 174, 255);
            Color32 brasa = new Color32(255, 118, 32, 255);
            Color32 brasaH = new Color32(255, 206, 72, 255);

            FillRect(tex, 13, 3, 6, 14, cinD);
            FillRect(tex, 14, 4, 3, 12, cinM);
            // Galhos petrificados
            DrawLinePx(tex, 14, 15, 7, 23, cinM);
            DrawLinePx(tex, 15, 15, 8, 24, cinL);
            DrawLinePx(tex, 17, 15, 24, 22, cinM);
            DrawLinePx(tex, 16, 16, 23, 23, cinL);
            DrawLinePx(tex, 16, 17, 16, 26, cinM);
            FillEllipse(tex, 10, 22, 4, 3, cinD);
            FillEllipse(tex, 21, 21, 4, 3, cinD);
            FillEllipse(tex, 16, 24, 4, 3, cinM);
            // Brasas brilhantes
            SetPx(tex, 15, 9, brasa); SetPx(tex, 16, 10, brasaH);
            SetPx(tex, 9, 23, brasa); SetPx(tex, 10, 23, brasaH);
            SetPx(tex, 21, 21, brasa); SetPx(tex, 16, 25, brasaH);
            SetPx(tex, 15, 25, brasa);

            AplicarContorno(tex, ContornoEscuro);
            SalvarTextura($"{PastaPixelArt}/Arvore_Vulcao.png", tex, sobrescrever);
        }
    }

    private static void GerarArbustosSazonais(bool sobrescrever)
    {
        GerarParArbusto("Arbusto_Verao_Vazio.png", "Arbusto_Verao_Cheio.png",
            new Color32(46, 142, 54, 255), new Color32(82, 188, 68, 255), new Color32(138, 224, 96, 255),
            new Color32(255, 138, 32, 255), new Color32(255, 214, 98, 255), sobrescrever);

        GerarParArbusto("Arbusto_Outono_Vazio.png", "Arbusto_Outono_Cheio.png",
            new Color32(134, 78, 38, 255), new Color32(178, 108, 48, 255), new Color32(214, 148, 72, 255),
            new Color32(158, 52, 198, 255), new Color32(226, 136, 255, 255), sobrescrever);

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
            "................",
            "................"
        };
        string[] cheio = {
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
            "................",
            "................"
        };
        SalvarTexturaDeMapa(PastaPixelArt, nomeVazio, vazio, pal, sobrescrever);
        SalvarTexturaDeMapa(PastaPixelArt, nomeCheio, cheio, pal, sobrescrever);
    }

    private static void GerarRochasSazonais(bool sobrescrever)
    {
        // Rocha_Verao (arenítica clara), Rocha_Inverno (com gelo), Rocha_Vulcao (obsidiana com veios laranja)
        DesenharRocha24("Rocha_Verao.png",
            new Color32(182, 134, 82, 255), new Color32(218, 174, 114, 255), new Color32(246, 214, 158, 255),
            false, Color.clear, sobrescrever);

        DesenharRocha24("Rocha_Inverno.png",
            new Color32(106, 134, 168, 255), new Color32(152, 184, 216, 255), new Color32(232, 246, 255, 255),
            false, Color.clear, sobrescrever);

        DesenharRocha24("Rocha_Vulcao.png",
            new Color32(72, 64, 84, 255), new Color32(106, 98, 122, 255), new Color32(142, 132, 158, 255),
            true, new Color32(255, 116, 36, 255), sobrescrever);
    }

    private static void DesenharRocha24(
        string nome,
        Color32 baseD,
        Color32 baseM,
        Color32 brilho,
        bool temVeio,
        Color32 corVeio,
        bool sobrescrever)
    {
        Texture2D tex = CriarTexturaLimpa(24, 24);
        FillEllipse(tex, 12, 10, 8.2f, 6.2f, baseD);
        FillEllipse(tex, 11.5f, 11.5f, 7f, 4.8f, baseM);
        FillEllipse(tex, 9.5f, 13.5f, 4.2f, 2.2f, brilho);
        if (temVeio)
        {
            DrawLinePx(tex, 7, 11, 11, 9, corVeio);
            DrawLinePx(tex, 11, 9, 14, 12, corVeio);
            DrawLinePx(tex, 14, 12, 17, 8, corVeio);
            SetPx(tex, 11, 9, new Color32(255, 214, 88, 255));
        }
        AplicarContorno(tex, ContornoEscuro);
        SalvarTextura($"{PastaPixelArt}/{nome}", tex, sobrescrever);
    }

    private static void GerarCristaisSazonais(bool sobrescrever)
    {
        DesenharCristal24("Cristal_Verao.png",
            new Color32(204, 132, 24, 255), new Color32(255, 198, 48, 255), new Color32(255, 246, 158, 255), sobrescrever);
        DesenharCristal24("Cristal_Outono.png",
            new Color32(196, 82, 24, 255), new Color32(246, 142, 42, 255), new Color32(255, 224, 122, 255), sobrescrever);
        DesenharCristal24("Cristal_Inverno.png",
            new Color32(92, 184, 228, 255), new Color32(172, 232, 255, 255), new Color32(248, 254, 255, 255), sobrescrever);
        DesenharCristal24("Cristal_Vulcao.png",
            new Color32(192, 38, 32, 255), new Color32(255, 108, 38, 255), new Color32(255, 226, 98, 255), sobrescrever);
    }

    private static void DesenharCristal24(string nome, Color32 esc, Color32 med, Color32 bri, bool sobrescrever)
    {
        Texture2D tex = CriarTexturaLimpa(24, 24);
        // Ponta central alta
        for (int y = 4; y <= 20; y++)
        {
            int hw = y > 15 ? Mathf.Max(1, 20 - y) : 3;
            FillRect(tex, 12 - hw, y, hw, 1, bri);
            FillRect(tex, 12, y, hw, 1, med);
        }
        // Ponta esquerda
        for (int y = 4; y <= 14; y++)
        {
            int hw = y > 11 ? Mathf.Max(1, 14 - y) : 2;
            FillRect(tex, 7 - hw, y, hw, 1, med);
            FillRect(tex, 7, y, hw, 1, esc);
        }
        // Ponta direita
        for (int y = 4; y <= 15; y++)
        {
            int hw = y > 12 ? Mathf.Max(1, 15 - y) : 2;
            FillRect(tex, 17 - hw, y, hw, 1, med);
            FillRect(tex, 17, y, hw, 1, esc);
        }
        AplicarContorno(tex, ContornoEscuro);
        SalvarTextura($"{PastaPixelArt}/{nome}", tex, sobrescrever);
    }

    private static void GerarDecoracoesSazonais(bool sobrescrever)
    {
        // Decor_Concha.png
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

        // Decor_Lapide.png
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

        // Decor_Abobora.png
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

        // Decor_Estalagmite.png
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

        // Decor_Cranio.png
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
        // Tile_PonteQuebrada.png (16x16)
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

        // Tile_GeloEscorregadio.png (16x16)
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

        // Geiser_Inativo, Geiser_Aviso, Geiser_Erupcao (24x24)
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
        // Projetil_Osso.png (12x12)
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

        // Projetil_BolaFogo.png (12x12)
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

    private static void GerarQuatroInimigosSazonais(bool sobrescrever)
    {
        // 1. Inimigo_Escorpiao.png (32x32)
        {
            Texture2D tex = CriarTexturaLimpa(32, 32);
            Color32 corpD = new Color32(198, 72, 28, 255);
            Color32 corpM = new Color32(242, 138, 38, 255);
            Color32 corpH = new Color32(255, 206, 78, 255);
            Color32 olho = new Color32(255, 248, 178, 255);

            // Corpo e pernas
            FillEllipse(tex, 15, 11, 6, 4.5f, corpD);
            FillEllipse(tex, 15, 12, 5, 3.5f, corpM);
            FillEllipse(tex, 14, 13, 3, 1.8f, corpH);
            for (int i = -1; i <= 1; i++)
            {
                DrawLinePx(tex, 15 + i * 3, 8, 15 + i * 4, 5, corpD);
                DrawLinePx(tex, 15 + i * 3, 15, 15 + i * 4, 17, corpD);
            }
            // Pinças grandes na frente (esquerda/direita para leitura top-down)
            DrawLinePx(tex, 10, 13, 6, 17, corpM);
            FillEllipse(tex, 6, 18, 2.5f, 2f, corpH);
            DrawLinePx(tex, 20, 13, 24, 17, corpM);
            FillEllipse(tex, 24, 18, 2.5f, 2f, corpH);
            // Cauda curvada + ferrão brilhante no topo
            FillEllipse(tex, 16, 17, 2, 2, corpM);
            FillEllipse(tex, 17, 21, 2, 2, corpD);
            FillEllipse(tex, 16, 25, 2, 2, corpM);
            SetPx(tex, 14, 26, corpH); SetPx(tex, 13, 26, olho);
            // Olhos
            FillRect(tex, 12, 11, 2, 2, olho);
            FillRect(tex, 17, 11, 2, 2, olho);

            AplicarContorno(tex, ContornoEscuro);
            SalvarTextura($"{PastaPixelArt}/Inimigo_Escorpiao.png", tex, sobrescrever);
        }

        // 2. Inimigo_Esqueleto.png (32x32)
        {
            Texture2D tex = CriarTexturaLimpa(32, 32);
            Color32 capaD = new Color32(58, 48, 76, 255);
            Color32 capaM = new Color32(84, 72, 108, 255);
            Color32 osso = new Color32(246, 240, 224, 255);
            Color32 ossoS = new Color32(198, 188, 172, 255);
            Color32 olho = new Color32(255, 86, 62, 255);

            // Capa/manto e botas
            FillRect(tex, 11, 4, 3, 4, capaD);
            FillRect(tex, 18, 4, 3, 4, capaD);
            FillEllipse(tex, 16, 12, 5.5f, 6f, capaD);
            FillEllipse(tex, 16, 13, 4f, 4.5f, capaM);
            // Costelas
            FillRect(tex, 14, 10, 4, 5, ossoS);
            FillRect(tex, 15, 11, 2, 3, osso);
            // Crânio
            FillEllipse(tex, 16, 21, 5f, 4.5f, osso);
            FillRect(tex, 13, 19, 2, 2, ContornoEscuro);
            FillRect(tex, 17, 19, 2, 2, ContornoEscuro);
            SetPx(tex, 14, 20, olho); SetPx(tex, 18, 20, olho);
            FillRect(tex, 14, 17, 4, 1, ossoS);
            // Arco de osso lateral
            DrawLinePx(tex, 23, 8, 25, 14, osso);
            DrawLinePx(tex, 25, 14, 23, 20, osso);
            DrawLinePx(tex, 22, 9, 22, 19, ossoS);

            AplicarContorno(tex, ContornoEscuro);
            SalvarTextura($"{PastaPixelArt}/Inimigo_Esqueleto.png", tex, sobrescrever);
        }

        // 3. Inimigo_Espectro.png (32x32)
        {
            Texture2D tex = CriarTexturaLimpa(32, 32);
            Color32 geloD = new Color32(62, 168, 218, 235);
            Color32 geloM = new Color32(126, 224, 252, 235);
            Color32 geloH = new Color32(228, 252, 255, 245);
            Color32 olho = new Color32(255, 255, 255, 255);

            // Corpo fantasmagórico flutuante com cauda ondulada
            FillEllipse(tex, 16, 18, 6.5f, 7f, geloD);
            FillEllipse(tex, 16, 19, 5f, 5.5f, geloM);
            FillEllipse(tex, 15, 21, 3f, 3f, geloH);
            FillRect(tex, 10, 9, 3, 5, geloD);
            FillRect(tex, 15, 7, 3, 6, geloM);
            FillRect(tex, 19, 9, 3, 5, geloD);
            // Braços etéreos
            DrawLinePx(tex, 10, 17, 6, 14, geloM);
            DrawLinePx(tex, 22, 17, 26, 14, geloM);
            // Olhos brilhantes
            FillRect(tex, 13, 18, 2, 3, olho);
            FillRect(tex, 17, 18, 2, 3, olho);

            AplicarContorno(tex, new Color32(28, 68, 108, 255));
            SalvarTextura($"{PastaPixelArt}/Inimigo_Espectro.png", tex, sobrescrever);
        }

        // 4. Inimigo_GolemMagma.png (32x32)
        {
            Texture2D tex = CriarTexturaLimpa(32, 32);
            Color32 rochaD = new Color32(72, 66, 82, 255);
            Color32 rochaM = new Color32(108, 100, 122, 255);
            Color32 rochaH = new Color32(142, 134, 158, 255);
            Color32 lava = new Color32(255, 112, 28, 255);
            Color32 brasa = new Color32(255, 226, 84, 255);

            // Tronco largo e braços pesados
            FillEllipse(tex, 16, 15, 9.5f, 9.5f, rochaD);
            FillEllipse(tex, 16, 16, 8f, 8f, rochaM);
            FillEllipse(tex, 15, 19, 5f, 4f, rochaH);
            // Punhos robustos
            FillEllipse(tex, 6, 12, 3.5f, 4f, rochaD);
            FillEllipse(tex, 6, 13, 2.5f, 3f, rochaM);
            FillEllipse(tex, 26, 12, 3.5f, 4f, rochaD);
            FillEllipse(tex, 26, 13, 2.5f, 3f, rochaM);
            // Pernas atarracadas
            FillRect(tex, 10, 3, 4, 5, rochaD);
            FillRect(tex, 18, 3, 4, 5, rochaD);
            // Rachaduras de lava brilhante
            DrawLinePx(tex, 11, 14, 15, 12, lava);
            DrawLinePx(tex, 15, 12, 18, 15, lava);
            DrawLinePx(tex, 18, 15, 22, 13, lava);
            DrawLinePx(tex, 15, 12, 16, 8, brasa);
            SetPx(tex, 6, 12, lava); SetPx(tex, 26, 12, lava);
            // Olhos de brasa
            FillRect(tex, 12, 19, 3, 2, lava); SetPx(tex, 13, 20, brasa);
            FillRect(tex, 17, 19, 3, 2, lava); SetPx(tex, 18, 20, brasa);

            AplicarContorno(tex, ContornoEscuro);
            SalvarTextura($"{PastaPixelArt}/Inimigo_GolemMagma.png", tex, sobrescrever);
        }
    }
}
