using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

public static partial class GeradorSpritesPixelArt
{
    private const string PastaPixelArt = "Assets/Sprites/PixelArt";
    private const string PastaUI = "Assets/Sprites/UI";

    [MenuItem("Alquimista/Gerar Sprites Pixel Art")]
    public static void GerarTodosMenu()
    {
        GerarTodos(true);
        Debug.Log("[GeradorSpritesPixelArt] Sprites pixel art e UI gerados e importados com sucesso!");
    }

    public static void GerarTodos(bool sobrescrever = false)
    {
        if (!Directory.Exists(PastaPixelArt)) Directory.CreateDirectory(PastaPixelArt);
        if (!Directory.Exists(PastaUI)) Directory.CreateDirectory(PastaUI);

        GerarAlquimista32(sobrescrever);
        GerarArbustos(sobrescrever);
        GerarSlime(sobrescrever);
        GerarSombraOval(sobrescrever);
        GerarTilesIlha(sobrescrever);
        GerarParticulaBrilho(sobrescrever);
        GerarFerramentas24EEfeitos(sobrescrever);
        GerarDropsColetaveis(sobrescrever);
        GerarFendaAnimada32(sobrescrever);
        GerarDecoracoes(sobrescrever);
        GerarSpritesUI(sobrescrever);
        GerarSpritesRaiz(sobrescrever);
        GerarTilesSazonais(sobrescrever);
        GerarSpritesSazonaisEInimigos(sobrescrever);
        GerarPersonagensEInimigosAnimados(sobrescrever);

        AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
        ConfigurarImportacaoTodos();
    }

    private static void ConfigurarImportacaoTodos()
    {
        // Sprites de jogo em Assets/Sprites/PixelArt
        string[] arquivosJogo = Directory.GetFiles(PastaPixelArt, "*.png");
        foreach (string caminhoSistema in arquivosJogo)
        {
            string caminhoAsset = caminhoSistema.Replace("\\", "/");
            string nome = Path.GetFileNameWithoutExtension(caminhoAsset);
            float ppu = 16f;
            if (nome.StartsWith("Alquimista_") ||
                nome.StartsWith("Ferramenta_") ||
                nome.StartsWith("Fenda_Elemental") ||
                nome.StartsWith("No_") ||
                nome.StartsWith("Arvore_") ||
                nome.StartsWith("Rocha_") ||
                nome.StartsWith("Cristal_") ||
                nome.StartsWith("Inimigo_") ||
                nome.StartsWith("Geiser_") ||
                nome.StartsWith("Escorpiao_") ||
                nome.StartsWith("Esqueleto_") ||
                nome.StartsWith("Espectro_") ||
                nome.StartsWith("GolemMagma_") ||
                nome == "Slime_0" || nome == "Slime_1" || nome == "Slime_2")
            {
                ppu = 24f;
            }
            ConfigurarImporter(caminhoAsset, ppu, Vector4.zero);
        }

        // Sprites de UI em Assets/Sprites/UI (com 9-slice borders onde aplicável)
        string[] arquivosUI = Directory.GetFiles(PastaUI, "*.png");
        foreach (string caminhoSistema in arquivosUI)
        {
            string caminhoAsset = caminhoSistema.Replace("\\", "/");
            string nome = Path.GetFileNameWithoutExtension(caminhoAsset);
            Vector4 border = nome switch
            {
                "UI_PainelMadeira" => new Vector4(8, 8, 8, 8),
                "UI_SlotNormal" => new Vector4(5, 5, 5, 5),
                "UI_SlotSelecionado" => new Vector4(5, 5, 5, 5),
                "UI_BotaoNormal" => new Vector4(6, 5, 6, 5),
                "UI_BotaoHover" => new Vector4(6, 5, 6, 5),
                "UI_BarraFundo" => new Vector4(3, 3, 3, 3),
                "UI_BarraPreenchimento" => new Vector4(2, 2, 2, 2),
                _ => Vector4.zero
            };
            ConfigurarImporter(caminhoAsset, 16f, border);
        }
    }

    private static void ConfigurarImporter(string caminhoAsset, float ppu, Vector4 spriteBorder)
    {
        TextureImporter importer = AssetImporter.GetAtPath(caminhoAsset) as TextureImporter;
        if (importer == null) return;

        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.spritePixelsPerUnit = ppu;
        importer.filterMode = FilterMode.Point;
        importer.mipmapEnabled = false;
        importer.alphaIsTransparency = true;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.spriteBorder = spriteBorder;
        importer.SaveAndReimport();
    }

    private static void SalvarTextura(string caminho, Texture2D tex, bool sobrescrever)
    {
        if (!sobrescrever && File.Exists(caminho))
        {
            Object.DestroyImmediate(tex);
            return;
        }
        tex.Apply();
        File.WriteAllBytes(caminho, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
    }

    private static Texture2D CriarTexturaLimpa(int w, int h)
    {
        Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Point;
        Color32[] transparent = new Color32[w * h];
        tex.SetPixels32(transparent);
        return tex;
    }

    private static void SetPx(Texture2D tex, int x, int y, Color32 c)
    {
        if (x >= 0 && x < tex.width && y >= 0 && y < tex.height)
            tex.SetPixel(x, y, c);
    }

    private static void FillRect(Texture2D tex, int x0, int y0, int w, int h, Color32 c)
    {
        for (int y = y0; y < y0 + h; y++)
            for (int x = x0; x < x0 + w; x++)
                SetPx(tex, x, y, c);
    }

    private static void AplicarContorno(Texture2D tex, Color32 contorno)
    {
        int w = tex.width;
        int h = tex.height;
        Color32[] orig = tex.GetPixels32();
        Color32[] saida = (Color32[])orig.Clone();

        int[] dx = { -1, 1, 0, 0 };
        int[] dy = { 0, 0, -1, 1 };

        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                if (orig[y * w + x].a > 10) continue;
                for (int i = 0; i < 4; i++)
                {
                    int nx = x + dx[i];
                    int ny = y + dy[i];
                    if (nx >= 0 && nx < w && ny >= 0 && ny < h && orig[ny * w + nx].a > 10)
                    {
                        saida[y * w + x] = contorno;
                        break;
                    }
                }
            }
        }
        tex.SetPixels32(saida);
    }

    private static void SalvarTexturaDeMapa(string pasta, string nomeArquivo, string[] linhas, Dictionary<char, Color32> paleta, bool sobrescrever)
    {
        string caminho = $"{pasta}/{nomeArquivo}";
        if (!sobrescrever && File.Exists(caminho)) return;

        int altura = linhas.Length;
        int largura = linhas[0].Length;
        Texture2D tex = CriarTexturaLimpa(largura, altura);

        for (int y = 0; y < altura; y++)
        {
            string linha = linhas[altura - 1 - y];
            for (int x = 0; x < largura; x++)
            {
                char c = x < linha.Length ? linha[x] : '.';
                if (paleta.TryGetValue(c, out Color32 cor))
                    tex.SetPixel(x, y, cor);
            }
        }
        SalvarTextura(caminho, tex, true);
    }

    // =========================================================================
    // 1. ALQUIMISTA 32x32 (Idle, Walk1, Walk2) — Simetria limpa e olhos 2x3 + brilho
    // =========================================================================
    private static void GerarAlquimista32(bool sobrescrever)
    {
        GerarFrameAlquimista("Alquimista_Idle.png", 0, 0, 0, sobrescrever);
        GerarFrameAlquimista("Alquimista_Walk1.png", 1, -1, 1, sobrescrever);
        GerarFrameAlquimista("Alquimista_Walk2.png", -1, 1, 1, sobrescrever);
    }

    private static void GerarFrameAlquimista(string nomeArquivo, int passoEsq, int passoDir, int bobY, bool sobrescrever)
    {
        Texture2D tex = CriarTexturaLimpa(32, 32);

        Color32 contorno = new Color32(27, 21, 37, 255);    // #1B1525
        Color32 roxoBase = new Color32(106, 62, 184, 255);
        Color32 roxoLuz = new Color32(146, 100, 226, 255);
        Color32 roxoSombra = new Color32(68, 36, 128, 255);
        Color32 indigo = new Color32(76, 48, 152, 255);
        Color32 gola = new Color32(236, 228, 248, 255);
        Color32 ouro = new Color32(246, 202, 72, 255);
        Color32 ouroLuz = new Color32(255, 236, 146, 255);
        Color32 ouroSombra = new Color32(190, 138, 34, 255);
        Color32 pele = new Color32(248, 212, 176, 255);
        Color32 peleSombra = new Color32(232, 186, 146, 255);
        Color32 bochecha = new Color32(242, 158, 154, 255);
        Color32 olho = new Color32(26, 20, 34, 255);
        Color32 brilho = new Color32(255, 255, 255, 255);
        Color32 bota = new Color32(82, 50, 36, 255);
        Color32 botaLuz = new Color32(118, 76, 54, 255);

        // Botinhas (y = 2..5) alternando nos frames de caminhada
        int yBotaEsq = 2 + Mathf.Max(0, passoEsq);
        int yBotaDir = 2 + Mathf.Max(0, passoDir);
        FillRect(tex, 10, yBotaEsq, 5, 3, bota);
        FillRect(tex, 11, yBotaEsq + 2, 3, 1, botaLuz);
        FillRect(tex, 17, yBotaDir, 5, 3, bota);
        FillRect(tex, 18, yBotaDir + 2, 3, 1, botaLuz);

        int by = bobY;

        // Manto / Corpo simétrico (y = 5..14)
        for (int y = 5; y <= 14; y++)
        {
            int meiaLarg = y <= 7 ? 7 : (y <= 11 ? 6 : 5);
            for (int x = 16 - meiaLarg; x < 16 + meiaLarg; x++)
            {
                Color32 c = roxoBase;
                if (x <= 16 - meiaLarg + 1) c = roxoLuz;
                else if (x >= 16 + meiaLarg - 2) c = roxoSombra;
                else if (y <= 7) c = indigo;
                SetPx(tex, x, y + by, c);
            }
        }

        // Mangas laterais simétricas
        FillRect(tex, 8, 9 + by, 2, 4, roxoLuz);
        FillRect(tex, 22, 9 + by, 2, 4, roxoSombra);
        FillRect(tex, 8, 8 + by, 2, 1, pele);
        FillRect(tex, 22, 8 + by, 2, 1, peleSombra);

        // Cinto dourado + fivela brilhante (y = 9..10)
        FillRect(tex, 10, 9 + by, 12, 2, ouroSombra);
        FillRect(tex, 10, 10 + by, 12, 1, ouro);
        FillRect(tex, 14, 9 + by, 4, 2, ouroLuz);
        FillRect(tex, 15, 9 + by, 2, 1, roxoSombra);

        // Gola clara (y = 13..14)
        FillRect(tex, 11, 13 + by, 10, 2, gola);
        FillRect(tex, 14, 12 + by, 4, 1, gola);

        // Rosto perfeitamente simétrico (x = 10..21 -> largura 12, y = 15..20)
        FillRect(tex, 10, 15 + by, 12, 6, pele);
        FillRect(tex, 10, 15 + by, 12, 1, peleSombra);
        // Bochechas sutis simétricas
        SetPx(tex, 10, 16 + by, bochecha);
        SetPx(tex, 21, 16 + by, bochecha);

        // Dois olhos perfeitamente simétricos: 2x3 pixels cada (x=12..13 e x=18..19, y=16..18)
        // com 1 pixel de brilho branco no canto superior esquerdo de cada olho
        FillRect(tex, 12, 16 + by, 2, 3, olho);
        SetPx(tex, 12, 18 + by, brilho);

        FillRect(tex, 18, 16 + by, 2, 3, olho);
        SetPx(tex, 18, 18 + by, brilho);

        // Aba do chapéu pontudo simétrica (y = 20..22)
        FillRect(tex, 6, 20 + by, 20, 2, roxoSombra);
        FillRect(tex, 7, 21 + by, 18, 2, roxoBase);
        FillRect(tex, 8, 22 + by, 6, 1, roxoLuz);

        // Faixa dourada do chapéu (y = 22..23)
        FillRect(tex, 10, 22 + by, 12, 2, ouro);
        FillRect(tex, 11, 23 + by, 4, 1, ouroLuz);
        FillRect(tex, 18, 22 + by, 4, 1, ouroSombra);

        // Cone pontudo do chapéu com leve curva charmosa no topo (y = 24..30)
        int[] esqCone = { 10, 11, 11, 12, 13, 14, 15 };
        int[] dirCone = { 21, 20, 19, 19, 18, 18, 17 };
        for (int i = 0; i < esqCone.Length; i++)
        {
            int y = 24 + i + by;
            for (int x = esqCone[i]; x <= dirCone[i]; x++)
            {
                Color32 c = roxoBase;
                if (x <= esqCone[i] + 1) c = roxoLuz;
                else if (x >= dirCone[i] - 1) c = roxoSombra;
                SetPx(tex, x, y, c);
            }
        }

        AplicarContorno(tex, contorno);
        SalvarTextura($"{PastaPixelArt}/{nomeArquivo}", tex, sobrescrever);
    }

    // =========================================================================
    // 2. FERRAMENTAS 24x24 (Picareta e Espada Alquímica) + Efeito Corte
    // =========================================================================
    private static void GerarFerramentas24EEfeitos(bool sobrescrever)
    {
        Color32 contorno = new Color32(27, 21, 37, 255);

        // --- Ferramenta_Picareta.png (24x24, diagonal limpa) ---
        {
            Texture2D tex = CriarTexturaLimpa(24, 24);
            Color32 madBase = new Color32(154, 96, 48, 255);
            Color32 madLuz = new Color32(194, 134, 74, 255);
            Color32 madSombra = new Color32(106, 62, 28, 255);
            Color32 ouro = new Color32(246, 202, 72, 255);
            Color32 acoBase = new Color32(144, 172, 202, 255);
            Color32 acoLuz = new Color32(218, 238, 255, 255);
            Color32 acoSombra = new Color32(86, 110, 140, 255);

            // Cabo diagonal (de (3,3) até (16,16))
            for (int i = 3; i <= 16; i++)
            {
                SetPx(tex, i, i, madBase);
                SetPx(tex, i, i + 1, (i % 3 == 0) ? madLuz : madBase);
                SetPx(tex, i + 1, i, madSombra);
            }

            // Amarração dourada no topo do cabo
            FillRect(tex, 14, 14, 4, 4, ouro);

            // Cabeça curva de ferro/aço (arco forte no quadrante superior-direito)
            int[,] arco = new int[,]
            {
                {7,19}, {8,20}, {9,20}, {10,20}, {11,20}, {12,20}, {13,19}, {14,19}, {15,18},
                {16,17}, {17,16}, {18,15}, {19,14}, {19,13}, {20,12}, {20,11}, {20,10}, {20,9}, {20,8}, {19,7}
            };
            for (int k = 0; k < arco.GetLength(0); k++)
            {
                int ax = arco[k, 0];
                int ay = arco[k, 1];
                SetPx(tex, ax, ay, acoLuz);
                SetPx(tex, ax, ay - 1, acoBase);
                SetPx(tex, ax - 1, ay, acoBase);
                SetPx(tex, ax - 1, ay - 1, acoSombra);
            }
            // Reforço central da cabeça
            FillRect(tex, 15, 15, 3, 3, acoBase);
            SetPx(tex, 16, 17, acoLuz);
            SetPx(tex, 17, 16, acoLuz);

            AplicarContorno(tex, contorno);
            SalvarTextura($"{PastaPixelArt}/Ferramenta_Picareta.png", tex, sobrescrever);
        }

        // --- Ferramenta_Espada.png (24x24, espada alquímica diagonal) ---
        {
            Texture2D tex = CriarTexturaLimpa(24, 24);
            Color32 cabo = new Color32(126, 74, 42, 255);
            Color32 ouro = new Color32(246, 202, 72, 255);
            Color32 ouroSombra = new Color32(186, 134, 34, 255);
            Color32 gema = new Color32(186, 72, 242, 255);
            Color32 ciano = new Color32(74, 218, 246, 255);
            Color32 brilho = new Color32(232, 253, 255, 255);
            Color32 sombra = new Color32(40, 146, 186, 255);

            // Pomo dourado + Empunhadura
            FillRect(tex, 3, 3, 3, 3, ouro);
            for (int i = 5; i <= 8; i++)
            {
                SetPx(tex, i, i, cabo);
                SetPx(tex, i + 1, i, cabo);
                SetPx(tex, i, i + 1, cabo);
            }

            // Guarda em cruz dourada (diagonal perpendicular em torno de (9,9))
            for (int d = -4; d <= 4; d++)
            {
                int gx = 9 + d;
                int gy = 9 - d;
                SetPx(tex, gx, gy, ouro);
                SetPx(tex, gx + 1, gy, ouroSombra);
                SetPx(tex, gx, gy + 1, ouro);
            }
            // Gema roxa no centro da guarda
            FillRect(tex, 9, 9, 2, 2, gema);

            // Lâmina larga ciano-prateada (de (11,11) até ponta (21,21))
            for (int i = 11; i <= 20; i++)
            {
                SetPx(tex, i, i, brilho);
                SetPx(tex, i - 1, i, brilho);
                SetPx(tex, i, i - 1, ciano);
                SetPx(tex, i - 1, i + 1, ciano);
                SetPx(tex, i + 1, i - 1, sombra);
            }
            // Ponta afiada
            SetPx(tex, 21, 21, brilho);
            SetPx(tex, 20, 21, ciano);
            SetPx(tex, 21, 20, ciano);

            AplicarContorno(tex, contorno);
            SalvarTextura($"{PastaPixelArt}/Ferramenta_Espada.png", tex, sobrescrever);
        }

        // --- Efeito_Corte.png (16x16) ---
        var paletaSlash = new Dictionary<char, Color32>
        {
            ['.'] = new Color32(0, 0, 0, 0),
            ['w'] = new Color32(255, 255, 255, 235),
            ['c'] = new Color32(138, 240, 255, 195),
            ['b'] = new Color32(94, 206, 248, 110),
        };
        string[] slash = new string[]
        {
            "....bbbb........",
            "..bbccccbb......",
            ".bccwwwwccb.....",
            ".bcwwwwwcccb....",
            "..bcccwwwcccb...",
            "....bbccwwcccb..",
            "......bccwwccb..",
            ".......bcwwccb..",
            ".......bcwwccb..",
            "......bccwwccb..",
            "....bbccwwcccb..",
            "..bcccwwwcccb...",
            ".bcwwwwwcccb....",
            ".bccwwwwccb.....",
            "..bbccccbb......",
            "....bbbb........"
        };
        SalvarTexturaDeMapa(PastaPixelArt, "Efeito_Corte.png", slash, paletaSlash, sobrescrever);
    }

    // =========================================================================
    // 3. FENDA ELEMENTAL ANIMADA (6 frames em 32x32, PPU = 24)
    // =========================================================================
    private static void GerarFendaAnimada32(bool sobrescrever)
    {
        Color32 contorno = new Color32(24, 10, 38, 255);
        Color32 centroEscuro = new Color32(18, 6, 32, 255);
        Color32 roxoFundo = new Color32(64, 20, 106, 255);
        Color32 roxoVivo = new Color32(146, 46, 224, 255);
        Color32 magenta = new Color32(226, 92, 255, 255);
        Color32 brilho = new Color32(255, 224, 255, 255);

        for (int frame = 0; frame < 6; frame++)
        {
            Texture2D tex = CriarTexturaLimpa(32, 32);
            float fase = (frame / 6f) * Mathf.PI * 2f;
            float pulso = 1f + Mathf.Sin(fase) * 0.08f;

            for (int y = 1; y < 31; y++)
            {
                for (int x = 1; x < 31; x++)
                {
                    float dx = (x - 15.5f) / (11.5f * pulso);
                    float dy = (y - 15.5f) / (10.0f * pulso);
                    float r = Mathf.Sqrt(dx * dx + dy * dy);
                    if (r > 1.05f) continue;

                    float ang = Mathf.Atan2(dy, dx);
                    float espiral = Mathf.Sin((ang * 3f) + (r * 7.5f) - fase);

                    if (r < 0.38f)
                    {
                        SetPx(tex, x, y, centroEscuro);
                    }
                    else if (r < 0.62f)
                    {
                        SetPx(tex, x, y, espiral > 0.25f ? brilho : (espiral > -0.25f ? magenta : roxoFundo));
                    }
                    else if (r < 0.88f)
                    {
                        SetPx(tex, x, y, espiral > 0.1f ? magenta : roxoVivo);
                    }
                    else
                    {
                        if (espiral > -0.35f) SetPx(tex, x, y, roxoFundo);
                    }
                }
            }

            // 4 faíscas / cristais orbitando o vórtice
            for (int i = 0; i < 4; i++)
            {
                float a = fase + (i * Mathf.PI * 0.5f);
                int ox = Mathf.RoundToInt(15.5f + Mathf.Cos(a) * 12.2f);
                int oy = Mathf.RoundToInt(15.5f + Mathf.Sin(a) * 11.2f);
                SetPx(tex, ox, oy, brilho);
                SetPx(tex, ox + 1, oy, magenta);
                SetPx(tex, ox, oy + 1, roxoVivo);
            }

            AplicarContorno(tex, contorno);

            if (frame == 0)
            {
                // Também atualiza Fenda_Elemental.png como frame base
                Texture2D copia = new Texture2D(32, 32, TextureFormat.RGBA32, false);
                copia.SetPixels32(tex.GetPixels32());
                SalvarTextura($"{PastaPixelArt}/Fenda_Elemental.png", copia, sobrescrever);
            }
            SalvarTextura($"{PastaPixelArt}/Fenda_Elemental_{frame}.png", tex, sobrescrever);
        }
    }

    // =========================================================================
    // 4. SPRITES DE UI PIXEL ART (Assets/Sprites/UI/)
    // =========================================================================
    private static void GerarSpritesUI(bool sobrescrever)
    {
        Color32 escuro = new Color32(34, 20, 14, 255);
        Color32 madeiraMed = new Color32(94, 58, 34, 255);
        Color32 madeiraEsc = new Color32(62, 38, 22, 255);
        Color32 ouroBorda = new Color32(218, 174, 92, 255);
        Color32 ouroBrilho = new Color32(255, 228, 132, 255);
        Color32 interiorPainel = new Color32(46, 30, 22, 240);

        // UI_PainelMadeira.png (32x32, 9-slice border 8)
        {
            Texture2D tex = CriarTexturaLimpa(32, 32);
            FillRect(tex, 0, 0, 32, 32, escuro);
            FillRect(tex, 1, 1, 30, 30, madeiraMed);
            FillRect(tex, 2, 2, 28, 28, ouroBorda);
            FillRect(tex, 3, 3, 26, 26, madeiraEsc);
            FillRect(tex, 4, 4, 24, 24, interiorPainel);
            // Cantoneiras douradas nos 4 cantos
            FillRect(tex, 1, 28, 3, 3, ouroBrilho);
            FillRect(tex, 28, 28, 3, 3, ouroBrilho);
            FillRect(tex, 1, 1, 3, 3, ouroBorda);
            FillRect(tex, 28, 1, 3, 3, ouroBorda);
            SalvarTextura($"{PastaUI}/UI_PainelMadeira.png", tex, sobrescrever);
        }

        // UI_SlotNormal.png (24x24, border 5)
        {
            Texture2D tex = CriarTexturaLimpa(24, 24);
            FillRect(tex, 0, 0, 24, 24, escuro);
            FillRect(tex, 1, 1, 22, 22, new Color32(124, 84, 52, 255));
            FillRect(tex, 2, 2, 20, 20, madeiraEsc);
            FillRect(tex, 3, 3, 18, 18, new Color32(34, 22, 18, 235));
            SalvarTextura($"{PastaUI}/UI_SlotNormal.png", tex, sobrescrever);
        }

        // UI_SlotSelecionado.png (24x24, border 5, dourado brilhante)
        {
            Texture2D tex = CriarTexturaLimpa(24, 24);
            FillRect(tex, 0, 0, 24, 24, new Color32(58, 34, 10, 255));
            FillRect(tex, 1, 1, 22, 22, new Color32(255, 212, 68, 255));
            FillRect(tex, 2, 2, 20, 20, ouroBrilho);
            FillRect(tex, 3, 3, 18, 18, new Color32(66, 46, 28, 245));
            SalvarTextura($"{PastaUI}/UI_SlotSelecionado.png", tex, sobrescrever);
        }

        // UI_BotaoNormal.png (32x16, border 6,5,6,5)
        {
            Texture2D tex = CriarTexturaLimpa(32, 16);
            FillRect(tex, 0, 0, 32, 16, escuro);
            FillRect(tex, 1, 1, 30, 14, madeiraEsc);
            FillRect(tex, 2, 3, 28, 11, madeiraMed);
            FillRect(tex, 2, 13, 28, 1, ouroBorda);
            FillRect(tex, 2, 2, 28, 1, escuro);
            SalvarTextura($"{PastaUI}/UI_BotaoNormal.png", tex, sobrescrever);
        }

        // UI_BotaoHover.png (32x16, border 6,5,6,5)
        {
            Texture2D tex = CriarTexturaLimpa(32, 16);
            FillRect(tex, 0, 0, 32, 16, escuro);
            FillRect(tex, 1, 1, 30, 14, ouroBorda);
            FillRect(tex, 2, 3, 28, 11, new Color32(138, 92, 48, 255));
            FillRect(tex, 2, 13, 28, 1, ouroBrilho);
            SalvarTextura($"{PastaUI}/UI_BotaoHover.png", tex, sobrescrever);
        }

        // UI_BarraFundo.png e UI_BarraPreenchimento.png (16x16)
        {
            Texture2D texF = CriarTexturaLimpa(16, 16);
            FillRect(texF, 0, 0, 16, 16, escuro);
            FillRect(texF, 1, 1, 14, 14, ouroBorda);
            FillRect(texF, 2, 2, 12, 12, new Color32(28, 18, 16, 255));
            SalvarTextura($"{PastaUI}/UI_BarraFundo.png", texF, sobrescrever);

            Texture2D texP = CriarTexturaLimpa(16, 16);
            FillRect(texP, 0, 0, 16, 16, new Color32(230, 230, 230, 255));
            FillRect(texP, 0, 11, 16, 4, new Color32(255, 255, 255, 255));
            FillRect(texP, 0, 0, 16, 3, new Color32(185, 185, 185, 255));
            SalvarTextura($"{PastaUI}/UI_BarraPreenchimento.png", texP, sobrescrever);
        }

        // UI_CoracaoCheio.png e UI_CoracaoVazio.png (16x16)
        var palCorCheio = new Dictionary<char, Color32>
        {
            ['.'] = new Color32(0, 0, 0, 0),
            ['k'] = new Color32(34, 14, 22, 255),
            ['r'] = new Color32(236, 42, 74, 255),
            ['d'] = new Color32(174, 22, 50, 255),
            ['l'] = new Color32(255, 118, 142, 255),
            ['w'] = new Color32(255, 238, 242, 255),
        };
        var palCorVazio = new Dictionary<char, Color32>
        {
            ['.'] = new Color32(0, 0, 0, 0),
            ['k'] = new Color32(34, 14, 22, 255),
            ['r'] = new Color32(68, 48, 56, 220),
            ['d'] = new Color32(48, 32, 40, 220),
            ['l'] = new Color32(84, 62, 72, 220),
            ['w'] = new Color32(94, 72, 82, 220),
        };
        string[] mapaCoracao = new string[]
        {
            "................",
            "..kkkk....kkkk..",
            ".kllrrk..krrrrk.",
            "klwwrrrkkrllrrdk",
            "klwrrrrkkrrrrddk",
            "krrrrrrrrrrrrddk",
            "krrrrrrrrrrrdddk",
            ".krrrrrrrrrdddk.",
            ".krrrrrrrrddddk.",
            "..krrrrrrddddk..",
            "...krrrrddddk...",
            "....krrddddk....",
            ".....krdddk.....",
            "......kddk......",
            ".......kk.......",
            "................"
        };
        SalvarTexturaDeMapa(PastaUI, "UI_CoracaoCheio.png", mapaCoracao, palCorCheio, sobrescrever);
        SalvarTexturaDeMapa(PastaUI, "UI_CoracaoVazio.png", mapaCoracao, palCorVazio, sobrescrever);

        // UI_IconePocaoVida.png (16x16)
        var palPocVida = new Dictionary<char, Color32>
        {
            ['.'] = new Color32(0, 0, 0, 0),
            ['k'] = new Color32(32, 18, 28, 255),
            ['c'] = new Color32(168, 116, 66, 255),
            ['g'] = new Color32(210, 232, 246, 255),
            ['r'] = new Color32(236, 44, 82, 255),
            ['d'] = new Color32(168, 22, 54, 255),
            ['w'] = new Color32(255, 214, 226, 255),
        };
        string[] mapaPocao = new string[]
        {
            "................",
            "......kkkk......",
            "......kcck......",
            ".....kkggkk.....",
            "......kggk......",
            ".....kgwwgk.....",
            "....kgrrrrgk....",
            "...kgrwwrrrgk...",
            "...kgrwrrrrdk...",
            "...kgrrrrrddk...",
            "...kgrrrrdddk...",
            "....kdrrdddk....",
            ".....kddddk.....",
            "......kkkk......",
            "................",
            "................"
        };
        SalvarTexturaDeMapa(PastaUI, "UI_IconePocaoVida.png", mapaPocao, palPocVida, sobrescrever);

        // UI_IconeElixirVel.png (16x16)
        var palElixir = new Dictionary<char, Color32>
        {
            ['.'] = new Color32(0, 0, 0, 0),
            ['k'] = new Color32(18, 30, 46, 255),
            ['c'] = new Color32(244, 198, 68, 255),
            ['g'] = new Color32(216, 244, 255, 255),
            ['r'] = new Color32(46, 216, 248, 255),
            ['d'] = new Color32(24, 138, 196, 255),
            ['w'] = new Color32(228, 254, 255, 255),
        };
        SalvarTexturaDeMapa(PastaUI, "UI_IconeElixirVel.png", mapaPocao, palElixir, sobrescrever);

        // UI_IconeCadeado.png (16x16)
        var palCad = new Dictionary<char, Color32>
        {
            ['.'] = new Color32(0, 0, 0, 0),
            ['k'] = new Color32(26, 22, 28, 255),
            ['s'] = new Color32(168, 178, 192, 255),
            ['g'] = new Color32(216, 172, 74, 255),
            ['d'] = new Color32(152, 114, 42, 255),
        };
        string[] cadeado = new string[]
        {
            "................",
            ".....kkkkkk.....",
            "....kksssskk....",
            "...ksskkkkssk...",
            "...ksk....ksk...",
            "...ksk....ksk...",
            "..kkkkkkkkkkkk..",
            "..kggggggggggk..",
            "..kggggkkggggk..",
            "..kggggkkggggk..",
            "..kgggdkkdgggk..",
            "..kggdddddddgk..",
            "..kddddddddddk..",
            "...kkkkkkkkkk...",
            "................",
            "................"
        };
        SalvarTexturaDeMapa(PastaUI, "UI_IconeCadeado.png", cadeado, palCad, sobrescrever);
    }

    // =========================================================================
    // 5. DEMAIS SPRITES PIXEL ART (Arbustos, Slime, Sombra, Tiles, Drops, Decorações)
    // =========================================================================
    private static void GerarArbustos(bool sobrescrever)
    {
        var paleta = new Dictionary<char, Color32>
        {
            ['.'] = new Color32(0, 0, 0, 0),
            ['k'] = new Color32(20, 56, 30, 255),
            ['d'] = new Color32(34, 102, 46, 255),
            ['g'] = new Color32(58, 148, 64, 255),
            ['l'] = new Color32(102, 194, 88, 255),
            ['f'] = new Color32(232, 46, 82, 255),
            ['h'] = new Color32(255, 168, 188, 255),
            ['b'] = new Color32(94, 62, 36, 255),
        };
        string[] vazio = new string[]
        {
            "....kkkkkkkk....", "..kkllggggggkk..", ".klllggggggggdk.", ".kllgggggglggdk.",
            "kllgglggggggggdk", "klgggggggggllgdk", "kggggggggggggddk", "kgggglgggggggddk",
            "kgggggggggggdddk", "kdgggggggggddddk", "kddgggggggdddddk", ".kddddddddddddk.",
            ".kkddddddddddkk.", "...kkkbbbbkkk...", ".....kkkkkk.....", "................"
        };
        string[] comFrutas = new string[]
        {
            "....kkkkkkkk....", "..kkllggggggkk..", ".klllggfhggggdk.", ".kllgggffglggdk.",
            "kllgglggggggggdk", "klgfggggggfhlggk", "kggfhgggggfffddk", "kggffggggggggddk",
            "kggggggfhgggdddk", "kdgggggffggfhddk", "kddggggggggffddk", ".kddddddddddddk.",
            ".kkddddddddddkk.", "...kkkbbbbkkk...", ".....kkkkkk.....", "................"
        };
        SalvarTexturaDeMapa(PastaPixelArt, "Arbusto_Vazio.png", vazio, paleta, sobrescrever);
        SalvarTexturaDeMapa(PastaPixelArt, "Arbusto_ComFrutas.png", comFrutas, paleta, sobrescrever);
    }

    private static void GerarSlime(bool sobrescrever)
    {
        var paleta = new Dictionary<char, Color32>
        {
            ['.'] = new Color32(0, 0, 0, 0),
            ['k'] = new Color32(72, 22, 16, 255),
            ['d'] = new Color32(192, 48, 24, 255),
            ['o'] = new Color32(242, 86, 36, 255),
            ['l'] = new Color32(255, 146, 62, 255),
            ['w'] = new Color32(255, 244, 214, 255),
            ['y'] = new Color32(255, 232, 74, 255),
            ['e'] = new Color32(34, 14, 14, 255),
        };
        string[] linhas = new string[]
        {
            "................", ".....kkkkkk.....", "...kkllllllkk...", "..kllwwllloook..",
            ".kllwlllooooook.", ".kllloooooooook.", "kloooooooooooook", "koookkkoookkkook",
            "koookykoookykooo".Substring(0, 15) + "k", "koookekoookekook", "kooooooooooooodk",
            "kdoooooooooooddk", "kdddoooooooodddk", ".kddddddddddddk.", "..kkkkkkkkkkkk..", "................"
        };
        SalvarTexturaDeMapa(PastaPixelArt, "Slime_Elemental.png", linhas, paleta, sobrescrever);
    }

    private static void GerarSombraOval(bool sobrescrever)
    {
        string caminho = $"{PastaPixelArt}/Sombra_Oval.png";
        if (!sobrescrever && File.Exists(caminho)) return;
        Texture2D tex = CriarTexturaLimpa(16, 16);
        Vector2 centro = new Vector2(7.5f, 7.5f);
        for (int y = 0; y < 16; y++)
        {
            for (int x = 0; x < 16; x++)
            {
                float dx = (x - centro.x) / 6.5f;
                float dy = (y - centro.y) / 3.4f;
                float d = dx * dx + dy * dy;
                if (d <= 0.65f) tex.SetPixel(x, y, new Color(0f, 0f, 0f, 0.36f));
                else if (d <= 1.0f) tex.SetPixel(x, y, new Color(0f, 0f, 0f, 0.18f));
            }
        }
        SalvarTextura(caminho, tex, true);
    }

    private static void GerarTilesIlha(bool sobrescrever)
    {
        var paletaGrama = new Dictionary<char, Color32>
        {
            ['g'] = new Color32(106, 198, 86, 255), ['l'] = new Color32(132, 218, 102, 255),
            ['d'] = new Color32(84, 174, 68, 255), ['w'] = new Color32(255, 250, 232, 255),
            ['y'] = new Color32(252, 218, 72, 255), ['r'] = new Color32(246, 126, 162, 255),
        };
        string[] grama = {
            "gggggggggggggggg","gglggggggggggggg","ggdgggggggglgggg","gggggggggggdgggg",
            "ggggglgggggggggg","gggggdgggggggggg","gggggggggggglggg","ggggggggggggdggg",
            "glgggggggggggggg","gdgggggglggggggg","ggggggggdggggggg","gggggggggggggggg",
            "ggglgggggggglggg","gggdggggggggdggg","gggggggggggggggg","gggggggglggggggg"
        };
        string[] gramaFlor = {
            "gggggggggggggggg","gggwgggggggggggg","ggwywgggggglgggg","gggwgggggggdgggg",
            "gggggggggggggggg","ggggggggggrggggg","gggggggggryrgggg","ggggggggggrggggg",
            "glgggggggggggggg","gdgggggggggggggg","ggggwggggggggggg","gggwywgggggglggg",
            "ggggwgggggggdggg","gggggggggggggggg","gggggggggggygggg","gggggggggggggggg"
        };
        SalvarTexturaDeMapa(PastaPixelArt, "Tile_Grama.png", grama, paletaGrama, sobrescrever);
        SalvarTexturaDeMapa(PastaPixelArt, "Tile_GramaFlor.png", gramaFlor, paletaGrama, sobrescrever);

        var paletaCaminho = new Dictionary<char, Color32>
        {
            ['t'] = new Color32(218, 184, 122, 255), ['d'] = new Color32(194, 156, 98, 255),
            ['l'] = new Color32(236, 206, 148, 255), ['p'] = new Color32(174, 148, 118, 255),
        };
        string[] caminho = {
            "tttlttttttttdttt","ttttttddtttttttt","ttpppttttttltttt","ttddtttttttttttt",
            "ttttttttttlttptt","tltttttttttttdtt","tttttdtttttttttt","ttttttttttdttttt",
            "tttttltttttttttt","ttdttttttppptttt","tttttttttddttttt","tttttttttttttltt",
            "tltttppptttttttt","tttttddttttttdtt","tttttttttltttttt","ttdttttttttttttt"
        };
        SalvarTexturaDeMapa(PastaPixelArt, "Tile_Caminho.png", caminho, paletaCaminho, sobrescrever);

        var paletaBorda = new Dictionary<char, Color32>
        {
            ['g'] = new Color32(84, 174, 68, 255), ['l'] = new Color32(166, 118, 72, 255),
            ['t'] = new Color32(138, 92, 54, 255), ['d'] = new Color32(106, 66, 38, 255),
            ['k'] = new Color32(78, 46, 28, 255), ['e'] = new Color32(168, 236, 248, 255),
            ['a'] = new Color32(46, 168, 204, 255),
        };
        string[] bordaTerra = {
            "gggggggggggggggg","gglgggglgggglggg","llllllllllllllll","llttllttllttlltt",
            "tttttttttttttttt","ttddttttttddtttt","ttttttddtttttttt","tddddddddddddddt",
            "ddkddddkddddkddd","dddddddddddddddd","dkkkddkkkddkkkdd","kkkkkkkkkkkkkkkk",
            "eeeeaeeeeeaeeeee","aaeeaaaeeaaaeeaa","aaaaaaaaaaaaaaaa","aaaaaaaaaaaaaaaa"
        };
        SalvarTexturaDeMapa(PastaPixelArt, "Tile_BordaTerra.png", bordaTerra, paletaBorda, sobrescrever);

        var paletaAgua = new Dictionary<char, Color32>
        {
            ['a'] = new Color32(46, 168, 204, 255), ['d'] = new Color32(36, 148, 186, 255),
            ['l'] = new Color32(94, 206, 232, 255), ['w'] = new Color32(158, 234, 248, 255),
        };
        string[] agua = {
            "aaaaaaaaaaaaaaaa","aaaaaaaaaaaaaaaa","aaallwaaaaaaaaaa","aaaaaaaadaaaaaaa",
            "aaaaaaaaaaaaaaaa","aaaaaaaaaaallaaa","aaaaaaaaaaaaaaaa","aaadaaaaaaaaaaaa",
            "aaaaaaaaaaaaaaaa","aaaaaaaallwaaaaa","aaaaaaaaaaaaaaaa","aaaaaaaaaaaaadaa",
            "aallaaaaaaaaaaaa","aaaaaaaaaaaaaaaa","aaaaaaaaadaaaaaa","aaaaaaaaaaaaaaaa"
        };
        SalvarTexturaDeMapa(PastaPixelArt, "Tile_Agua.png", agua, paletaAgua, sobrescrever);

        var paletaPonte = new Dictionary<char, Color32>
        {
            ['k'] = new Color32(66, 40, 20, 255), ['d'] = new Color32(124, 78, 38, 255),
            ['m'] = new Color32(166, 112, 58, 255), ['l'] = new Color32(198, 146, 84, 255),
            ['n'] = new Color32(78, 86, 98, 255),
        };
        string[] ponte = {
            "kkkkkkkkkkkkkkkk","dddddddddddddddd","lllklmlklllklmlk","mmmkmmmkmmmkmmmk",
            "nmmknmmknmmknmmk","mmmkmmmkmmmkmmmk","dddkdddkdddkdddk","lllklmlklllklmlk",
            "mmmkmmmkmmmkmmmk","mmmkmmmkmmmkmmmk","nmmknmmknmmknmmk","mmmkmmmkmmmkmmmk",
            "dddkdddkdddkdddk","lllklmlklllklmlk","dddddddddddddddd","kkkkkkkkkkkkkkkk"
        };
        SalvarTexturaDeMapa(PastaPixelArt, "Tile_PonteMadeira.png", ponte, paletaPonte, sobrescrever);
    }

    private static void GerarParticulaBrilho(bool sobrescrever)
    {
        string caminho = $"{PastaPixelArt}/Particula_Brilho.png";
        if (!sobrescrever && File.Exists(caminho)) return;
        Texture2D tex = new Texture2D(4, 4, TextureFormat.RGBA32, false);
        Color[] px = new Color[16];
        for (int i = 0; i < 16; i++) px[i] = Color.white;
        tex.SetPixels(px);
        SalvarTextura(caminho, tex, true);
    }

    private static void GerarDropsColetaveis(bool sobrescrever)
    {
        var palMad = new Dictionary<char, Color32>
        {
            ['.'] = new Color32(0, 0, 0, 0), ['k'] = new Color32(52, 30, 16, 255),
            ['b'] = new Color32(138, 86, 44, 255), ['d'] = new Color32(102, 58, 26, 255),
            ['l'] = new Color32(182, 128, 72, 255), ['c'] = new Color32(226, 186, 128, 255),
        };
        string[] dropMad = {
            "................","................","................","....kkkkkkkk....",
            "..kkllllllllkk..",".kcckbbbbbbbbbk.","kclckbllbbbbbbdk","kccckbbbbddbbbdk",
            "kcdckbbbbbddbbdk",".kcckdddddddddk.","..kkddddddddkk..","....kkkkkkkk....",
            "................","................","................","................"
        };
        SalvarTexturaDeMapa(PastaPixelArt, "Drop_Madeira.png", dropMad, palMad, sobrescrever);

        var palPedra = new Dictionary<char, Color32>
        {
            ['.'] = new Color32(0, 0, 0, 0), ['k'] = new Color32(44, 48, 56, 255),
            ['l'] = new Color32(198, 206, 218, 255), ['m'] = new Color32(144, 152, 164, 255),
            ['d'] = new Color32(98, 106, 118, 255),
        };
        string[] dropPedra = {
            "................","................",".....kkkkkk.....","...kkllllllkk...",
            "..klllmmmmmmmk..",".kllmmmmmmmmdmk.",".klmmmmmmmddddk.","kmmmmmmmmdddddk.",
            "kmmmmmmmddddddk.",".kmmddddddddddk.",".kddddddddddddk.","..kkddddddddkk..",
            "....kkkkkkkk....","................","................","................"
        };
        SalvarTexturaDeMapa(PastaPixelArt, "Drop_Pedra.png", dropPedra, palPedra, sobrescrever);

        var palFruta = new Dictionary<char, Color32>
        {
            ['.'] = new Color32(0, 0, 0, 0), ['k'] = new Color32(58, 18, 28, 255),
            ['g'] = new Color32(72, 186, 68, 255), ['l'] = new Color32(124, 224, 96, 255),
            ['r'] = new Color32(236, 46, 80, 255), ['d'] = new Color32(174, 24, 54, 255),
            ['w'] = new Color32(255, 198, 210, 255),
        };
        string[] dropFruta = {
            "................",".......kkk......","......kllgk.....",".....kkggk......",
            "....krrrrrk.....","...krrwwrrrk....","..krrwrrrrrdk...","..krrrrrrrrdk...",
            "..krrrrrrrddk...","..kdrrrrrrddk...","...kddrrrddk....","....kdddddk.....",
            ".....kkkkk......","................","................","................"
        };
        SalvarTexturaDeMapa(PastaPixelArt, "Drop_Fruta.png", dropFruta, palFruta, sobrescrever);

        var palCristal = new Dictionary<char, Color32>
        {
            ['.'] = new Color32(0, 0, 0, 0), ['k'] = new Color32(20, 54, 86, 255),
            ['w'] = new Color32(216, 252, 255, 255), ['l'] = new Color32(96, 232, 252, 255),
            ['c'] = new Color32(36, 178, 234, 255), ['d'] = new Color32(24, 114, 182, 255),
        };
        string[] dropCristal = {
            "................",".......kk.......","......kwwk......",".....kwwllk.....",
            "....kwwllcck....","...kwwllcccck...","...kwllccccdk...","..kwllccccddk...",
            "..kllccccdddk...","...klcccdddk....","....kccdddk.....",".....kcddk......",
            "......kdk.......",".......k........","................","................"
        };
        SalvarTexturaDeMapa(PastaPixelArt, "Drop_Cristal.png", dropCristal, palCristal, sobrescrever);

        var palEss = new Dictionary<char, Color32>
        {
            ['.'] = new Color32(0, 0, 0, 0), ['k'] = new Color32(48, 16, 66, 255),
            ['w'] = new Color32(255, 226, 255, 255), ['l'] = new Color32(236, 114, 255, 255),
            ['m'] = new Color32(182, 54, 234, 255), ['d'] = new Color32(118, 28, 168, 255),
            ['g'] = new Color32(246, 206, 82, 255),
        };
        string[] dropEss = {
            "................","......kkkk......","......kggk......",".....kkmmkk.....",
            "....kllmmddk....","...kllwwmmddk...","..kllwmmmmddk...","..klmmmmmmddk...",
            "..klmmmmmmddk...","..kmmmmmmdddk...","...kmmmmdddk....","....kdddddk.....",
            ".....kkkkk......","................","................","................"
        };
        SalvarTexturaDeMapa(PastaPixelArt, "Drop_Essencia.png", dropEss, palEss, sobrescrever);
    }

    private static void GerarDecoracoes(bool sobrescrever)
    {
        var palFlorAm = new Dictionary<char, Color32>
        {
            ['.'] = new Color32(0, 0, 0, 0), ['g'] = new Color32(56, 146, 58, 255),
            ['y'] = new Color32(255, 224, 64, 255), ['o'] = new Color32(236, 152, 34, 255),
            ['w'] = new Color32(255, 252, 206, 255),
        };
        string[] florAm = {
            "................","................","......yy........",".....ywy........",
            "....yyoyy.......",".....yyy....yy..","......g....yoy..",".....gg.....g...",
            "......g....gg...","....yy..........","...yoy...g......","....g...........",
            "................","................","................","................"
        };
        SalvarTexturaDeMapa(PastaPixelArt, "Decor_FlorAmarela.png", florAm, palFlorAm, sobrescrever);

        var palFlorAz = new Dictionary<char, Color32>
        {
            ['.'] = new Color32(0, 0, 0, 0), ['g'] = new Color32(52, 148, 72, 255),
            ['b'] = new Color32(84, 178, 255, 255), ['w'] = new Color32(226, 246, 255, 255),
            ['d'] = new Color32(46, 118, 212, 255),
        };
        string[] florAz = {
            "................","................","........bb......",".......bwb......",
            "......bbdbb.....","...bb..bbb......","..bwb...g.......","...g...gg.......",
            "........g.......","..........bb....",".........bwb....","..........g.....",
            "................","................","................","................"
        };
        SalvarTexturaDeMapa(PastaPixelArt, "Decor_FlorAzul.png", florAz, palFlorAz, sobrescrever);

        var palCog = new Dictionary<char, Color32>
        {
            ['.'] = new Color32(0, 0, 0, 0), ['k'] = new Color32(54, 24, 28, 255),
            ['r'] = new Color32(224, 62, 62, 255), ['w'] = new Color32(252, 242, 224, 255),
            ['s'] = new Color32(226, 206, 174, 255),
        };
        string[] cog = {
            "................","................",".....kkkkk......","...kkrrwrrkk....",
            "..krrwrrrrrrk...","..krrrrrwrrrk...","..kkkkkkkkkkk...",".....kwwsk......",
            ".....kwwsk......",".....ksssk..kkk.","......kkk..krwrk","...........kkkkk",
            "............kwsk",".............kk.","................","................"
        };
        SalvarTexturaDeMapa(PastaPixelArt, "Decor_Cogumelo.png", cog, palCog, sobrescrever);

        var palPed = new Dictionary<char, Color32>
        {
            ['.'] = new Color32(0, 0, 0, 0), ['k'] = new Color32(62, 68, 76, 255),
            ['l'] = new Color32(182, 190, 202, 255), ['m'] = new Color32(132, 140, 152, 255),
        };
        string[] ped = {
            "................","................","................","................",
            ".....kkkk.......","....kllmmk......","....kmmmmk......",".....kkkk...kkk.",
            "...........klmk.","..kkk.......kkk.",".klmk...........","..kkk...........",
            "................","................","................","................"
        };
        SalvarTexturaDeMapa(PastaPixelArt, "Decor_Pedrinha.png", ped, palPed, sobrescrever);

        var palToco = new Dictionary<char, Color32>
        {
            ['.'] = new Color32(0, 0, 0, 0), ['k'] = new Color32(52, 32, 18, 255),
            ['c'] = new Color32(224, 186, 128, 255), ['r'] = new Color32(188, 142, 86, 255),
            ['b'] = new Color32(126, 78, 42, 255), ['d'] = new Color32(92, 54, 28, 255),
        };
        string[] toco = {
            "................","................","....kkkkkkkk....","..kkcccccccckk..",
            ".kccrrccccrrcck.",".kcccrccccrccck.",".kkccccccccckkk.",".kbbkkkkkkkkbbk.",
            ".kbbbbddddbbbbk.",".kbbbddddddbbbk.","kkbbddddddddbbkk","kddkddddddddkddk",
            ".kk.kkkkkkkk.kk.","................","................","................"
        };
        SalvarTexturaDeMapa(PastaPixelArt, "Decor_Toco.png", toco, palToco, sobrescrever);
    }

    private static void GerarSpritesRaiz(bool sobrescrever)
    {
        // No_Raiz.png (24x24, PPU = 24) - montinho de terra com raízes enterradas e 3 brotos verde-dourados
        var palNoRaiz = new Dictionary<char, Color32>
        {
            ['.'] = new Color32(0, 0, 0, 0),
            ['k'] = new Color32(27, 21, 37, 255),
            ['h'] = new Color32(232, 255, 148, 255),
            ['l'] = new Color32(158, 230, 78, 255),
            ['g'] = new Color32(75, 184, 64, 255),
            ['y'] = new Color32(255, 210, 90, 255),
            ['a'] = new Color32(217, 138, 46, 255),
            ['b'] = new Color32(143, 82, 34, 255),
            ['s'] = new Color32(110, 71, 43, 255),
            ['d'] = new Color32(74, 46, 27, 255),
        };
        string[] noRaiz = {
            "........................",
            "...........kk...........",
            "..........khhk..........",
            ".....kk...klgk...kk.....",
            "....khhk..klgk..khhk....",
            "....klggk.kggk.kgglk....",
            ".....kgggkkyykggggk.....",
            "......kggkyyyykggk......",
            ".......kkyyyyyykk.......",
            "........khyyyyak........",
            "......kkkyyaayykkk......",
            ".....kbyyaakbkaaybk.....",
            "....kbbak.kbbk.kabdk....",
            "...kssskkkbbbbkkksssk...",
            "..kssssddbbbbbbddssssk..",
            ".ksssddddsbbbbbsdddsssk.",
            ".kssddssddddddddssddssk.",
            ".kddddddddddddddddddddk.",
            "..kkkkkkkkkkkkkkkkkkkk..",
            "........................",
            "........................",
            "........................",
            "........................",
            "........................"
        };
        SalvarTexturaDeMapa(PastaPixelArt, "No_Raiz.png", noRaiz, palNoRaiz, sobrescrever);

        // Drop_Raiz.png (16x16, PPU = 16) - raiz mágica estilo gengibre/mandrágora dourada
        var palDropRaiz = new Dictionary<char, Color32>
        {
            ['.'] = new Color32(0, 0, 0, 0),
            ['k'] = new Color32(27, 21, 37, 255),
            ['h'] = new Color32(228, 255, 146, 255),
            ['l'] = new Color32(152, 230, 82, 255),
            ['g'] = new Color32(74, 182, 62, 255),
            ['y'] = new Color32(255, 214, 88, 255),
            ['a'] = new Color32(224, 142, 42, 255),
            ['b'] = new Color32(158, 86, 28, 255),
            ['d'] = new Color32(118, 62, 22, 255),
        };
        string[] dropRaiz = {
            "......kk.kk.....",
            ".....khhkhhk....",
            ".....kllkggk....",
            "......kgggk.....",
            ".....kkyyykk....",
            "....khyyyyayk...",
            "....khyyyyyak...",
            "...khyyayyyyabk.",
            "...kyyabkyyyabk.",
            "...kyabk.kyyabk.",
            "...kbbk..kbbabk.",
            "....kk...kbbk...",
            ".........kdk....",
            "..........k.....",
            "................",
            "................"
        };
        SalvarTexturaDeMapa(PastaPixelArt, "Drop_Raiz.png", dropRaiz, palDropRaiz, sobrescrever);
    }

    private static void GerarTilesSazonais(bool sobrescrever)
    {
        // Tile_PontePedra.png (16x16, PPU = 16)
        var palPontePedra = new Dictionary<char, Color32>
        {
            ['k'] = new Color32(54, 49, 64, 255),
            ['h'] = new Color32(196, 189, 208, 255),
            ['m'] = new Color32(156, 148, 166, 255),
            ['s'] = new Color32(126, 118, 138, 255),
            ['d'] = new Color32(91, 84, 102, 255),
        };
        string[] pontePedra = {
            "kkkkkkkkkkkkkkkk",
            "hhhhhhhhhhhhhhhh",
            "mmmmmmmmmmmmmmmm",
            "dddddddddddddddd",
            "mhmmmkmmmmmmkmmm",
            "msmsmkmsmmmskmss",
            "msmsmkmsmmmsksss",
            "dddddkddddddkddd",
            "mmkmmmmmmkmmmmmm",
            "mskmssmsskmssmss",
            "dskddddddkdddddd",
            "kkkkkkkkkkkkkkkk",
            "dddddddddddddddd",
            "mmmmmmmmmmmmmmmm",
            "hhhhhhhhhhhhhhhh",
            "kkkkkkkkkkkkkkkk"
        };
        SalvarTexturaDeMapa(PastaPixelArt, "Tile_PontePedra.png", pontePedra, palPontePedra, sobrescrever);

        // --- VERAO ---
        var palGramaVerao = new Dictionary<char, Color32>
        {
            ['g'] = new Color32(79, 168, 50, 255),
            ['l'] = new Color32(99, 189, 62, 255),
            ['h'] = new Color32(124, 214, 78, 255),
        };
        string[] gramaVerao = {
            "gggglgggggglgggg",
            "ggglhgggggglhggg",
            "gggggggggggggggg",
            "glggggggggggglgg",
            "glggggggggggglgg",
            "ggggggglhggggggg",
            "ggggggglgggggggg",
            "gglggggggggggggg",
            "gggggggggggglggg",
            "gggggggggggglhgg",
            "gggglggggggggggg",
            "ggglhggggggggggg",
            "gggggggggglggggg",
            "gggggggggglhgggg",
            "glgggggggggggggg",
            "gggggggggglggggg"
        };
        SalvarTexturaDeMapa(PastaPixelArt, "Tile_Grama_Verao.png", gramaVerao, palGramaVerao, sobrescrever);

        var palAreiaVerao = new Dictionary<char, Color32>
        {
            ['a'] = new Color32(242, 210, 139, 255),
            ['d'] = new Color32(227, 186, 104, 255),
            ['h'] = new Color32(255, 228, 166, 255),
        };
        string[] areiaVerao = {
            "aaaaahaaaaaaaaaa",
            "aaadaaaaaaaahaaa",
            "aaaaaaaaaaaaaaaa",
            "aaaaaaaadaaaaaaa",
            "aahaaaaaaaaaaaaa",
            "aaaaaaaaaaaadaaa",
            "aaaaadaaaaaaaaaa",
            "aaaaaaaaaaahaaaa",
            "aaaaaaaaaaaaaaaa",
            "aaahaaaaaaadaaaa",
            "aaaaaaaaaaaaaaaa",
            "aaaaaaadaaaaaaaa",
            "adaaaaaaaaaaaaha",
            "aaaaaaaaaaaaaaaa",
            "aaaaahaaaaaaadaa",
            "aaaaaaaaaaaaaaaa"
        };
        SalvarTexturaDeMapa(PastaPixelArt, "Tile_Areia_Verao.png", areiaVerao, palAreiaVerao, sobrescrever);

        var palCamVerao = new Dictionary<char, Color32>
        {
            ['c'] = new Color32(226, 197, 138, 255),
            ['d'] = new Color32(204, 171, 108, 255),
            ['h'] = new Color32(242, 222, 172, 255),
        };
        string[] camVerao = {
            "ccccchcccccccccc",
            "cccdccccccchcccc",
            "cccccccccccccccc",
            "ccccccccdccccccc",
            "cchccccccccccdcc",
            "cccccccccccccccc",
            "cccccdcccccccccc",
            "ccccccccccchcccc",
            "cccccccccccccccc",
            "ccchccccccdccccc",
            "cccccccccccccccc",
            "ccccccdccccccccc",
            "cdcccccccccchccc",
            "cccccccccccccccc",
            "ccccchcccccdcccc",
            "cccccccccccccccc"
        };
        SalvarTexturaDeMapa(PastaPixelArt, "Tile_Caminho_Verao.png", camVerao, palCamVerao, sobrescrever);

        var palBordaVerao = new Dictionary<char, Color32>
        {
            ['t'] = new Color32(227, 186, 104, 255),
            ['m'] = new Color32(198, 144, 72, 255),
            ['d'] = new Color32(158, 104, 46, 255),
            ['k'] = new Color32(118, 72, 32, 255),
        };
        string[] borda = {
            "tttttttttttttttt",
            "ttmtttttmttttmtt",
            "mmmmmmmmmmmmmmmm",
            "mmdmmmdmmmdmmmdm",
            "dddddddddddddddd",
            "ddkdddkdddkdddkd",
            "dddddddddddddddd",
            "dkdddkdddddkdddk",
            "dddddddddddddddd",
            "dddkdddkddddkddd",
            "dddddddddddddddd",
            "dkdddkdddkdddkdd",
            "dddddddddddddddd",
            "kkkkkkkkkkkkkkkk",
            "kkkkkkkkkkkkkkkk",
            "kkkkkkkkkkkkkkkk"
        };
        SalvarTexturaDeMapa(PastaPixelArt, "Tile_Borda_Verao.png", borda, palBordaVerao, sobrescrever);

        var palAguaVerao = new Dictionary<char, Color32>
        {
            ['a'] = new Color32(42, 179, 214, 255),
            ['m'] = new Color32(64, 201, 232, 255),
            ['h'] = new Color32(155, 239, 255, 255),
        };
        string[] aguaPadrao = {
            "aaaaaaaaaaaaaaaa",
            "aammmmaaaaaaaaaa",
            "aaahhaaaaaaaaaaa",
            "aaaaaaaaaaaaaaaa",
            "aaaaaaaaaammmmaa",
            "aaaaaaaaaaahhaaa",
            "aaaaaaaaaaaaaaaa",
            "aaammmmaaaaaaaaa",
            "aaaahhaaaaaaaaaa",
            "aaaaaaaaaaaaaaaa",
            "aaaaaaaaaaammmma",
            "aaaaaaaaaaaahhaa",
            "aaaaaaaaaaaaaaaa",
            "ammmmaaaaaaaaaaa",
            "aahhaaaaaaaaaaaa",
            "aaaaaaaaaaaaaaaa"
        };
        SalvarTexturaDeMapa(PastaPixelArt, "Tile_Agua_Verao.png", aguaPadrao, palAguaVerao, sobrescrever);

        // --- OUTONO ---
        var palGramaOutono = new Dictionary<char, Color32>
        {
            ['g'] = new Color32(201, 138, 54, 255),
            ['l'] = new Color32(219, 158, 68, 255),
            ['h'] = new Color32(235, 182, 88, 255),
        };
        SalvarTexturaDeMapa(PastaPixelArt, "Tile_Grama_Outono.png", gramaVerao, palGramaOutono, sobrescrever);

        var palFolhasOutono = new Dictionary<char, Color32>
        {
            ['a'] = new Color32(201, 138, 54, 255),
            ['d'] = new Color32(224, 102, 42, 255),
            ['h'] = new Color32(245, 188, 62, 255),
        };
        SalvarTexturaDeMapa(PastaPixelArt, "Tile_Folhas_Outono.png", areiaVerao, palFolhasOutono, sobrescrever);

        var palCamOutono = new Dictionary<char, Color32>
        {
            ['c'] = new Color32(186, 139, 87, 255),
            ['d'] = new Color32(158, 112, 66, 255),
            ['h'] = new Color32(212, 166, 110, 255),
        };
        SalvarTexturaDeMapa(PastaPixelArt, "Tile_Caminho_Outono.png", camVerao, palCamOutono, sobrescrever);

        var palBordaOutono = new Dictionary<char, Color32>
        {
            ['t'] = new Color32(184, 124, 52, 255),
            ['m'] = new Color32(154, 98, 46, 255),
            ['d'] = new Color32(124, 76, 36, 255),
            ['k'] = new Color32(94, 56, 26, 255),
        };
        SalvarTexturaDeMapa(PastaPixelArt, "Tile_Borda_Outono.png", borda, palBordaOutono, sobrescrever);

        var palAguaOutono = new Dictionary<char, Color32>
        {
            ['a'] = new Color32(55, 140, 163, 255),
            ['m'] = new Color32(78, 166, 189, 255),
            ['h'] = new Color32(150, 219, 235, 255),
        };
        SalvarTexturaDeMapa(PastaPixelArt, "Tile_Agua_Outono.png", aguaPadrao, palAguaOutono, sobrescrever);

        // --- INVERNO ---
        var palNeveInverno = new Dictionary<char, Color32>
        {
            ['g'] = new Color32(236, 245, 255, 255),
            ['l'] = new Color32(218, 233, 250, 255),
            ['h'] = new Color32(255, 255, 255, 255),
        };
        SalvarTexturaDeMapa(PastaPixelArt, "Tile_Neve_Inverno.png", gramaVerao, palNeveInverno, sobrescrever);

        var palGeloInverno = new Dictionary<char, Color32>
        {
            ['a'] = new Color32(162, 218, 247, 255),
            ['d'] = new Color32(132, 198, 238, 255),
            ['h'] = new Color32(224, 246, 255, 255),
        };
        SalvarTexturaDeMapa(PastaPixelArt, "Tile_Gelo_Inverno.png", areiaVerao, palGeloInverno, sobrescrever);

        var palCamInverno = new Dictionary<char, Color32>
        {
            ['c'] = new Color32(198, 216, 236, 255),
            ['d'] = new Color32(172, 192, 218, 255),
            ['h'] = new Color32(222, 236, 250, 255),
        };
        SalvarTexturaDeMapa(PastaPixelArt, "Tile_Caminho_Inverno.png", camVerao, palCamInverno, sobrescrever);

        var palBordaInverno = new Dictionary<char, Color32>
        {
            ['t'] = new Color32(226, 240, 255, 255),
            ['m'] = new Color32(140, 166, 198, 255),
            ['d'] = new Color32(102, 128, 162, 255),
            ['k'] = new Color32(72, 94, 128, 255),
        };
        SalvarTexturaDeMapa(PastaPixelArt, "Tile_Borda_Inverno.png", borda, palBordaInverno, sobrescrever);

        var palAguaInverno = new Dictionary<char, Color32>
        {
            ['a'] = new Color32(46, 111, 163, 255),
            ['m'] = new Color32(68, 139, 194, 255),
            ['h'] = new Color32(155, 212, 255, 255),
        };
        SalvarTexturaDeMapa(PastaPixelArt, "Tile_Agua_Inverno.png", aguaPadrao, palAguaInverno, sobrescrever);

        // --- VULCANICA ---
        // Basalto ardósia médio legível (#666070) para excelente leitura do Player e recursos
        var palBasaltoVulc = new Dictionary<char, Color32>
        {
            ['g'] = new Color32(102, 96, 112, 255),
            ['l'] = new Color32(118, 111, 129, 255),
            ['h'] = new Color32(134, 126, 146, 255),
        };
        SalvarTexturaDeMapa(PastaPixelArt, "Tile_Basalto_Vulcanica.png", gramaVerao, palBasaltoVulc, sobrescrever);

        var palCinzaVulc = new Dictionary<char, Color32>
        {
            ['a'] = new Color32(114, 108, 124, 255),
            ['d'] = new Color32(94, 88, 104, 255),
            ['h'] = new Color32(255, 132, 56, 255),
        };
        SalvarTexturaDeMapa(PastaPixelArt, "Tile_Cinza_Vulcanica.png", areiaVerao, palCinzaVulc, sobrescrever);

        var palCamVulc = new Dictionary<char, Color32>
        {
            ['c'] = new Color32(134, 126, 146, 255),
            ['d'] = new Color32(112, 104, 124, 255),
            ['h'] = new Color32(156, 148, 168, 255),
        };
        SalvarTexturaDeMapa(PastaPixelArt, "Tile_Caminho_Vulcanica.png", camVerao, palCamVulc, sobrescrever);

        var palBordaVulc = new Dictionary<char, Color32>
        {
            ['t'] = new Color32(102, 96, 112, 255),
            ['m'] = new Color32(84, 78, 94, 255),
            ['d'] = new Color32(66, 61, 76, 255),
            ['k'] = new Color32(218, 88, 36, 255),
        };
        SalvarTexturaDeMapa(PastaPixelArt, "Tile_Borda_Vulcanica.png", borda, palBordaVulc, sobrescrever);

        var palLavaVulc = new Dictionary<char, Color32>
        {
            ['a'] = new Color32(255, 107, 26, 255),
            ['m'] = new Color32(255, 156, 42, 255),
            ['h'] = new Color32(255, 224, 88, 255),
        };
        SalvarTexturaDeMapa(PastaPixelArt, "Tile_Lava_Vulcanica.png", aguaPadrao, palLavaVulc, sobrescrever);
    }
}
