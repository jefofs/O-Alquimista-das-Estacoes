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
        Debug.Log("[GeradorSpritesPixelArt] Sprites pixel art gerados e importados com sucesso!");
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
            ['k'] = new Color32(26, 20, 42, 255),     // Contorno escuro
            ['p'] = new Color32(106, 60, 178, 255),   // Roxo principal
            ['l'] = new Color32(148, 98, 224, 255),   // Roxo claro (brilho)
            ['d'] = new Color32(68, 36, 124, 255),    // Roxo escuro (sombra)
            ['g'] = new Color32(245, 202, 74, 255),   // Dourado (faixa/fecho)
            ['s'] = new Color32(248, 212, 176, 255),  // Pele
            ['r'] = new Color32(236, 152, 148, 255),  // Bochecha
            ['e'] = new Color32(22, 18, 30, 255),     // Olhos
            ['b'] = new Color32(74, 46, 36, 255),     // Botas
            ['c'] = new Color32(94, 228, 240, 255),   // Frasco de poção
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
            ['k'] = new Color32(20, 56, 30, 255),     // Contorno verde escuro
            ['d'] = new Color32(34, 102, 46, 255),    // Folha sombra
            ['g'] = new Color32(58, 148, 64, 255),    // Folha base
            ['l'] = new Color32(102, 194, 88, 255),   // Folha luz
            ['f'] = new Color32(232, 46, 82, 255),    // Fruta vermelha/rosa
            ['h'] = new Color32(255, 168, 188, 255),  // Brilho da fruta
            ['b'] = new Color32(94, 62, 36, 255),     // Galhinho base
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
            "klgfggggggfhlJdk".Replace('J', 'g'),
            "kggfhgggggfffddk",
            "kggffggggggggddk",
            "kggggggfhgggdddk",
            "kdgggggffggfhdDk".Replace('D', 'd'),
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
            ['k'] = new Color32(72, 22, 16, 255),     // Contorno vinho/escuro
            ['d'] = new Color32(192, 48, 24, 255),    // Sombra vermelha
            ['o'] = new Color32(242, 86, 36, 255),    // Corpo laranja-fogo
            ['l'] = new Color32(255, 146, 62, 255),   // Luz laranja clara
            ['w'] = new Color32(255, 244, 214, 255),  // Brilho especular
            ['y'] = new Color32(255, 232, 74, 255),   // Olho amarelo
            ['e'] = new Color32(34, 14, 14, 255),     // Pupila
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
                if (d <= 0.65f)
                {
                    tex.SetPixel(x, y, new Color(0f, 0f, 0f, 0.36f));
                }
                else if (d <= 1.0f)
                {
                    tex.SetPixel(x, y, new Color(0f, 0f, 0f, 0.18f));
                }
                else
                {
                    tex.SetPixel(x, y, new Color(0f, 0f, 0f, 0f));
                }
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
            ['g'] = new Color32(106, 198, 86, 255),   // Grama base primavera
            ['l'] = new Color32(132, 218, 102, 255),  // Tufinho claro
            ['d'] = new Color32(84, 174, 68, 255),    // Tufinho sombra
            ['w'] = new Color32(255, 250, 232, 255),  // Pétala branca
            ['y'] = new Color32(252, 218, 72, 255),   // Miolo / flor amarela
            ['r'] = new Color32(246, 126, 162, 255),  // Flor rosa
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
            ['t'] = new Color32(218, 184, 122, 255),  // Terra clara
            ['d'] = new Color32(194, 156, 98, 255),   // Terra sombra
            ['l'] = new Color32(236, 206, 148, 255),  // Luz / areia
            ['p'] = new Color32(174, 148, 118, 255),  // Pedrinha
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
            ['g'] = new Color32(84, 174, 68, 255),    // Beira de grama
            ['l'] = new Color32(166, 118, 72, 255),   // Terra clara topo
            ['t'] = new Color32(138, 92, 54, 255),    // Terra média
            ['d'] = new Color32(106, 66, 38, 255),    // Terra escura
            ['k'] = new Color32(78, 46, 28, 255),     // Sombra profunda
            ['e'] = new Color32(168, 236, 248, 255),  // Espuma da água
            ['a'] = new Color32(46, 168, 204, 255),   // Água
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
            ['a'] = new Color32(46, 168, 204, 255),   // Água turquesa vibrante
            ['d'] = new Color32(36, 148, 186, 255),   // Água funda sutil
            ['l'] = new Color32(94, 206, 232, 255),   // Onda clara
            ['w'] = new Color32(158, 234, 248, 255),  // Brilho de onda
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
}
