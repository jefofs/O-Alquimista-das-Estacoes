using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;
using UnityEngine.UI;

/// <summary>
/// Construtor automatizado das Ilhas 2 a 5, tiles sazonais, recurso Raiz,
/// HUD de 6 recursos e Build Settings completos.
/// </summary>
public static partial class ConstrutorIlhas
{
    private const string PastaTiles = "Assets/Sprites/PixelArt/Tiles";
    private const string PastaPixelArt = "Assets/Sprites/PixelArt";
    private const string CenaIlha1 = "Assets/Scenes/Ilha_01_Primavera.unity";

    private enum EstacaoIlha
    {
        Verao,
        Outono,
        Inverno,
        Vulcanica
    }

    private sealed class ConfigIlha
    {
        public EstacaoIlha Estacao;
        public string CaminhoCena;
        public string NomeProximaCena;
        public bool IniciarComPicareta;
        public bool IniciarComEspada;

        public string TileAgua;
        public string TileBorda;
        public string TileSoloPrincipal;
        public string TileSoloSecundario;
        public string TileCaminho;
        public string TilePonte;
        public Color CorFundoCamera;

        public Color TintArvore;
        public Color TintRocha;
        public Color TintCristal;
        public Color TintSlime;
        public float VelocidadeSlime;
        public int VidaSlime;
        public int VidaFenda;
        public int QtdSlimesIniciais;

        public string NomeEstacaoHUD;
        public string TituloE1;
        public TipoIngrediente E1TipoA;
        public int E1MetaA;
        public bool E1TemB;
        public TipoIngrediente E1TipoB;
        public int E1MetaB;

        public string TituloE2;
        public TipoIngrediente E2TipoA;
        public int E2MetaA;
        public bool E2TemB;
        public TipoIngrediente E2TipoB;
        public int E2MetaB;

        public string TituloE3;
        public TipoIngrediente E3TipoA;
        public int E3MetaA;
        public float DuracaoFervura;

        public int QtdArvores;
        public int QtdRochas;
        public int QtdCristais;
        public int QtdRaizes;

        public Vector3[] PosicoesFendas;
        public Vector3[] PosicoesSlimes;
        public Vector3[] PosicoesArbustos;
        public bool TemChefeVulcanico;
        public Vector3 PosicaoChefe;
    }

    [MenuItem("Alquimista/Construir Ilhas 2 a 5")]
    public static void ConstruirTodas()
    {
        // Salva cena atual antes de clonar
        Scene cenaAtiva = SceneManager.GetActiveScene();
        if (cenaAtiva.IsValid() && cenaAtiva.isDirty)
        {
            EditorSceneManager.SaveScene(cenaAtiva);
        }

        GeradorSpritesPixelArt.GerarTodos(true);
        GerarTodosTileAssets();
        AtualizarPrefabIngredienteRaiz();
        GameObject prefabRecursoRaiz = GarantirPrefabRecursoRaiz();
        AtualizarPrefabCanvasGameplay();

        // Garante Ilha 1 sincronizada com Canvas de 6 recursos e transição para Ilha 2
        AtualizarIlha1(prefabRecursoRaiz);

        ConfigIlha[] configs = CriarConfiguracoesIlhas();
        foreach (ConfigIlha cfg in configs)
        {
            ConstruirCenaIlha(cfg, prefabRecursoRaiz);
        }

        ConfigurarBuildSettings();

        // Reabre Ilha 1 limpa ao final se desejar ou mantém pronta
        EditorSceneManager.OpenScene(CenaIlha1, OpenSceneMode.Single);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[ConstrutorIlhas] Ilhas 2 a 5, Recurso_Raiz, HUD 6 recursos e Build Settings construídos com sucesso!");
    }

    private static void GerarTodosTileAssets()
    {
        if (!AssetDatabase.IsValidFolder(PastaTiles))
        {
            AssetDatabase.CreateFolder(PastaPixelArt, "Tiles");
        }

        string[] sprites =
        {
            "Tile_PontePedra",
            "Tile_Grama_Verao", "Tile_Areia_Verao", "Tile_Caminho_Verao", "Tile_Borda_Verao", "Tile_Agua_Verao",
            "Tile_Grama_Outono", "Tile_Folhas_Outono", "Tile_Caminho_Outono", "Tile_Borda_Outono", "Tile_Agua_Outono",
            "Tile_Neve_Inverno", "Tile_Gelo_Inverno", "Tile_Caminho_Inverno", "Tile_Borda_Inverno", "Tile_Agua_Inverno",
            "Tile_Basalto_Vulcanica", "Tile_Cinza_Vulcanica", "Tile_Caminho_Vulcanica", "Tile_Borda_Vulcanica", "Tile_Lava_Vulcanica"
        };

        foreach (string nome in sprites)
        {
            GarantirTileAsset(nome, Tile.ColliderType.None);
        }
        AssetDatabase.SaveAssets();
    }

    private static Tile GarantirTileAsset(string nomeSprite, Tile.ColliderType colliderType)
    {
        string caminhoTile = $"{PastaTiles}/{nomeSprite}.asset";
        Tile tile = AssetDatabase.LoadAssetAtPath<Tile>(caminhoTile);
        Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>($"{PastaPixelArt}/{nomeSprite}.png");

        if (tile == null)
        {
            tile = ScriptableObject.CreateInstance<Tile>();
            tile.sprite = sprite;
            tile.color = Color.white;
            tile.colliderType = colliderType;
            AssetDatabase.CreateAsset(tile, caminhoTile);
        }
        else
        {
            tile.sprite = sprite;
            tile.color = Color.white;
            tile.colliderType = colliderType;
            EditorUtility.SetDirty(tile);
        }
        return tile;
    }

    private static void AtualizarPrefabIngredienteRaiz()
    {
        const string path = "Assets/Prefabs/Ingrediente_Raiz.prefab";
        Sprite dropRaiz = AssetDatabase.LoadAssetAtPath<Sprite>($"{PastaPixelArt}/Drop_Raiz.png");
        GameObject root = PrefabUtility.LoadPrefabContents(path);

        SpriteRenderer sr = root.GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            sr.sprite = dropRaiz;
            sr.color = Color.white;
            sr.sortingLayerName = "Default";
        }
        root.transform.localScale = new Vector3(0.75f, 0.75f, 1f);

        BoxCollider2D box = root.GetComponent<BoxCollider2D>();
        if (box != null) UnityEngine.Object.DestroyImmediate(box);

        CircleCollider2D col = root.GetComponent<CircleCollider2D>();
        if (col == null) col = root.AddComponent<CircleCollider2D>();
        col.isTrigger = true;
        col.radius = 0.45f;

        IngredienteColetavel ic = root.GetComponent<IngredienteColetavel>();
        if (ic != null)
        {
            SerializedObject so = new SerializedObject(ic);
            so.FindProperty("_tipo").enumValueIndex = (int)TipoIngrediente.Raiz;
            so.FindProperty("_valor").intValue = 1;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        PrefabUtility.SaveAsPrefabAsset(root, path);
        PrefabUtility.UnloadPrefabContents(root);
    }

    private static GameObject GarantirPrefabRecursoRaiz()
    {
        const string path = "Assets/Prefabs/Recurso_Raiz.prefab";
        const string basePath = "Assets/Prefabs/Recurso_Rocha.prefab";

        if (AssetDatabase.LoadAssetAtPath<GameObject>(path) == null)
        {
            AssetDatabase.CopyAsset(basePath, path);
            AssetDatabase.Refresh();
        }

        Sprite noRaiz = AssetDatabase.LoadAssetAtPath<Sprite>($"{PastaPixelArt}/No_Raiz.png");
        Sprite sombraOval = AssetDatabase.LoadAssetAtPath<Sprite>($"{PastaPixelArt}/Sombra_Oval.png");
        GameObject dropRaiz = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Ingrediente_Raiz.prefab");

        GameObject root = PrefabUtility.LoadPrefabContents(path);
        root.name = "Recurso_Raiz";
        root.transform.localScale = new Vector3(1.12f, 1.12f, 1f);

        SpriteRenderer sr = root.GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            sr.sprite = noRaiz;
            sr.color = Color.white;
            sr.sortingLayerName = "Default";
        }

        CircleCollider2D col = root.GetComponent<CircleCollider2D>();
        if (col != null)
        {
            col.isTrigger = false;
            col.radius = 0.42f;
        }

        RecursoMineravel rm = root.GetComponent<RecursoMineravel>();
        if (rm != null)
        {
            SerializedObject so = new SerializedObject(rm);
            so.FindProperty("_vidaMaxima").intValue = 3;
            so.FindProperty("_precisaPicareta").boolValue = false;
            so.FindProperty("_prefabDrop").objectReferenceValue = dropRaiz;
            so.FindProperty("_quantidadeDrop").intValue = 1;
            so.FindProperty("_nomeRecurso").stringValue = "Raiz";
            so.FindProperty("_corParticula").colorValue = new Color(0.95f, 0.78f, 0.25f, 1f);
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        OrdenacaoProfundidade op = root.GetComponent<OrdenacaoProfundidade>();
        if (op != null)
        {
            SerializedObject soOp = new SerializedObject(op);
            soOp.FindProperty("_objetoEstatico").boolValue = true;
            soOp.FindProperty("_offsetY").floatValue = -0.35f;
            soOp.ApplyModifiedPropertiesWithoutUndo();
        }

        AnimacaoProcedural2D anim = root.GetComponent<AnimacaoProcedural2D>();
        if (anim == null) anim = root.AddComponent<AnimacaoProcedural2D>();
        SerializedObject soAnim = new SerializedObject(anim);
        soAnim.FindProperty("_modo").enumValueIndex = (int)ModoAnimacaoProcedural.Vegetacao;
        soAnim.FindProperty("_intensidade").floatValue = 0.04f;
        soAnim.FindProperty("_velocidadeAnimacao").floatValue = 2.0f;
        soAnim.ApplyModifiedPropertiesWithoutUndo();

        Transform sombra = root.transform.Find("Sombra");
        if (sombra != null)
        {
            sombra.localPosition = new Vector3(0f, -0.40f, 0f);
            sombra.localScale = new Vector3(1.05f, 0.75f, 1f);
            SpriteRenderer ssr = sombra.GetComponent<SpriteRenderer>();
            if (ssr != null && sombraOval != null)
            {
                ssr.sprite = sombraOval;
                ssr.sortingOrder = -5;
            }
        }

        PrefabUtility.SaveAsPrefabAsset(root, path);
        PrefabUtility.UnloadPrefabContents(root);
        return AssetDatabase.LoadAssetAtPath<GameObject>(path);
    }

    private static void AtualizarPrefabCanvasGameplay()
    {
        const string path = "Assets/Prefabs/Canvas_Gameplay.prefab";
        GameObject root = PrefabUtility.LoadPrefabContents(path);
        ConfigurarHUD6Recursos(root);
        PrefabUtility.SaveAsPrefabAsset(root, path);
        PrefabUtility.UnloadPrefabContents(root);
    }

    private static void ConfigurarHUD6Recursos(GameObject canvasRoot)
    {
        if (canvasRoot == null) return;
        Transform painel = canvasRoot.transform.Find("PainelRecursos");
        if (painel == null) return;

        RectTransform rtPainel = painel.GetComponent<RectTransform>();
        if (rtPainel != null)
        {
            rtPainel.sizeDelta = new Vector2(474f, 48f);
        }

        string[] chaves = { "Madeira", "Pedra", "Cristal", "Essencia", "Fruta" };
        for (int i = 0; i < chaves.Length; i++)
        {
            Transform icone = painel.Find($"Icone_{chaves[i]}");
            Transform qtd = painel.Find($"Qtd_{chaves[i]}");
            float xBase = 22f + (i * 73f);
            if (icone != null)
            {
                RectTransform rt = icone.GetComponent<RectTransform>();
                rt.anchoredPosition = new Vector2(xBase, 0f);
            }
            if (qtd != null)
            {
                RectTransform rt = qtd.GetComponent<RectTransform>();
                rt.anchoredPosition = new Vector2(xBase + 28f, 0f);
                rt.sizeDelta = new Vector2(38f, 28f);
            }
        }

        Transform iconeRaiz = painel.Find("Icone_Raiz");
        Transform qtdRaiz = painel.Find("Qtd_Raiz");
        Transform modeloIcone = painel.Find("Icone_Fruta");
        Transform modeloQtd = painel.Find("Qtd_Fruta");

        if (iconeRaiz == null && modeloIcone != null)
        {
            GameObject goIc = UnityEngine.Object.Instantiate(modeloIcone.gameObject, painel);
            goIc.name = "Icone_Raiz";
            iconeRaiz = goIc.transform;
        }
        if (qtdRaiz == null && modeloQtd != null)
        {
            GameObject goQtd = UnityEngine.Object.Instantiate(modeloQtd.gameObject, painel);
            goQtd.name = "Qtd_Raiz";
            qtdRaiz = goQtd.transform;
        }

        Sprite spDropRaiz = AssetDatabase.LoadAssetAtPath<Sprite>($"{PastaPixelArt}/Drop_Raiz.png");
        if (iconeRaiz != null)
        {
            RectTransform rt = iconeRaiz.GetComponent<RectTransform>();
            rt.anchoredPosition = new Vector2(22f + (5 * 73f), 0f);
            Image img = iconeRaiz.GetComponent<Image>();
            if (img != null && spDropRaiz != null)
            {
                img.sprite = spDropRaiz;
                img.color = Color.white;
                img.preserveAspect = true;
            }
        }

        Text txtRaizComp = null;
        if (qtdRaiz != null)
        {
            RectTransform rt = qtdRaiz.GetComponent<RectTransform>();
            rt.anchoredPosition = new Vector2(22f + (5 * 73f) + 28f, 0f);
            rt.sizeDelta = new Vector2(38f, 28f);
            txtRaizComp = qtdRaiz.GetComponent<Text>();
            if (txtRaizComp != null) txtRaizComp.text = "0";
        }

        HUDReceita hud = canvasRoot.GetComponent<HUDReceita>();
        if (hud != null)
        {
            SerializedObject soHud = new SerializedObject(hud);
            if (txtRaizComp != null) soHud.FindProperty("_txtQtdRaiz").objectReferenceValue = txtRaizComp;
            if (spDropRaiz != null) soHud.FindProperty("_iconeRaiz").objectReferenceValue = spDropRaiz;
            soHud.ApplyModifiedPropertiesWithoutUndo();
        }
    }

    private static void AtualizarIlha1(GameObject prefabRecursoRaiz)
    {
        Scene s = EditorSceneManager.OpenScene(CenaIlha1, OpenSceneMode.Single);

        GameObject canvas = GameObject.Find("Canvas");
        if (canvas != null)
        {
            ConfigurarHUD6Recursos(canvas);
        }

        GameObject lightGo = GameObject.Find("Global Light 2D");
        if (lightGo != null)
        {
            Light2D light2D = lightGo.GetComponent<Light2D>();
            if (light2D != null)
            {
                light2D.color = Color.white;
                light2D.intensity = 1f;
            }
        }

        GameManager gm = UnityEngine.Object.FindAnyObjectByType<GameManager>();
        if (gm != null)
        {
            SerializedObject soGm = new SerializedObject(gm);
            soGm.FindProperty("_nomeProximaCena").stringValue = "Ilha_02_Verao";
            soGm.FindProperty("_iniciarComPicareta").boolValue = false;
            soGm.FindProperty("_iniciarComEspada").boolValue = false;
            soGm.ApplyModifiedPropertiesWithoutUndo();
        }

        SpawnerIngredientes spawner = UnityEngine.Object.FindAnyObjectByType<SpawnerIngredientes>();
        if (spawner != null && prefabRecursoRaiz != null)
        {
            SerializedObject soSp = new SerializedObject(spawner);
            soSp.FindProperty("_prefabRaiz").objectReferenceValue = prefabRecursoRaiz;
            soSp.FindProperty("_maxRaizes").intValue = 0;
            soSp.ApplyModifiedPropertiesWithoutUndo();
        }

        CorrigirColisaoAguaCenaAtual();

        EditorSceneManager.MarkSceneDirty(s);
        EditorSceneManager.SaveScene(s);
    }

    private static ConfigIlha[] CriarConfiguracoesIlhas()
    {
        return new[]
        {
            new ConfigIlha
            {
                Estacao = EstacaoIlha.Verao,
                CaminhoCena = "Assets/Scenes/Ilha_02_Verao.unity",
                NomeProximaCena = "Ilha_03_Outono",
                IniciarComPicareta = true,
                IniciarComEspada = false,

                TileAgua = "Tile_Agua_Verao",
                TileBorda = "Tile_Borda_Verao",
                TileSoloPrincipal = "Tile_Grama_Verao",
                TileSoloSecundario = "Tile_Areia_Verao",
                TileCaminho = "Tile_Caminho_Verao",
                TilePonte = "Tile_PonteMadeira",
                CorFundoCamera = new Color(0.165f, 0.702f, 0.839f, 1f),

                TintArvore = Color.white,
                TintRocha = new Color(1f, 0.96f, 0.88f, 1f),
                TintCristal = Color.white,
                TintSlime = new Color(1f, 0.88f, 0.45f, 1f),
                VelocidadeSlime = 2.25f,
                VidaSlime = 3,
                VidaFenda = 9,
                QtdSlimesIniciais = 3,

                NomeEstacaoHUD = "Ilha 2/5 • Verão",
                TituloE1 = "Etapa 1/3 — Néctar Solar",
                E1TipoA = TipoIngrediente.Fruta, E1MetaA = 5,
                E1TemB = true, E1TipoB = TipoIngrediente.Raiz, E1MetaB = 3,
                TituloE2 = "Etapa 2/3 — Núcleo Brilhante",
                E2TipoA = TipoIngrediente.Cristal, E2MetaA = 5,
                E2TemB = true, E2TipoB = TipoIngrediente.Pedra, E2MetaB = 4,
                TituloE3 = "Etapa 3/3 — Essência de Verão",
                E3TipoA = TipoIngrediente.Essencia, E3MetaA = 5,
                DuracaoFervura = 18f,

                QtdArvores = 6,
                QtdRochas = 6,
                QtdCristais = 6,
                QtdRaizes = 6,

                PosicoesFendas = new[]
                {
                    new Vector3(16.0f, 1.0f, 0f),
                    new Vector3(-7.5f, -5.0f, 0f)
                },
                PosicoesSlimes = new[]
                {
                    new Vector3(14.5f, -2.5f, 0f),
                    new Vector3(-7.8f, -5.2f, 0f),
                    new Vector3(14.5f, 3.8f, 0f)
                },
                PosicoesArbustos = new[]
                {
                    new Vector3(-5.5f, 3.8f, 0f),
                    new Vector3(3.8f, 4.6f, 0f),
                    new Vector3(-6.2f, -1.2f, 0f),
                    new Vector3(4.2f, -3.6f, 0f),
                    new Vector3(13.8f, 3.8f, 0f),
                    new Vector3(15.2f, -3.5f, 0f)
                },
                TemChefeVulcanico = false
            },

            new ConfigIlha
            {
                Estacao = EstacaoIlha.Outono,
                CaminhoCena = "Assets/Scenes/Ilha_03_Outono.unity",
                NomeProximaCena = "Ilha_04_Inverno",
                IniciarComPicareta = true,
                IniciarComEspada = false,

                TileAgua = "Tile_Agua_Outono",
                TileBorda = "Tile_Borda_Outono",
                TileSoloPrincipal = "Tile_Grama_Outono",
                TileSoloSecundario = "Tile_Folhas_Outono",
                TileCaminho = "Tile_Caminho_Outono",
                TilePonte = "Tile_PonteMadeira",
                CorFundoCamera = new Color(0.216f, 0.549f, 0.639f, 1f),

                TintArvore = new Color(1f, 0.80f, 0.48f, 1f),
                TintRocha = new Color(1f, 0.94f, 0.86f, 1f),
                TintCristal = new Color(1f, 0.90f, 0.72f, 1f),
                TintSlime = new Color(1f, 0.65f, 0.35f, 1f),
                VelocidadeSlime = 2.35f,
                VidaSlime = 4,
                VidaFenda = 10,
                QtdSlimesIniciais = 4,

                NomeEstacaoHUD = "Ilha 3/5 • Outono",
                TituloE1 = "Etapa 1/3 — Infusão de Âmbar",
                E1TipoA = TipoIngrediente.Raiz, E1MetaA = 5,
                E1TemB = true, E1TipoB = TipoIngrediente.Madeira, E1MetaB = 5,
                TituloE2 = "Etapa 2/3 — Filtro Mineral",
                E2TipoA = TipoIngrediente.Cristal, E2MetaA = 5,
                E2TemB = true, E2TipoB = TipoIngrediente.Fruta, E2MetaB = 5,
                TituloE3 = "Etapa 3/3 — Essência de Outono",
                E3TipoA = TipoIngrediente.Essencia, E3MetaA = 6,
                DuracaoFervura = 20f,

                QtdArvores = 7,
                QtdRochas = 6,
                QtdCristais = 6,
                QtdRaizes = 7,

                PosicoesFendas = new[]
                {
                    new Vector3(0.0f, -10.5f, 0f),
                    new Vector3(13.2f, 2.5f, 0f)
                },
                PosicoesSlimes = new[]
                {
                    new Vector3(-2.5f, -9.5f, 0f),
                    new Vector3(11.5f, 0.8f, 0f),
                    new Vector3(-9.5f, 3.8f, 0f),
                    new Vector3(-8.5f, -3.5f, 0f)
                },
                PosicoesArbustos = new[]
                {
                    new Vector3(-6.2f, 4.2f, 0f),
                    new Vector3(-10.5f, -0.5f, 0f),
                    new Vector3(4.5f, 5.2f, 0f),
                    new Vector3(10.5f, 4.2f, 0f),
                    new Vector3(4.2f, -3.4f, 0f),
                    new Vector3(2.8f, -10.0f, 0f)
                },
                TemChefeVulcanico = false
            },

            new ConfigIlha
            {
                Estacao = EstacaoIlha.Inverno,
                CaminhoCena = "Assets/Scenes/Ilha_04_Inverno.unity",
                NomeProximaCena = "Ilha_05_Vulcanica",
                IniciarComPicareta = true,
                IniciarComEspada = true,

                TileAgua = "Tile_Agua_Inverno",
                TileBorda = "Tile_Borda_Inverno",
                TileSoloPrincipal = "Tile_Neve_Inverno",
                TileSoloSecundario = "Tile_Gelo_Inverno",
                TileCaminho = "Tile_Caminho_Inverno",
                TilePonte = "Tile_PonteMadeira",
                CorFundoCamera = new Color(0.180f, 0.435f, 0.639f, 1f),

                TintArvore = new Color(0.84f, 0.96f, 1f, 1f),
                TintRocha = new Color(0.90f, 0.95f, 1f, 1f),
                TintCristal = new Color(0.85f, 0.98f, 1f, 1f),
                TintSlime = new Color(1f, 0.85f, 1f, 1f),
                VelocidadeSlime = 2.50f,
                VidaSlime = 4,
                VidaFenda = 11,
                QtdSlimesIniciais = 4,

                NomeEstacaoHUD = "Ilha 4/5 • Inverno",
                TituloE1 = "Etapa 1/3 — Tônico Glacial",
                E1TipoA = TipoIngrediente.Fruta, E1MetaA = 6,
                E1TemB = true, E1TipoB = TipoIngrediente.Raiz, E1MetaB = 5,
                TituloE2 = "Etapa 2/3 — Lente de Gelo",
                E2TipoA = TipoIngrediente.Cristal, E2MetaA = 7,
                E2TemB = true, E2TipoB = TipoIngrediente.Pedra, E2MetaB = 5,
                TituloE3 = "Etapa 3/3 — Essência Invernal",
                E3TipoA = TipoIngrediente.Essencia, E3MetaA = 7,
                DuracaoFervura = 22f,

                QtdArvores = 7,
                QtdRochas = 7,
                QtdCristais = 7,
                QtdRaizes = 6,

                PosicoesFendas = new[]
                {
                    new Vector3(14.5f, 2.0f, 0f),
                    new Vector3(-1.0f, -11.5f, 0f),
                    new Vector3(-9.5f, 4.5f, 0f)
                },
                PosicoesSlimes = new[]
                {
                    new Vector3(12.5f, -1.5f, 0f),
                    new Vector3(1.8f, -11.0f, 0f),
                    new Vector3(-7.5f, 3.0f, 0f),
                    new Vector3(-8.5f, -3.2f, 0f)
                },
                PosicoesArbustos = new[]
                {
                    new Vector3(-5.8f, 4.0f, 0f),
                    new Vector3(3.2f, 4.8f, 0f),
                    new Vector3(-6.2f, -2.5f, 0f),
                    new Vector3(3.5f, -3.5f, 0f),
                    new Vector3(12.2f, 4.2f, 0f),
                    new Vector3(-3.2f, -11.2f, 0f)
                },
                TemChefeVulcanico = false
            },

            new ConfigIlha
            {
                Estacao = EstacaoIlha.Vulcanica,
                CaminhoCena = "Assets/Scenes/Ilha_05_Vulcanica.unity",
                NomeProximaCena = "VitoriaFinal",
                IniciarComPicareta = true,
                IniciarComEspada = true,

                TileAgua = "Tile_Lava_Vulcanica",
                TileBorda = "Tile_Borda_Vulcanica",
                TileSoloPrincipal = "Tile_Basalto_Vulcanica",
                TileSoloSecundario = "Tile_Cinza_Vulcanica",
                TileCaminho = "Tile_Caminho_Vulcanica",
                TilePonte = "Tile_PontePedra",
                CorFundoCamera = new Color(1.0f, 0.420f, 0.102f, 1f),

                TintArvore = new Color(0.92f, 0.84f, 0.78f, 1f),
                TintRocha = new Color(0.92f, 0.88f, 0.96f, 1f),
                TintCristal = new Color(1f, 0.82f, 0.58f, 1f),
                TintSlime = new Color(1f, 0.48f, 0.32f, 1f),
                VelocidadeSlime = 2.65f,
                VidaSlime = 4,
                VidaFenda = 12,
                QtdSlimesIniciais = 4,

                NomeEstacaoHUD = "Ilha 5/5 • Ilha Vulcânica",
                TituloE1 = "Etapa 1/3 — Elixir Ignis",
                E1TipoA = TipoIngrediente.Raiz, E1MetaA = 6,
                E1TemB = true, E1TipoB = TipoIngrediente.Madeira, E1MetaB = 6,
                TituloE2 = "Etapa 2/3 — Forja do Núcleo",
                E2TipoA = TipoIngrediente.Cristal, E2MetaA = 8,
                E2TemB = true, E2TipoB = TipoIngrediente.Pedra, E2MetaB = 6,
                TituloE3 = "Etapa 3/3 — Essência Primordial",
                E3TipoA = TipoIngrediente.Essencia, E3MetaA = 9,
                DuracaoFervura = 25f,

                QtdArvores = 6,
                QtdRochas = 7,
                QtdCristais = 7,
                QtdRaizes = 6,

                PosicoesFendas = new[]
                {
                    new Vector3(-6.8f, 4.0f, 0f),
                    new Vector3(-0.5f, -12.0f, 0f),
                    new Vector3(17.5f, 3.5f, 0f)
                },
                PosicoesSlimes = new[]
                {
                    new Vector3(-7.5f, -4.5f, 0f),
                    new Vector3(14.5f, -3.5f, 0f),
                    new Vector3(-2.8f, -11.5f, 0f),
                    new Vector3(14.5f, 2.2f, 0f)
                },
                PosicoesArbustos = new[]
                {
                    new Vector3(-5.8f, 0.5f, 0f),
                    new Vector3(4.0f, 4.2f, 0f),
                    new Vector3(-5.8f, -3.2f, 0f),
                    new Vector3(4.5f, -4.0f, 0f),
                    new Vector3(14.0f, -3.2f, 0f),
                    new Vector3(2.0f, -11.5f, 0f)
                },
                TemChefeVulcanico = true,
                PosicaoChefe = new Vector3(16.5f, -1.2f, 0f)
            }
        };
    }

    private static void ConstruirCenaIlha(ConfigIlha cfg, GameObject prefabRecursoRaiz)
    {
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(cfg.CaminhoCena) != null)
        {
            AssetDatabase.DeleteAsset(cfg.CaminhoCena);
        }
        AssetDatabase.CopyAsset(CenaIlha1, cfg.CaminhoCena);
        AssetDatabase.Refresh();

        Scene cena = EditorSceneManager.OpenScene(cfg.CaminhoCena, OpenSceneMode.Single);

        // 1. Iluminação 2D pura (#FFFFFF, 1.0) e fundo de câmera coerente
        GameObject lightGo = GameObject.Find("Global Light 2D");
        if (lightGo != null)
        {
            Light2D light2D = lightGo.GetComponent<Light2D>();
            if (light2D != null)
            {
                light2D.color = Color.white;
                light2D.intensity = 1f;
            }
        }
        Camera cam = Camera.main;
        if (cam != null)
        {
            cam.backgroundColor = cfg.CorFundoCamera;
        }

        // 2. Tilemaps sazonais com pontes caminháveis
        ConstruirTilemapsIlha(cfg);

        // 3. Limpar e repovoar Recursos, Arbustos, Decorações e Inimigos/Fendas
        LimparFilhos("RecursosIlha");
        LimparFilhos("DecoracoesIlha");
        LimparFilhos("InimigosIlha");

        Transform containerRecursos = GameObject.Find("RecursosIlha")?.transform;
        Transform containerDecor = GameObject.Find("DecoracoesIlha")?.transform;
        Transform containerInimigos = GameObject.Find("InimigosIlha")?.transform;

        PopularArbustosEDecoracoes(cfg, containerRecursos, containerDecor);
        PopularRecursosMineraveis(cfg, prefabRecursoRaiz, containerRecursos);
        PopularInimigosEFendas(cfg, containerInimigos);

        // 4. Configurar Caldeirão, Spawner e GameManager
        ConfigurarCaldeirao(cfg);
        ConfigurarSpawner(cfg, prefabRecursoRaiz, containerRecursos);
        ConfigurarGameManager(cfg);

        // 5. Garantir HUD 6 recursos sincronizada na cena e colisão água/lava reconstruída
        CorrigirColisaoAguaCenaAtual();
        GameObject canvas = GameObject.Find("Canvas");
        if (canvas != null)
        {
            ConfigurarHUD6Recursos(canvas);
        }

        EditorSceneManager.MarkSceneDirty(cena);
        EditorSceneManager.SaveScene(cena);
    }

    private static bool IsSolo(EstacaoIlha estacao, int x, int y)
    {
        switch (estacao)
        {
            case EstacaoIlha.Verao:
                bool mainV = x >= -10 && x <= 7 && y >= -7 && y <= 7;
                bool ilhaLesteV = x >= 12 && x <= 19 && y >= -6 && y <= 6;
                return mainV || ilhaLesteV;

            case EstacaoIlha.Outono:
                bool mainO = x >= -13 && x <= 7 && y >= -5 && y <= 7;
                bool bracoLesteO = x >= 8 && x <= 16 && y >= -2 && y <= 6;
                bool ilhaSulO = x >= -5 && x <= 5 && y >= -12 && y <= -8;
                return mainO || bracoLesteO || ilhaSulO;

            case EstacaoIlha.Inverno:
                bool mainI = x >= -12 && x <= 5 && y >= -6 && y <= 6;
                bool cidadelaI = x >= 10 && x <= 18 && y >= -5 && y <= 6;
                bool ilhaSulI = x >= -5 && x <= 4 && y >= -13 && y <= -9;
                return mainI || cidadelaI || ilhaSulI;

            case EstacaoIlha.Vulcanica:
            default:
                bool mainVu = x >= -9 && x <= 7 && y >= -6 && y <= 6;
                bool planaltoVu = x >= 12 && x <= 20 && y >= -5 && y <= 6;
                bool ilhaSulVu = x >= -5 && x <= 4 && y >= -14 && y <= -10;
                return mainVu || planaltoVu || ilhaSulVu;
        }
    }

    private static bool IsPonte(EstacaoIlha estacao, int x, int y)
    {
        switch (estacao)
        {
            case EstacaoIlha.Verao:
                return x >= 8 && x <= 11 && y >= 0 && y <= 1;

            case EstacaoIlha.Outono:
                return x >= -1 && x <= 1 && y >= -7 && y <= -6;

            case EstacaoIlha.Inverno:
                bool ponteLesteI = x >= 6 && x <= 9 && y >= 0 && y <= 1;
                bool ponteSulI = x >= -2 && x <= 0 && y >= -8 && y <= -7;
                return ponteLesteI || ponteSulI;

            case EstacaoIlha.Vulcanica:
            default:
                bool ponteLesteVu = x >= 8 && x <= 11 && y >= 0 && y <= 1;
                bool ponteSulVu = x >= -1 && x <= 0 && y >= -9 && y <= -7;
                return ponteLesteVu || ponteSulVu;
        }
    }

    private static bool IsCaminho(EstacaoIlha estacao, int x, int y)
    {
        bool corredorCentral = (y == 0 || y == 1) && x >= -4 && x <= 13;
        bool corredorCaldeirao = (x == -1 || x == 0) && y >= -11 && y <= 3;
        return (corredorCentral || corredorCaldeirao) && IsSolo(estacao, x, y);
    }

    private static void ConstruirTilemapsIlha(ConfigIlha cfg)
    {
        Tilemap tmAgua = GameObject.Find("Tilemap_Agua")?.GetComponent<Tilemap>();
        Tilemap tmBorda = GameObject.Find("Tilemap_Borda")?.GetComponent<Tilemap>();
        Tilemap tmChao = GameObject.Find("Tilemap_Chao")?.GetComponent<Tilemap>();
        Tilemap tmCol = GameObject.Find("Tilemap_ColisaoAgua")?.GetComponent<Tilemap>();

        if (tmAgua == null || tmBorda == null || tmChao == null || tmCol == null)
        {
            Debug.LogWarning("[ConstrutorIlhas] Um ou mais Tilemaps não encontrados na cena.");
            return;
        }

        tmAgua.ClearAllTiles();
        tmBorda.ClearAllTiles();
        tmChao.ClearAllTiles();
        tmCol.ClearAllTiles();

        Tile tAgua = AssetDatabase.LoadAssetAtPath<Tile>($"{PastaTiles}/{cfg.TileAgua}.asset");
        Tile tBorda = AssetDatabase.LoadAssetAtPath<Tile>($"{PastaTiles}/{cfg.TileBorda}.asset");
        Tile tSolo1 = AssetDatabase.LoadAssetAtPath<Tile>($"{PastaTiles}/{cfg.TileSoloPrincipal}.asset");
        Tile tSolo2 = AssetDatabase.LoadAssetAtPath<Tile>($"{PastaTiles}/{cfg.TileSoloSecundario}.asset");
        Tile tCam = AssetDatabase.LoadAssetAtPath<Tile>($"{PastaTiles}/{cfg.TileCaminho}.asset");
        Tile tPonte = AssetDatabase.LoadAssetAtPath<Tile>($"{PastaTiles}/{cfg.TilePonte}.asset");
        Tile tCol = AssetDatabase.LoadAssetAtPath<Tile>($"{PastaTiles}/Tile_ColisaoAgua.asset");

        for (int x = -34; x <= 36; x++)
        {
            for (int y = -26; y <= 24; y++)
            {
                tmAgua.SetTile(new Vector3Int(x, y, 0), tAgua);
            }
        }

        for (int x = -22; x <= 26; x++)
        {
            for (int y = -19; y <= 14; y++)
            {
                Vector3Int pos = new Vector3Int(x, y, 0);
                bool solo = IsSolo(cfg.Estacao, x, y);
                bool ponte = IsPonte(cfg.Estacao, x, y);

                if (ponte)
                {
                    tmChao.SetTile(pos, tPonte);
                }
                else if (solo)
                {
                    if (IsCaminho(cfg.Estacao, x, y))
                    {
                        tmChao.SetTile(pos, tCam);
                    }
                    else
                    {
                        bool bordaArea = !IsSolo(cfg.Estacao, x + 1, y) || !IsSolo(cfg.Estacao, x - 1, y) ||
                                         !IsSolo(cfg.Estacao, x, y + 1) || !IsSolo(cfg.Estacao, x, y - 1);
                        int hash = Mathf.Abs((x * 73856093) ^ (y * 19349663));
                        bool usarSecundario = bordaArea || (hash % 5 == 0);
                        tmChao.SetTile(pos, usarSecundario ? tSolo2 : tSolo1);
                    }

                    // Penhasco abaixo da borda sul quando não há solo nem ponte logo abaixo
                    if (!IsSolo(cfg.Estacao, x, y - 1) && !IsPonte(cfg.Estacao, x, y - 1))
                    {
                        tmBorda.SetTile(new Vector3Int(x, y - 1, 0), tBorda);
                    }
                }
                else
                {
                    tmCol.SetTile(pos, tCol);
                }
            }
        }
    }

    private static void LimparFilhos(string nomePai)
    {
        GameObject pai = GameObject.Find(nomePai);
        if (pai == null) return;
        for (int i = pai.transform.childCount - 1; i >= 0; i--)
        {
            UnityEngine.Object.DestroyImmediate(pai.transform.GetChild(i).gameObject);
        }
    }

    private static void PopularArbustosEDecoracoes(ConfigIlha cfg, Transform containerRecursos, Transform containerDecor)
    {
        GameObject prefabArbusto = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Arbusto_Frutas.prefab");
        if (prefabArbusto != null && cfg.PosicoesArbustos != null)
        {
            for (int i = 0; i < cfg.PosicoesArbustos.Length; i++)
            {
                GameObject arb = (GameObject)PrefabUtility.InstantiatePrefab(prefabArbusto, containerRecursos);
                arb.name = $"Arbusto_Frutas_{i + 1}";
                arb.transform.position = cfg.PosicoesArbustos[i];
                arb.GetComponent<OrdenacaoProfundidade>()?.AtualizarOrdem();
            }
        }

        string[] nomesDecor = cfg.Estacao switch
        {
            EstacaoIlha.Verao => new[] { "Decor_FlorAmarela", "Decor_FlorAzul", "Decor_Pedrinha" },
            EstacaoIlha.Outono => new[] { "Decor_Cogumelo", "Decor_Toco", "Decor_FlorAmarela" },
            EstacaoIlha.Inverno => new[] { "Decor_Pedrinha", "Decor_FlorAzul", "Decor_Toco" },
            _ => new[] { "Decor_Pedrinha", "Decor_Toco" }
        };

        var spritesDecor = new List<Sprite>();
        foreach (string nd in nomesDecor)
        {
            Sprite sp = AssetDatabase.LoadAssetAtPath<Sprite>($"{PastaPixelArt}/{nd}.png");
            if (sp != null) spritesDecor.Add(sp);
        }
        if (spritesDecor.Count == 0 || containerDecor == null) return;

        var rng = new System.Random(100 + (int)cfg.Estacao * 37);
        int criados = 0;
        for (int tentativa = 0; tentativa < 220 && criados < 24; tentativa++)
        {
            int cx = rng.Next(-13, 20);
            int cy = rng.Next(-13, 8);
            if (!IsSolo(cfg.Estacao, cx, cy) || IsCaminho(cfg.Estacao, cx, cy)) continue;
            if (!IsSolo(cfg.Estacao, cx + 1, cy) || !IsSolo(cfg.Estacao, cx - 1, cy) ||
                !IsSolo(cfg.Estacao, cx, cy + 1) || !IsSolo(cfg.Estacao, cx, cy - 1)) continue;

            Vector3 pos = new Vector3(cx + 0.5f, cy + 0.5f, 0f);
            if (Vector2.Distance(pos, new Vector2(-1f, 0.5f)) < 4.2f) continue;

            GameObject go = new GameObject($"Decor_{criados + 1}");
            go.transform.SetParent(containerDecor, false);
            go.transform.position = pos;
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = spritesDecor[rng.Next(spritesDecor.Count)];
            sr.color = Color.white;
            sr.sortingLayerName = "Default";
            sr.sortingOrder = -8;
            criados++;
        }
    }

    private static void PopularRecursosMineraveis(ConfigIlha cfg, GameObject prefabRaiz, Transform containerRecursos)
    {
        GameObject prefabArvore = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Recurso_Arvore.prefab");
        GameObject prefabRocha = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Recurso_Rocha.prefab");
        GameObject prefabCristal = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Recurso_VeioCristal.prefab");

        var candidatas = new List<Vector3>();
        for (int x = -13; x <= 20; x++)
        {
            for (int y = -13; y <= 7; y++)
            {
                if (!IsSolo(cfg.Estacao, x, y) || IsCaminho(cfg.Estacao, x, y)) continue;
                if (!IsSolo(cfg.Estacao, x + 1, y) || !IsSolo(cfg.Estacao, x - 1, y) ||
                    !IsSolo(cfg.Estacao, x, y + 1) || !IsSolo(cfg.Estacao, x, y - 1)) continue;

                Vector3 world = new Vector3(x + 0.5f, y + 0.5f, 0f);
                if (Vector2.Distance(world, new Vector2(-1f, 0.5f)) < 4.8f) continue;
                candidatas.Add(world);
            }
        }

        var ocupadas = new List<Vector3>();
        foreach (Vector3 arb in cfg.PosicoesArbustos) ocupadas.Add(arb);
        foreach (Vector3 fenda in cfg.PosicoesFendas) ocupadas.Add(fenda);
        if (cfg.TemChefeVulcanico) ocupadas.Add(cfg.PosicaoChefe);

        var rng = new System.Random(500 + (int)cfg.Estacao * 53);
        Embaralhar(candidatas, rng);

        SpawnarLoteRecurso(prefabRaiz, "Recurso_Raiz", cfg.QtdRaizes, Color.white, candidatas, ocupadas, containerRecursos);
        SpawnarLoteRecurso(prefabArvore, "Recurso_Arvore", cfg.QtdArvores, cfg.TintArvore, candidatas, ocupadas, containerRecursos);
        SpawnarLoteRecurso(prefabRocha, "Recurso_Rocha", cfg.QtdRochas, cfg.TintRocha, candidatas, ocupadas, containerRecursos);
        SpawnarLoteRecurso(prefabCristal, "Recurso_VeioCristal", cfg.QtdCristais, cfg.TintCristal, candidatas, ocupadas, containerRecursos);
    }

    private static void SpawnarLoteRecurso(
        GameObject prefab,
        string prefixoNome,
        int quantidade,
        Color tint,
        List<Vector3> candidatas,
        List<Vector3> ocupadas,
        Transform container)
    {
        if (prefab == null || quantidade <= 0) return;

        int criados = 0;
        foreach (Vector3 cand in candidatas)
        {
            if (criados >= quantidade) break;
            bool livre = true;
            foreach (Vector3 oc in ocupadas)
            {
                if (Vector2.Distance(cand, oc) < 1.85f)
                {
                    livre = false;
                    break;
                }
            }
            if (!livre) continue;

            GameObject go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, container);
            go.name = $"{prefixoNome}_{criados + 1}";
            go.transform.position = cand;
            SpriteRenderer sr = go.GetComponent<SpriteRenderer>();
            if (sr != null) sr.color = tint;
            go.GetComponent<OrdenacaoProfundidade>()?.AtualizarOrdem();
            ocupadas.Add(cand);
            criados++;
        }
    }

    private static void PopularInimigosEFendas(ConfigIlha cfg, Transform containerInimigos)
    {
        GameObject prefabFenda = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Fenda_Elemental.prefab");
        GameObject prefabSlime = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Inimigo_SlimeElemental.prefab");
        GameObject prefabEssencia = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Ingrediente_Essencia.prefab");

        if (prefabFenda != null && cfg.PosicoesFendas != null)
        {
            for (int i = 0; i < cfg.PosicoesFendas.Length; i++)
            {
                GameObject fenda = (GameObject)PrefabUtility.InstantiatePrefab(prefabFenda, containerInimigos);
                fenda.name = $"Fenda_Elemental_{i + 1}";
                fenda.transform.position = cfg.PosicoesFendas[i];

                FendaElemental fe = fenda.GetComponent<FendaElemental>();
                if (fe != null)
                {
                    SerializedObject so = new SerializedObject(fe);
                    so.FindProperty("_vidaMaxima").intValue = cfg.VidaFenda;
                    so.FindProperty("_tintSlimeInvocado").colorValue = cfg.TintSlime;
                    so.FindProperty("_velocidadeSlimeInvocado").floatValue = cfg.VelocidadeSlime;
                    so.ApplyModifiedPropertiesWithoutUndo();
                }
                fenda.GetComponent<OrdenacaoProfundidade>()?.AtualizarOrdem();
            }
        }

        if (prefabSlime != null && cfg.PosicoesSlimes != null)
        {
            for (int i = 0; i < Mathf.Min(cfg.QtdSlimesIniciais, cfg.PosicoesSlimes.Length); i++)
            {
                GameObject slime = (GameObject)PrefabUtility.InstantiatePrefab(prefabSlime, containerInimigos);
                slime.name = $"Inimigo_SlimeElemental_{i + 1}";
                slime.transform.position = cfg.PosicoesSlimes[i];

                SpriteRenderer sr = slime.GetComponent<SpriteRenderer>();
                if (sr != null) sr.color = cfg.TintSlime;

                InimigoElemental ie = slime.GetComponent<InimigoElemental>();
                if (ie != null)
                {
                    SerializedObject so = new SerializedObject(ie);
                    so.FindProperty("_vidaMaxima").intValue = cfg.VidaSlime;
                    so.FindProperty("_velocidade").floatValue = cfg.VelocidadeSlime;
                    so.ApplyModifiedPropertiesWithoutUndo();
                }
            }
        }

        if (cfg.TemChefeVulcanico && prefabSlime != null)
        {
            GameObject chefe = (GameObject)PrefabUtility.InstantiatePrefab(prefabSlime, containerInimigos);
            chefe.name = "Chefe_Vulcanico";
            chefe.transform.position = cfg.PosicaoChefe;
            chefe.transform.localScale = new Vector3(1.8f, 1.8f, 1f);

            SpriteRenderer sr = chefe.GetComponent<SpriteRenderer>();
            if (sr != null) sr.color = new Color(1f, 0.353f, 0.212f, 1f); // #FF5A36

            InimigoElemental ie = chefe.GetComponent<InimigoElemental>();
            if (ie != null)
            {
                SerializedObject so = new SerializedObject(ie);
                so.FindProperty("_vidaMaxima").intValue = 12;
                so.FindProperty("_dano").intValue = 2;
                so.FindProperty("_velocidade").floatValue = 2.55f;
                so.FindProperty("_raioDeteccao").floatValue = 8.5f;
                if (prefabEssencia != null) so.FindProperty("_prefabDrop").objectReferenceValue = prefabEssencia;
                so.FindProperty("_quantidadeDrop").intValue = 3;
                so.ApplyModifiedPropertiesWithoutUndo();
            }
        }
    }

    private static void ConfigurarCaldeirao(ConfigIlha cfg)
    {
        Caldeirao cald = UnityEngine.Object.FindAnyObjectByType<Caldeirao>();
        if (cald == null) return;

        SerializedObject so = new SerializedObject(cald);
        so.FindProperty("_nomeEstacao").stringValue = cfg.NomeEstacaoHUD;

        so.FindProperty("_tituloEtapa1").stringValue = cfg.TituloE1;
        so.FindProperty("_e1TipoA").enumValueIndex = (int)cfg.E1TipoA;
        so.FindProperty("_e1MetaA").intValue = cfg.E1MetaA;
        so.FindProperty("_e1TemB").boolValue = cfg.E1TemB;
        so.FindProperty("_e1TipoB").enumValueIndex = (int)cfg.E1TipoB;
        so.FindProperty("_e1MetaB").intValue = cfg.E1MetaB;

        so.FindProperty("_tituloEtapa2").stringValue = cfg.TituloE2;
        so.FindProperty("_e2TipoA").enumValueIndex = (int)cfg.E2TipoA;
        so.FindProperty("_e2MetaA").intValue = cfg.E2MetaA;
        so.FindProperty("_e2TemB").boolValue = cfg.E2TemB;
        so.FindProperty("_e2TipoB").enumValueIndex = (int)cfg.E2TipoB;
        so.FindProperty("_e2MetaB").intValue = cfg.E2MetaB;

        so.FindProperty("_tituloEtapa3").stringValue = cfg.TituloE3;
        so.FindProperty("_e3TipoA").enumValueIndex = (int)cfg.E3TipoA;
        so.FindProperty("_e3MetaA").intValue = cfg.E3MetaA;
        so.FindProperty("_e3TemB").boolValue = false;
        so.FindProperty("_e3MetaB").intValue = 0;

        so.FindProperty("_duracaoFervura").floatValue = cfg.DuracaoFervura;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void ConfigurarSpawner(ConfigIlha cfg, GameObject prefabRaiz, Transform containerRecursos)
    {
        SpawnerIngredientes sp = UnityEngine.Object.FindAnyObjectByType<SpawnerIngredientes>();
        if (sp == null) return;

        Tilemap tmChao = GameObject.Find("Tilemap_Chao")?.GetComponent<Tilemap>();
        SerializedObject so = new SerializedObject(sp);
        so.FindProperty("_prefabRaiz").objectReferenceValue = prefabRaiz;
        so.FindProperty("_maxArvores").intValue = cfg.QtdArvores;
        so.FindProperty("_maxRochas").intValue = cfg.QtdRochas;
        so.FindProperty("_maxCristais").intValue = cfg.QtdCristais;
        so.FindProperty("_maxRaizes").intValue = cfg.QtdRaizes;
        if (tmChao != null) so.FindProperty("_tilemapChao").objectReferenceValue = tmChao;
        if (containerRecursos != null) so.FindProperty("_containerRecursos").objectReferenceValue = containerRecursos;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void ConfigurarGameManager(ConfigIlha cfg)
    {
        GameManager gm = UnityEngine.Object.FindAnyObjectByType<GameManager>();
        if (gm == null) return;

        SerializedObject so = new SerializedObject(gm);
        so.FindProperty("_nomeProximaCena").stringValue = cfg.NomeProximaCena;
        so.FindProperty("_iniciarComPicareta").boolValue = cfg.IniciarComPicareta;
        so.FindProperty("_iniciarComEspada").boolValue = cfg.IniciarComEspada;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void ConfigurarBuildSettings()
    {
        string[] caminhos =
        {
            "Assets/Scenes/Menu.unity",
            "Assets/Scenes/Ilha_01_Primavera.unity",
            "Assets/Scenes/Ilha_02_Verao.unity",
            "Assets/Scenes/Ilha_03_Outono.unity",
            "Assets/Scenes/Ilha_04_Inverno.unity",
            "Assets/Scenes/Ilha_05_Vulcanica.unity",
            "Assets/Scenes/VitoriaFinal.unity"
        };

        var lista = new List<EditorBuildSettingsScene>();
        foreach (string c in caminhos)
        {
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(c) != null)
            {
                lista.Add(new EditorBuildSettingsScene(c, true));
            }
            else
            {
                Debug.LogWarning($"[ConstrutorIlhas] Cena ausente para Build Settings: {c}");
            }
        }
        EditorBuildSettings.scenes = lista.ToArray();
    }

    private static void Embaralhar<T>(List<T> lista, System.Random rng)
    {
        for (int i = lista.Count - 1; i > 0; i--)
        {
            int j = rng.Next(i + 1);
            (lista[i], lista[j]) = (lista[j], lista[i]);
        }
    }
}
