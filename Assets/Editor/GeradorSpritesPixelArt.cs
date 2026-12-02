using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

public static class GeradorSpritesPixelArt
{
    private const string PastaDestino = "Assets/Sprites/PixelArt";

    [MenuItem("Alquimista/Gerar Sprites Pixel Art")]
    public static void GerarTodosMenu()
    {
        GerarTodos(false);
        Debug.Log("[GeradorSpritesPixelArt] Todos os sprites pixel art gerados e importados com sucesso!");
    }

    public static void GerarTodos(bool sobrescrever = false)
    {
        if (!Directory.Exists(PastaDestino))
        {
            Directory.CreateDirectory(PastaDestino);
        }

        GerarAlquimista(sobrescrever);
        GerarArbustos(sobrescrever);
        GerarSlime(sobrescrever);
        GerarSombraOval(sobrescrever);
        GerarTilesIlha(sobrescrever);
        GerarParticulaBrilho(sobrescrever);
        GerarFerramentasEEfeitos(sobrescrever);
        GerarDropsColetaveis(sobrescrever);
        GerarFendaEDecoracoes(sobrescrever);

        AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
        ConfigurarImportacaoTodos();
    }

    private static void ConfigurarImportacaoTodos()
    {
        string[] arquivos = Directory.GetFiles(PastaDestino, "*.png");
        foreach (string caminhoSistema in arquivos)
        {
            string caminhoAsset = caminhoSistema.Replace("\\", "/");
            TextureImporter importer = AssetImporter.GetAtPath(caminhoAsset) as TextureImporter;
            if (importer == null) continue;

            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = 16f;
            importer.filterMode = FilterMode.Point;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();
        }
    }

    private static void SalvarTexturaDeMapa(string nomeArquivo, string[] linhas, Dictionary<char, Color32> paleta, bool sobrescrever)
    {
        string caminho = $"{PastaDestino}/{nomeArquivo}";
        if (!sobrescrever && File.Exists(caminho)) return;

        int altura = linhas.Length;
        int largura = linhas[0].Length;
        Texture2D tex = new Texture2D(largura, altura, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Point;

        for (int y = 0; y < altura; y++)
        {
            string linha = linhas[altura - 1 - y];
            for (int x = 0; x < largura; x++)
            {
                char c = x < linha.Length ? linha[x] : '.';
                if (paleta.TryGetValue(c, out Color32 cor))
                {
                    tex.SetPixel(x, y, cor);
                }
                else
                {
                    tex.SetPixel(x, y, new Color32(0, 0, 0, 0));
                }
            }
        }

        tex.Apply();
        File.WriteAllBytes(caminho, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
    }

    private static void GerarAlquimista(bool sobrescrever)
    {
        var paleta = new Dictionary<char, Color32>
        {
            ['.'] = new Color32(0, 0, 0, 0),
            ['k'] = new Color32(26, 20, 42, 255),
            ['p'] = new Color32(106, 60, 178, 255),
            ['l'] = new Color32(148, 98, 224, 255),
            ['d'] = new Color32(68, 36, 124, 255),
            ['g'] = new Color32(245, 202, 74, 255),
            ['s'] = new Color32(248, 212, 176, 255),
            ['r'] = new Color32(236, 152, 148, 255),
            ['e'] = new Color32(22, 18, 30, 255),
            ['b'] = new Color32(74, 46, 36, 255),
            ['c'] = new Color32(94, 228, 240, 255),
        };

        string[] linhas = new string[]
        {
            "......kkkk......",
            ".....kplppk.....",
            "....kplpppk.....",
            "...kplppppdk....",
            "..kgggggggggk...",
            ".kkpppppppppkk..",
            "..kkssssssskk...",
            "...kseesesk.....",
            "...ksrssrsk.....",
            "..kkdppppdkk....",
            ".kplppggpplpk...",
            ".kplppddpplpk...",
            "..kpppccpppk....",
            "...kddddddk.....",
            "...kbbkkbbk.....",
            "....kk..kk......"
        };

        SalvarTexturaDeMapa("Alquimista_Idle.png", linhas, paleta, sobrescrever);
    }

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
            "....kkkkkkkk....",
            "..kkllggggggkk..",
            ".klllggggggggdk.",
            ".kllgggggglggdk.",
            "kllgglggggggggdk",
            "klgggggggggllgdk",
            "kggggggggggggddk",
            "kgggglgggggggddk",
            "kgggggggggggdddk",
            "kdgggggggggddddk",
            "kddgggggggdddddk",
            ".kddddddddddddk.",
            ".kkddddddddddkk.",
            "...kkkbbbbkkk...",
            ".....kkkkkk.....",
            "................"
        };

        string[] comFrutas = new string[]
        {
            "....kkkkkkkk....",
            "..kkllggggggkk..",
            ".klllggfhggggdk.",
            ".kllgggffglggdk.",
            "kllgglggggggggdk",
            "klgfggggggfhlggk",
            "kggfhgggggfffddk",
            "kggffggggggggddk",
            "kggggggfhgggdddk",
            "kdgggggffggfhddk",
            "kddggggggggffddk",
            ".kddddddddddddk.",
            ".kkddddddddddkk.",
            "...kkkbbbbkkk...",
            ".....kkkkkk.....",
            "................"
        };

        SalvarTexturaDeMapa("Arbusto_Vazio.png", vazio, paleta, sobrescrever);
        SalvarTexturaDeMapa("Arbusto_ComFrutas.png", comFrutas, paleta, sobrescrever);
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
            "................",
            ".....kkkkkk.....",
            "...kkllllllkk...",
            "..kllwwllloook..",
            ".kllwlllooooook.",
            ".kllloooooooook.",
            "kloooooooooooook",
            "koookkkoookkkook",
            "koookykoookykooo".Substring(0, 15) + "k",
            "koookekoookekook",
            "kooooooooooooodk",
            "kdoooooooooooddk",
            "kdddoooooooodddk",
            ".kddddddddddddk.",
            "..kkkkkkkkkkkk..",
            "................"
        };

        SalvarTexturaDeMapa("Slime_Elemental.png", linhas, paleta, sobrescrever);
    }

    private static void GerarSombraOval(bool sobrescrever)
    {
        string caminho = $"{PastaDestino}/Sombra_Oval.png";
        if (!sobrescrever && File.Exists(caminho)) return;

        int w = 16;
        int h = 16;
        Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Point;

        Vector2 centro = new Vector2(7.5f, 7.5f);
        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                float dx = (x - centro.x) / 6.5f;
                float dy = (y - centro.y) / 3.4f;
                float d = dx * dx + dy * dy;
                if (d <= 0.65f) tex.SetPixel(x, y, new Color(0f, 0f, 0f, 0.36f));
                else if (d <= 1.0f) tex.SetPixel(x, y, new Color(0f, 0f, 0f, 0.18f));
                else tex.SetPixel(x, y, new Color(0f, 0f, 0f, 0f));
            }
        }

        tex.Apply();
        File.WriteAllBytes(caminho, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
    }

    private static void GerarTilesIlha(bool sobrescrever)
    {
        var paletaGrama = new Dictionary<char, Color32>
        {
            ['g'] = new Color32(106, 198, 86, 255),
            ['l'] = new Color32(132, 218, 102, 255),
            ['d'] = new Color32(84, 174, 68, 255),
            ['w'] = new Color32(255, 250, 232, 255),
            ['y'] = new Color32(252, 218, 72, 255),
            ['r'] = new Color32(246, 126, 162, 255),
        };

        string[] grama = new string[]
        {
            "gggggggggggggggg",
            "gglggggggggggggg",
            "ggdgggggggglgggg",
            "gggggggggggdgggg",
            "ggggglgggggggggg",
            "gggggdgggggggggg",
            "gggggggggggglggg",
            "ggggggggggggdggg",
            "glgggggggggggggg",
            "gdgggggglggggggg",
            "ggggggggdggggggg",
            "gggggggggggggggg",
            "ggglgggggggglggg",
            "gggdggggggggdggg",
            "gggggggggggggggg",
            "gggggggglggggggg"
        };

        string[] gramaFlor = new string[]
        {
            "gggggggggggggggg",
            "gggwgggggggggggg",
            "ggwywgggggglgggg",
            "gggwgggggggdgggg",
            "gggggggggggggggg",
            "ggggggggggrggggg",
            "gggggggggryrgggg",
            "ggggggggggrggggg",
            "glgggggggggggggg",
            "gdgggggggggggggg",
            "ggggwggggggggggg",
            "gggwywgggggglggg",
            "ggggwgggggggdggg",
            "gggggggggggggggg",
            "gggggggggggygggg",
            "gggggggggggggggg"
        };

        SalvarTexturaDeMapa("Tile_Grama.png", grama, paletaGrama, sobrescrever);
        SalvarTexturaDeMapa("Tile_GramaFlor.png", gramaFlor, paletaGrama, sobrescrever);

        var paletaCaminho = new Dictionary<char, Color32>
        {
            ['t'] = new Color32(218, 184, 122, 255),
            ['d'] = new Color32(194, 156, 98, 255),
            ['l'] = new Color32(236, 206, 148, 255),
            ['p'] = new Color32(174, 148, 118, 255),
        };

        string[] caminho = new string[]
        {
            "tttlttttttttdttt",
            "ttttttddtttttttt",
            "ttpppttttttltttt",
            "ttddtttttttttttt",
            "ttttttttttlttptt",
            "tltttttttttttdtt",
            "tttttdtttttttttt",
            "ttttttttttdttttt",
            "tttttltttttttttt",
            "ttdttttttppptttt",
            "tttttttttddttttt",
            "tttttttttttttltt",
            "tltttppptttttttt",
            "tttttddttttttdtt",
            "tttttttttltttttt",
            "ttdttttttttttttt"
        };

        SalvarTexturaDeMapa("Tile_Caminho.png", caminho, paletaCaminho, sobrescrever);

        var paletaBorda = new Dictionary<char, Color32>
        {
            ['g'] = new Color32(84, 174, 68, 255),
            ['l'] = new Color32(166, 118, 72, 255),
            ['t'] = new Color32(138, 92, 54, 255),
            ['d'] = new Color32(106, 66, 38, 255),
            ['k'] = new Color32(78, 46, 28, 255),
            ['e'] = new Color32(168, 236, 248, 255),
            ['a'] = new Color32(46, 168, 204, 255),
        };

        string[] bordaTerra = new string[]
        {
            "gggggggggggggggg",
            "gglgggglgggglggg",
            "llllllllllllllll",
            "llttllttllttlltt",
            "tttttttttttttttt",
            "ttddttttttddtttt",
            "ttttttddtttttttt",
            "tddddddddddddddt",
            "ddkddddkddddkddd",
            "dddddddddddddddd",
            "dkkkddkkkddkkkdd",
            "kkkkkkkkkkkkkkkk",
            "eeeeaeeeeeaeeeee",
            "aaeeaaaeeaaaeeaa",
            "aaaaaaaaaaaaaaaa",
            "aaaaaaaaaaaaaaaa"
        };

        SalvarTexturaDeMapa("Tile_BordaTerra.png", bordaTerra, paletaBorda, sobrescrever);

        var paletaAgua = new Dictionary<char, Color32>
        {
            ['a'] = new Color32(46, 168, 204, 255),
            ['d'] = new Color32(36, 148, 186, 255),
            ['l'] = new Color32(94, 206, 232, 255),
            ['w'] = new Color32(158, 234, 248, 255),
        };

        string[] agua = new string[]
        {
            "aaaaaaaaaaaaaaaa",
            "aaaaaaaaaaaaaaaa",
            "aaallwaaaaaaaaaa",
            "aaaaaaaadaaaaaaa",
            "aaaaaaaaaaaaaaaa",
            "aaaaaaaaaaallaaa",
            "aaaaaaaaaaaaaaaa",
            "aaadaaaaaaaaaaaa",
            "aaaaaaaaaaaaaaaa",
            "aaaaaaaallwaaaaa",
            "aaaaaaaaaaaaaaaa",
            "aaaaaaaaaaaaadaa",
            "aallaaaaaaaaaaaa",
            "aaaaaaaaaaaaaaaa",
            "aaaaaaaaadaaaaaa",
            "aaaaaaaaaaaaaaaa"
        };

        SalvarTexturaDeMapa("Tile_Agua.png", agua, paletaAgua, sobrescrever);

        // Tile_PonteMadeira.png (tábuas horizontais/verticais com corrimão discreto)
        var paletaPonte = new Dictionary<char, Color32>
        {
            ['k'] = new Color32(66, 40, 20, 255),
            ['d'] = new Color32(124, 78, 38, 255),
            ['m'] = new Color32(166, 112, 58, 255),
            ['l'] = new Color32(198, 146, 84, 255),
            ['n'] = new Color32(78, 86, 98, 255), // Prego
        };

        string[] ponte = new string[]
        {
            "kkkkkkkkkkkkkkkk",
            "dddddddddddddddd",
            "lllklmlklllklmlk",
            "mmmkmmmkmmmkmmmk",
            "nmmknmmknmmknmmk",
            "mmmkmmmkmmmkmmmk",
            "dddkdddkdddkdddk",
            "lllklmlklllklmlk",
            "mmmkmmmkmmmkmmmk",
            "mmmkmmmkmmmkmmmk",
            "nmmknmmknmmknmmk",
            "mmmkmmmkmmmkmmmk",
            "dddkdddkdddkdddk",
            "lllklmlklllklmlk",
            "dddddddddddddddd",
            "kkkkkkkkkkkkkkkk"
        };

        SalvarTexturaDeMapa("Tile_PonteMadeira.png", ponte, paletaPonte, sobrescrever);
    }

    private static void GerarParticulaBrilho(bool sobrescrever)
    {
        string caminho = $"{PastaDestino}/Particula_Brilho.png";
        if (!sobrescrever && File.Exists(caminho)) return;

        Texture2D tex = new Texture2D(4, 4, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Point;
        Color[] pixels = new Color[16];
        for (int i = 0; i < pixels.Length; i++) pixels[i] = Color.white;
        tex.SetPixels(pixels);
        tex.Apply();

        File.WriteAllBytes(caminho, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
    }

    private static void GerarFerramentasEEfeitos(bool sobrescrever)
    {
        // 1. Ferramenta_Picareta.png (cabo de madeira + cabeça cinza-azulada)
        var paletaPic = new Dictionary<char, Color32>
        {
            ['.'] = new Color32(0, 0, 0, 0),
            ['k'] = new Color32(28, 24, 34, 255),
            ['w'] = new Color32(158, 102, 52, 255),   // Cabo madeira
            ['b'] = new Color32(114, 68, 32, 255),    // Cabo sombra
            ['s'] = new Color32(142, 168, 198, 255),  // Aço cinza-azulado
            ['l'] = new Color32(204, 224, 244, 255),  // Brilho do aço
            ['d'] = new Color32(92, 114, 142, 255),   // Sombra do aço
        };

        string[] picareta = new string[]
        {
            "......kkkkk.....",
            "....kklllllkk...",
            "...klssssssslk..",
            "..kssddkssddssk.",
            "..kdk..kwwk.kdk.",
            ".......kwwk.....",
            "......kwwbk.....",
            ".....kwwbk......",
            "....kwwbk.......",
            "...kwwbk........",
            "..kwwbk.........",
            "..kbbk..........",
            "...kk...........",
            "................",
            "................",
            "................"
        };
        SalvarTexturaDeMapa("Ferramenta_Picareta.png", picareta, paletaPic, sobrescrever);

        // 2. Ferramenta_Espada.png (cabo dourado + lâmina ciano/prateada brilhante)
        var paletaEsp = new Dictionary<char, Color32>
        {
            ['.'] = new Color32(0, 0, 0, 0),
            ['k'] = new Color32(24, 22, 36, 255),
            ['c'] = new Color32(82, 224, 244, 255),   // Lâmina ciano
            ['w'] = new Color32(226, 252, 255, 255),  // Brilho prateado
            ['b'] = new Color32(42, 152, 186, 255),   // Sombra lâmina
            ['g'] = new Color32(248, 202, 68, 255),   // Guarda dourada
            ['d'] = new Color32(186, 134, 34, 255),   // Sombra dourada
            ['p'] = new Color32(142, 62, 204, 255),   // Gema alquímica roxa
        };

        string[] espada = new string[]
        {
            "............kk..",
            "...........kwwk.",
            "..........kwwck.",
            ".........kwwcbk.",
            "........kwwcbk..",
            ".......kwwcbk...",
            "......kwwcbk....",
            "...kk.kwwcbk....",
            "..kggkkwcbk.....",
            "...kgggpdk......",
            "....kdgkggk.....",
            "...kdwk..kk.....",
            "..kdwk..........",
            ".kggk...........",
            ".kdk............",
            "..k............."
        };
        SalvarTexturaDeMapa("Ferramenta_Espada.png", espada, paletaEsp, sobrescrever);

        // 3. Efeito_Corte.png (arco slash semi-transparente pixel art)
        var paletaSlash = new Dictionary<char, Color32>
        {
            ['.'] = new Color32(0, 0, 0, 0),
            ['w'] = new Color32(255, 255, 255, 230),
            ['c'] = new Color32(138, 240, 255, 190),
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
        SalvarTexturaDeMapa("Efeito_Corte.png", slash, paletaSlash, sobrescrever);
    }

    private static void GerarDropsColetaveis(bool sobrescrever)
    {
        // Drop_Madeira.png (torinha cortada)
        var palMad = new Dictionary<char, Color32>
        {
            ['.'] = new Color32(0, 0, 0, 0),
            ['k'] = new Color32(52, 30, 16, 255),
            ['b'] = new Color32(138, 86, 44, 255),
            ['d'] = new Color32(102, 58, 26, 255),
            ['l'] = new Color32(182, 128, 72, 255),
            ['c'] = new Color32(226, 186, 128, 255),
        };
        string[] dropMadeira = new string[]
        {
            "................",
            "................",
            "................",
            "....kkkkkkkk....",
            "..kkllllllllkk..",
            ".kcckbbbbbbbbbk.",
            "kclckbllbbbbbbdk",
            "kccckbbbbddbbbdk",
            "kcdckbbbbbddbbdk",
            ".kcckdddddddddk.",
            "..kkddddddddkk..",
            "....kkkkkkkk....",
            "................",
            "................",
            "................",
            "................"
        };
        SalvarTexturaDeMapa("Drop_Madeira.png", dropMadeira, palMad, sobrescrever);

        // Drop_Pedra.png (pedregulho facetado cinza)
        var palPedra = new Dictionary<char, Color32>
        {
            ['.'] = new Color32(0, 0, 0, 0),
            ['k'] = new Color32(44, 48, 56, 255),
            ['l'] = new Color32(198, 206, 218, 255),
            ['m'] = new Color32(144, 152, 164, 255),
            ['d'] = new Color32(98, 106, 118, 255),
        };
        string[] dropPedra = new string[]
        {
            "................",
            "................",
            ".....kkkkkk.....",
            "...kkllllllkk...",
            "..klllmmmmmmmk..",
            ".kllmmmmmmmmdmk.",
            ".klmmmmmmmddddk.",
            "kmmmmmmmmdddddk.",
            "kmmmmmmmddddddk.",
            ".kmmddddddddddk.",
            ".kddddddddddddk.",
            "..kkddddddddkk..",
            "....kkkkkkkk....",
            "................",
            "................",
            "................"
        };
        SalvarTexturaDeMapa("Drop_Pedra.png", dropPedra, palPedra, sobrescrever);

        // Drop_Fruta.png (fruta silvestre vermelha com folhinha verde)
        var palFruta = new Dictionary<char, Color32>
        {
            ['.'] = new Color32(0, 0, 0, 0),
            ['k'] = new Color32(58, 18, 28, 255),
            ['g'] = new Color32(72, 186, 68, 255),
            ['l'] = new Color32(124, 224, 96, 255),
            ['r'] = new Color32(236, 46, 80, 255),
            ['d'] = new Color32(174, 24, 54, 255),
            ['w'] = new Color32(255, 198, 210, 255),
        };
        string[] dropFruta = new string[]
        {
            "................",
            ".......kkk......",
            "......kllgk.....",
            ".....kkggk......",
            "....krrrrrk.....",
            "...krrwwrrrk....",
            "..krrwrrrrrdk...",
            "..krrrrrrrrdk...",
            "..krrrrrrrddk...",
            "..kdrrrrrrddk...",
            "...kddrrrddk....",
            "....kdddddk.....",
            ".....kkkkk......",
            "................",
            "................",
            "................"
        };
        SalvarTexturaDeMapa("Drop_Fruta.png", dropFruta, palFruta, sobrescrever);

        // Drop_Cristal.png (fragmento de cristal azul brilhante)
        var palCristal = new Dictionary<char, Color32>
        {
            ['.'] = new Color32(0, 0, 0, 0),
            ['k'] = new Color32(20, 54, 86, 255),
            ['w'] = new Color32(216, 252, 255, 255),
            ['l'] = new Color32(96, 232, 252, 255),
            ['c'] = new Color32(36, 178, 234, 255),
            ['d'] = new Color32(24, 114, 182, 255),
        };
        string[] dropCristal = new string[]
        {
            "................",
            ".......kk.......",
            "......kwwk......",
            ".....kwwllk.....",
            "....kwwllcck....",
            "...kwwllcccck...",
            "...kwllccccdk...",
            "..kwllccccddk...",
            "..kllccccdddk...",
            "...klcccdddk....",
            "....kccdddk.....",
            ".....kcddk......",
            "......kdk.......",
            ".......k........",
            "................",
            "................"
        };
        SalvarTexturaDeMapa("Drop_Cristal.png", dropCristal, palCristal, sobrescrever);

        // Drop_Essencia.png (orbe/frasco luminoso roxo-magenta)
        var palEss = new Dictionary<char, Color32>
        {
            ['.'] = new Color32(0, 0, 0, 0),
            ['k'] = new Color32(48, 16, 66, 255),
            ['w'] = new Color32(255, 226, 255, 255),
            ['l'] = new Color32(236, 114, 255, 255),
            ['m'] = new Color32(182, 54, 234, 255),
            ['d'] = new Color32(118, 28, 168, 255),
            ['g'] = new Color32(246, 206, 82, 255),
        };
        string[] dropEssencia = new string[]
        {
            "................",
            "......kkkk......",
            "......kggk......",
            ".....kkmmkk.....",
            "....kllmmddk....",
            "...kllwwmmddk...",
            "..kllwmmmmddk...",
            "..klmmmmmmddk...",
            "..klmmmmmmddk...",
            "..kmmmmmmdddk...",
            "...kmmmmdddk....",
            "....kdddddk.....",
            ".....kkkkk......",
            "................",
            "................",
            "................"
        };
        SalvarTexturaDeMapa("Drop_Essencia.png", dropEssencia, palEss, sobrescrever);
    }

    private static void GerarFendaEDecoracoes(bool sobrescrever)
    {
        // Fenda_Elemental.png (fenda sombria com cristais roxos no chão)
        var palFenda = new Dictionary<char, Color32>
        {
            ['.'] = new Color32(0, 0, 0, 0),
            ['k'] = new Color32(22, 10, 34, 255),
            ['v'] = new Color32(58, 20, 92, 255),
            ['p'] = new Color32(142, 46, 214, 255),
            ['m'] = new Color32(216, 86, 252, 255),
            ['w'] = new Color32(252, 214, 255, 255),
            ['r'] = new Color32(74, 62, 86, 255),
        };
        string[] fenda = new string[]
        {
            "......k..k......",
            ".....kpk.kpk....",
            "...kkpmpkkmpkk..",
            "..krrvppkkppvrk.",
            ".krvvppmmmmppvrk",
            ".kvvpmmwwwwmmvvk",
            "kvvpmmwwkkwwmpvk",
            "kvpmmwkkkkkwmmpk",
            "kvpmmwkkkkkwmmpk",
            "kvvpmmwwkkwwmpvk",
            ".kvvpmmwwwwmmvvk",
            ".krvvppmmmmppvrk",
            "..krrvppppppvrk.",
            "...kkrrvvvvrrkk.",
            ".....kkkkkkkk...",
            "................"
        };
        SalvarTexturaDeMapa("Fenda_Elemental.png", fenda, palFenda, sobrescrever);

        // Decor_FlorAmarela.png
        var palFlorAm = new Dictionary<char, Color32>
        {
            ['.'] = new Color32(0, 0, 0, 0),
            ['g'] = new Color32(56, 146, 58, 255),
            ['y'] = new Color32(255, 224, 64, 255),
            ['o'] = new Color32(236, 152, 34, 255),
            ['w'] = new Color32(255, 252, 206, 255),
        };
        string[] florAm = new string[]
        {
            "................",
            "................",
            "......yy........",
            ".....ywy........",
            "....yyoyy.......",
            ".....yyy....yy..",
            "......g....yoy..",
            ".....gg.....g...",
            "......g....gg...",
            "....yy..........",
            "...yoy...g......",
            "....g........... ",
            "................",
            "................",
            "................",
            "................"
        };
        for (int i = 0; i < florAm.Length; i++) florAm[i] = florAm[i].TrimEnd().PadRight(16, '.');
        SalvarTexturaDeMapa("Decor_FlorAmarela.png", florAm, palFlorAm, sobrescrever);

        // Decor_FlorAzul.png
        var palFlorAz = new Dictionary<char, Color32>
        {
            ['.'] = new Color32(0, 0, 0, 0),
            ['g'] = new Color32(52, 148, 72, 255),
            ['b'] = new Color32(84, 178, 255, 255),
            ['w'] = new Color32(226, 246, 255, 255),
            ['d'] = new Color32(46, 118, 212, 255),
        };
        string[] florAz = new string[]
        {
            "................",
            "................",
            "........bb......",
            ".......bwb......",
            "......bbdbb.....",
            "...bb..bbb......",
            "..bwb...g.......",
            "...g...gg.......",
            "........g.......",
            "..........bb....",
            ".........bwb....",
            "..........g.....",
            "................",
            "................",
            "................",
            "................"
        };
        SalvarTexturaDeMapa("Decor_FlorAzul.png", florAz, palFlorAz, sobrescrever);

        // Decor_Cogumelo.png
        var palCog = new Dictionary<char, Color32>
        {
            ['.'] = new Color32(0, 0, 0, 0),
            ['k'] = new Color32(54, 24, 28, 255),
            ['r'] = new Color32(224, 62, 62, 255),
            ['w'] = new Color32(252, 242, 224, 255),
            ['s'] = new Color32(226, 206, 174, 255),
        };
        string[] cog = new string[]
        {
            "................",
            "................",
            ".....kkkkk......",
            "...kkrrwrrkk....",
            "..krrwrrrrrrk...",
            "..krrrrrwrrrk...",
            "..kkkkkkkkkkk...",
            ".....kwwsk......",
            ".....kwwsk......",
            ".....ksssk..kkk.",
            "......kkk..krwrk",
            "...........kkkkk",
            "............kwsk",
            ".............kk.",
            "................",
            "................"
        };
        SalvarTexturaDeMapa("Decor_Cogumelo.png", cog, palCog, sobrescrever);

        // Decor_Pedrinha.png
        var palPedrinha = new Dictionary<char, Color32>
        {
            ['.'] = new Color32(0, 0, 0, 0),
            ['k'] = new Color32(62, 68, 76, 255),
            ['l'] = new Color32(182, 190, 202, 255),
            ['m'] = new Color32(132, 140, 152, 255),
        };
        string[] pedrinha = new string[]
        {
            "................",
            "................",
            "................",
            "................",
            ".....kkkk.......",
            "....kllmmk......",
            "....kmmmmk......",
            ".....kkkk...kkk.",
            "...........klmk.",
            "..kkk.......kkk.",
            ".klmk...........",
            "..kkk...........",
            "................",
            "................",
            "................",
            "................"
        };
        SalvarTexturaDeMapa("Decor_Pedrinha.png", pedrinha, palPedrinha, sobrescrever);

        // Decor_Toco.png
        var palToco = new Dictionary<char, Color32>
        {
            ['.'] = new Color32(0, 0, 0, 0),
            ['k'] = new Color32(52, 32, 18, 255),
            ['c'] = new Color32(224, 186, 128, 255),
            ['r'] = new Color32(188, 142, 86, 255),
            ['b'] = new Color32(126, 78, 42, 255),
            ['d'] = new Color32(92, 54, 28, 255),
        };
        string[] toco = new string[]
        {
            "................",
            "................",
            "....kkkkkkkk....",
            "..kkcccccccckk..",
            ".kccrrccccrrcck.",
            ".kcccrccccrccck.",
            ".kkccccccccckkk.",
            ".kbbkkkkkkkkbbk.",
            ".kbbbbddddbbbbk.",
            ".kbbbddddddbbbk.",
            "kkbbddddddddbbkk",
            "kddkddddddddkddk",
            ".kk.kkkkkkkk.kk.",
            "................",
            "................",
            "................"
        };
        SalvarTexturaDeMapa("Decor_Toco.png", toco, palToco, sobrescrever);
    }
}
