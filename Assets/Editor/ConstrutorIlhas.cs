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
/// Construtor automatizado das Ilhas 2 a 5 orgânicas, tiles e sprites sazonais,
/// mecânicas exclusivas (PonteQuebrada, ZonaGelo, GeiserLava), inimigos sazonais e Build Settings.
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

    private sealed class ConfigPonteQuebrada
    {
        public OrientacaoPonte Orientacao;
        public bool UsarPedra;
        public Vector3 PosicaoMundo;
        public int Colunas;
        public int Linhas;
        public int CustoMadeira;
        public int CustoPedra;
    }

    private sealed class ConfigZonaGelo
    {
        public string Nome;
        public Vector3 PosicaoMundo;
        public Vector2 TamanhoCollider;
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
        public string TilePonteH;
        public string TilePonteV;
        public Color CorFundoCamera;

        public string NomeIngredienteSazonal;
        public string NomeSpriteNoSazonal;
        public string NomeSpriteDropSazonal;
        public Color CorIngredienteSazonal;
        public float EscalaNoSazonal;

        public string NomeSpriteArvore;
        public float EscalaArvore;
        public string NomeSpriteArbustoCheio;
        public string NomeSpriteArbustoVazio;
        public string NomeSpriteRocha;
        public float EscalaRocha;
        public string NomeSpriteCristal;
        public float EscalaCristal;
        public string[] NomesDecoracao;

        public string CaminhoPrefabInimigo;
        public Color TintInimigo;
        public string CaminhoOverrideProjetilFenda;
        public int VidaFenda;
        public Vector3[] PosicoesFendas;
        public Vector3[] PosicoesInimigosIniciais;
        public bool TemChefeGolem;
        public Vector3 PosicaoChefe;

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

        public Vector3[] PosicoesArbustos;
        public ConfigPonteQuebrada[] PontesQuebradas;
        public ConfigZonaGelo[] ZonasGelo;
        public Vector3[] PosicoesGeiseres;
    }

    [MenuItem("Alquimista/Construir Ilhas 2 a 5")]
    public static void ConstruirTodas()
    {
        Scene cenaAtiva = SceneManager.GetActiveScene();
        if (cenaAtiva.IsValid() && cenaAtiva.isDirty)
        {
            EditorSceneManager.SaveScene(cenaAtiva);
        }

        GeradorSpritesPixelArt.GerarTodos(true);
        GerarTodosTileAssets();
        AtualizarTodosPrefabsESombras();

        GameObject prefabRecursoRaiz = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Recurso_Raiz.prefab");
        AtualizarIlha1(prefabRecursoRaiz);

        ConfigIlha[] configs = CriarConfiguracoesIlhas();
        foreach (ConfigIlha cfg in configs)
        {
            ConstruirCenaIlha(cfg, prefabRecursoRaiz);
        }

        ConfigurarBuildSettings();

        EditorSceneManager.OpenScene(CenaIlha1, OpenSceneMode.Single);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[ConstrutorIlhas] Todas as 5 ilhas, TemaEstacao, pontes H/V e sombras construídas com sucesso!");
    }

    private static void GerarTodosTileAssets()
    {
        if (!AssetDatabase.IsValidFolder(PastaTiles))
        {
            AssetDatabase.CreateFolder(PastaPixelArt, "Tiles");
        }

        string[] sprites =
        {
            "Tile_PonteMadeira_H", "Tile_PonteMadeira_V",
            "Tile_PontePedra_H", "Tile_PontePedra_V",
            "Tile_PontePedra", "Tile_PonteQuebrada", "Tile_GeloEscorregadio",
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

    private static void ConfigurarHUD6Recursos(GameObject canvasRoot, bool mostrarSazonal = true, string nomeDropSazonal = "Drop_Raiz")
    {
        if (canvasRoot == null) return;
        Transform painel = canvasRoot.transform.Find("PainelRecursos");
        if (painel == null) return;

        RectTransform rtPainel = painel.GetComponent<RectTransform>();
        if (rtPainel != null)
        {
            rtPainel.sizeDelta = new Vector2(mostrarSazonal ? 474f : 404f, 48f);
        }

        string[] chaves = { "Madeira", "Pedra", "Cristal", "Essencia", "Fruta" };
        for (int i = 0; i < chaves.Length; i++)
        {
            Transform icone = painel.Find($"Icone_{chaves[i]}");
            Transform qtd = painel.Find($"Qtd_{chaves[i]}");
            float xBase = 22f + (i * 73f);
            if (icone != null)
            {
                icone.GetComponent<RectTransform>().anchoredPosition = new Vector2(xBase, 0f);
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

        Sprite spDropRaiz = AssetDatabase.LoadAssetAtPath<Sprite>($"{PastaPixelArt}/{nomeDropSazonal}.png");
        if (spDropRaiz == null) spDropRaiz = AssetDatabase.LoadAssetAtPath<Sprite>($"{PastaPixelArt}/Drop_Raiz.png");
        if (iconeRaiz != null)
        {
            iconeRaiz.gameObject.SetActive(mostrarSazonal);
            iconeRaiz.GetComponent<RectTransform>().anchoredPosition = new Vector2(22f + (5 * 73f), 0f);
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
            qtdRaiz.gameObject.SetActive(mostrarSazonal);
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

        ConfigurarTemaEstacaoNaCena(
            "Ilha 1/5 • Primavera",
            false,
            "Raiz Ancestral",
            "Drop_Raiz",
            new Color(0.95f, 0.78f, 0.35f, 1f)
        );

        GameObject canvas = GameObject.Find("Canvas");
        if (canvas != null)
        {
            ConfigurarHUD6Recursos(canvas, false, "Drop_Raiz");
        }

        SpawnerIngredientes spawner = UnityEngine.Object.FindAnyObjectByType<SpawnerIngredientes>();
        if (spawner != null && prefabRecursoRaiz != null)
        {
            SerializedObject soSp = new SerializedObject(spawner);
            soSp.FindProperty("_prefabRaiz").objectReferenceValue = prefabRecursoRaiz;
            soSp.FindProperty("_maxRaizes").intValue = 0;
            soSp.FindProperty("_raioEspacoLivre").floatValue = 1.9f;
            soSp.ApplyModifiedPropertiesWithoutUndo();
        }

        GarantirAnimadoresIlha1();
        LimparDecoracoesSobrepostasIlha1();
        AlinharTodasSombrasCenaAtual();
        CorrigirColisaoAguaCenaAtual();

        EditorSceneManager.MarkSceneDirty(s);
        EditorSceneManager.SaveScene(s);
    }

    private static void ConfigurarTemaEstacaoNaCena(
        string nomeEstacao,
        bool usaSazonal,
        string nomeIngredienteSazonal,
        string nomeIconeDrop,
        Color corSazonal)
    {
        GameManager gm = UnityEngine.Object.FindAnyObjectByType<GameManager>();
        GameObject host = gm != null ? gm.gameObject : GameObject.Find("GameManager");
        if (host == null)
        {
            host = new GameObject("TemaEstacao");
        }

        TemaEstacao tema = host.GetComponent<TemaEstacao>();
        if (tema == null) tema = host.AddComponent<TemaEstacao>();

        Sprite spIcone = AssetDatabase.LoadAssetAtPath<Sprite>($"{PastaPixelArt}/{nomeIconeDrop}.png");
        SerializedObject so = new SerializedObject(tema);
        so.FindProperty("_nomeEstacao").stringValue = nomeEstacao;
        so.FindProperty("_usaIngredienteSazonal").boolValue = usaSazonal;
        so.FindProperty("_nomeIngredienteSazonal").stringValue = nomeIngredienteSazonal;
        so.FindProperty("_iconeIngredienteSazonal").objectReferenceValue = spIcone;
        so.FindProperty("_corIngredienteSazonal").colorValue = corSazonal;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    private static void GarantirAnimadoresIlha1()
    {
        var pm = UnityEngine.Object.FindAnyObjectByType<PlayerMovement>();
        if (pm != null)
        {
            var proc = pm.GetComponent<AnimacaoProcedural2D>();
            if (proc != null) UnityEngine.Object.DestroyImmediate(proc);
            if (pm.GetComponent<AnimadorSprite2D>() == null)
            {
                pm.gameObject.AddComponent<AnimadorSprite2D>();
            }
        }

        foreach (var ie in UnityEngine.Object.FindObjectsByType<InimigoElemental>())
        {
            if (ie == null) continue;
            var proc = ie.GetComponent<AnimacaoProcedural2D>();
            if (proc != null) UnityEngine.Object.DestroyImmediate(proc);
            if (ie.GetComponent<AnimadorSprite2D>() == null)
            {
                ie.gameObject.AddComponent<AnimadorSprite2D>();
            }
        }
    }

    private static void LimparDecoracoesSobrepostasIlha1()
    {
        GameObject decorPai = GameObject.Find("DecoracoesIlha");
        if (decorPai == null) return;

        Tilemap tmChao = GameObject.Find("Tilemap_Chao")?.GetComponent<Tilemap>();
        var solidos = new List<Vector3>();
        foreach (var rm in UnityEngine.Object.FindObjectsByType<RecursoMineravel>()) solidos.Add(rm.transform.position);
        foreach (var ab in UnityEngine.Object.FindObjectsByType<ArbustoFrutas>()) solidos.Add(ab.transform.position);
        foreach (var fe in UnityEngine.Object.FindObjectsByType<FendaElemental>()) solidos.Add(fe.transform.position);
        var cald = UnityEngine.Object.FindAnyObjectByType<Caldeirao>();
        if (cald != null) solidos.Add(cald.transform.position);
        var banc = UnityEngine.Object.FindAnyObjectByType<BancadaCraft>();
        if (banc != null) solidos.Add(banc.transform.position);
        var pm = UnityEngine.Object.FindAnyObjectByType<PlayerMovement>();
        if (pm != null) solidos.Add(pm.transform.position);

        var aceitas = new List<Vector3>();
        var remover = new List<GameObject>();

        for (int i = 0; i < decorPai.transform.childCount; i++)
        {
            GameObject child = decorPai.transform.GetChild(i).gameObject;
            Vector3 p = child.transform.position;
            p.z = 0f;

            bool valido = true;
            if (tmChao != null)
            {
                Vector3Int cel = tmChao.WorldToCell(p);
                if (!tmChao.HasTile(cel)) valido = false;
            }

            for (int s = 0; s < solidos.Count && valido; s++)
            {
                if (Vector2.Distance(p, solidos[s]) < 1.2f) valido = false;
            }

            for (int a = 0; a < aceitas.Count && valido; a++)
            {
                if (Vector2.Distance(p, aceitas[a]) < 1.3f) valido = false;
            }

            if (valido)
            {
                aceitas.Add(p);
                SpriteRenderer sr = child.GetComponent<SpriteRenderer>();
                if (sr != null) sr.sortingOrder = -8;
            }
            else
            {
                remover.Add(child);
            }
        }

        foreach (GameObject rm in remover)
        {
            UnityEngine.Object.DestroyImmediate(rm);
        }
    }

    private static void AlinharTodasSombrasCenaAtual()
    {
        foreach (var rm in UnityEngine.Object.FindObjectsByType<RecursoMineravel>()) AlinharSombraAoSprite(rm.gameObject);
        foreach (var ab in UnityEngine.Object.FindObjectsByType<ArbustoFrutas>()) AlinharSombraAoSprite(ab.gameObject);
        foreach (var ie in UnityEngine.Object.FindObjectsByType<InimigoElemental>()) AlinharSombraAoSprite(ie.gameObject);
        foreach (var fe in UnityEngine.Object.FindObjectsByType<FendaElemental>()) AlinharSombraAoSprite(fe.gameObject);
        var cald = UnityEngine.Object.FindAnyObjectByType<Caldeirao>();
        if (cald != null) AlinharSombraAoSprite(cald.gameObject);
        var banc = UnityEngine.Object.FindAnyObjectByType<BancadaCraft>();
        if (banc != null) AlinharSombraAoSprite(banc.gameObject);
        var pm = UnityEngine.Object.FindAnyObjectByType<PlayerMovement>();
        if (pm != null) AlinharSombraAoSprite(pm.gameObject);
    }

    private static ConfigIlha[] CriarConfiguracoesIlhas()
    {
        return new[]
        {
            // ILHA 2 — VERÃO ("Atol Solar")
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
                TilePonteH = "Tile_PonteMadeira_H",
                TilePonteV = "Tile_PonteMadeira_V",
                CorFundoCamera = new Color(0.165f, 0.702f, 0.839f, 1f),

                NomeIngredienteSazonal = "Flor Solar",
                NomeSpriteNoSazonal = "No_FlorSolar",
                NomeSpriteDropSazonal = "Drop_FlorSolar",
                CorIngredienteSazonal = new Color(1f, 0.84f, 0.25f, 1f),
                EscalaNoSazonal = 1.0f,

                NomeSpriteArvore = "Arvore_Verao",
                EscalaArvore = 1.55f,
                NomeSpriteArbustoCheio = "Arbusto_Verao_Cheio",
                NomeSpriteArbustoVazio = "Arbusto_Verao_Vazio",
                NomeSpriteRocha = "Rocha_Verao",
                EscalaRocha = 1.15f,
                NomeSpriteCristal = "Cristal_Verao",
                EscalaCristal = 1.15f,
                NomesDecoracao = new[] { "Decor_Concha", "Decor_FlorAmarela", "Decor_Pedrinha" },

                CaminhoPrefabInimigo = "Assets/Prefabs/Inimigo_EscorpiaoSolar.prefab",
                TintInimigo = Color.white,
                CaminhoOverrideProjetilFenda = null,
                VidaFenda = 9,
                PosicoesFendas = new[]
                {
                    new Vector3(1.2f, -6.4f, 0f),
                    new Vector3(16.0f, 2.8f, 0f)
                },
                PosicoesInimigosIniciais = new[]
                {
                    new Vector3(15.5f, -2.5f, 0f)
                },
                TemChefeGolem = false,

                NomeEstacaoHUD = "Ilha 2/5 • Atol Solar",
                TituloE1 = "Etapa 1/3 — Néctar Solar",
                E1TipoA = TipoIngrediente.Fruta, E1MetaA = 4,
                E1TemB = true, E1TipoB = TipoIngrediente.Raiz, E1MetaB = 4,
                TituloE2 = "Etapa 2/3 — Prisma Dourado",
                E2TipoA = TipoIngrediente.Cristal, E2MetaA = 4,
                E2TemB = true, E2TipoB = TipoIngrediente.Pedra, E2MetaB = 3,
                TituloE3 = "Etapa 3/3 — Essência do Verão",
                E3TipoA = TipoIngrediente.Essencia, E3MetaA = 5,
                DuracaoFervura = 15f,

                QtdArvores = 6,
                QtdRochas = 6,
                QtdCristais = 6,
                QtdRaizes = 6,

                PosicoesArbustos = new[]
                {
                    new Vector3(-7.2f, 3.4f, 0f),
                    new Vector3(1.5f, 6.2f, 0f),
                    new Vector3(-8.5f, -2.8f, 0f),
                    new Vector3(-1.2f, -5.8f, 0f),
                    new Vector3(13.8f, 3.8f, 0f),
                    new Vector3(17.2f, -1.8f, 0f)
                },
                PontesQuebradas = new[]
                {
                    new ConfigPonteQuebrada
                    {
                        Orientacao = OrientacaoPonte.Horizontal,
                        UsarPedra = false,
                        PosicaoMundo = new Vector3(9.0f, 1.0f, 0f),
                        Colunas = 4,
                        Linhas = 2,
                        CustoMadeira = 3,
                        CustoPedra = 2
                    }
                },
                ZonasGelo = null,
                PosicoesGeiseres = null
            },

            // ILHA 3 — OUTONO ("Ruínas do Crepúsculo")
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
                TilePonteH = "Tile_PonteMadeira_H",
                TilePonteV = "Tile_PonteMadeira_V",
                CorFundoCamera = new Color(0.216f, 0.549f, 0.639f, 1f),

                NomeIngredienteSazonal = "Raiz Ancestral",
                NomeSpriteNoSazonal = "No_Raiz",
                NomeSpriteDropSazonal = "Drop_Raiz",
                CorIngredienteSazonal = new Color(0.95f, 0.72f, 0.26f, 1f),
                EscalaNoSazonal = 1.0f,

                NomeSpriteArvore = "Arvore_Outono",
                EscalaArvore = 1.55f,
                NomeSpriteArbustoCheio = "Arbusto_Outono_Cheio",
                NomeSpriteArbustoVazio = "Arbusto_Outono_Vazio",
                NomeSpriteRocha = "Rocha_Outono",
                EscalaRocha = 1.15f,
                NomeSpriteCristal = "Cristal_Outono",
                EscalaCristal = 1.15f,
                NomesDecoracao = new[] { "Decor_Lapide", "Decor_Abobora", "Decor_Toco", "Decor_Cogumelo" },

                CaminhoPrefabInimigo = "Assets/Prefabs/Inimigo_EsqueletoArqueiro.prefab",
                TintInimigo = Color.white,
                CaminhoOverrideProjetilFenda = null,
                VidaFenda = 10,
                PosicoesFendas = new[]
                {
                    new Vector3(-10.5f, 4.0f, 0f),
                    new Vector3(15.0f, 5.2f, 0f),
                    new Vector3(3.2f, -11.4f, 0f)
                },
                PosicoesInimigosIniciais = new[]
                {
                    new Vector3(13.8f, 0.8f, 0f),
                    new Vector3(-3.5f, -11.5f, 0f)
                },
                TemChefeGolem = false,

                NomeEstacaoHUD = "Ilha 3/5 • Ruínas do Crepúsculo",
                TituloE1 = "Etapa 1/3 — Colheita Dourada",
                E1TipoA = TipoIngrediente.Fruta, E1MetaA = 4,
                E1TemB = true, E1TipoB = TipoIngrediente.Raiz, E1MetaB = 5,
                TituloE2 = "Etapa 2/3 — Núcleo de Âmbar",
                E2TipoA = TipoIngrediente.Cristal, E2MetaA = 5,
                E2TemB = true, E2TipoB = TipoIngrediente.Madeira, E2MetaB = 4,
                TituloE3 = "Etapa 3/3 — Essência do Outono",
                E3TipoA = TipoIngrediente.Essencia, E3MetaA = 6,
                DuracaoFervura = 18f,

                QtdArvores = 7,
                QtdRochas = 6,
                QtdCristais = 6,
                QtdRaizes = 7,

                PosicoesArbustos = new[]
                {
                    new Vector3(-7.5f, 2.2f, 0f),
                    new Vector3(-7.8f, -2.2f, 0f),
                    new Vector3(1.8f, 4.8f, 0f),
                    new Vector3(12.2f, 5.4f, 0f),
                    new Vector3(16.5f, 1.2f, 0f),
                    new Vector3(0.2f, -11.0f, 0f)
                },
                PontesQuebradas = null,
                ZonasGelo = null,
                PosicoesGeiseres = null
            },

            // ILHA 4 — INVERNO ("Arquipélago Glacial")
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
                TilePonteH = "Tile_PonteMadeira_H",
                TilePonteV = "Tile_PonteMadeira_V",
                CorFundoCamera = new Color(0.180f, 0.435f, 0.639f, 1f),

                NomeIngredienteSazonal = "Lótus Glacial",
                NomeSpriteNoSazonal = "No_LotusGlacial",
                NomeSpriteDropSazonal = "Drop_LotusGlacial",
                CorIngredienteSazonal = new Color(0.55f, 0.92f, 1f, 1f),
                EscalaNoSazonal = 1.0f,

                NomeSpriteArvore = "Arvore_Inverno",
                EscalaArvore = 1.55f,
                NomeSpriteArbustoCheio = "Arbusto_Inverno_Cheio",
                NomeSpriteArbustoVazio = "Arbusto_Inverno_Vazio",
                NomeSpriteRocha = "Rocha_Inverno",
                EscalaRocha = 1.15f,
                NomeSpriteCristal = "Cristal_Inverno",
                EscalaCristal = 1.15f,
                NomesDecoracao = new[] { "Decor_Estalagmite", "Decor_Pedrinha" },

                CaminhoPrefabInimigo = "Assets/Prefabs/Inimigo_EspectroGelo.prefab",
                TintInimigo = Color.white,
                CaminhoOverrideProjetilFenda = null,
                VidaFenda = 11,
                PosicoesFendas = new[]
                {
                    new Vector3(-5.2f, 11.4f, 0f),
                    new Vector3(15.8f, 2.2f, 0f),
                    new Vector3(3.8f, -12.8f, 0f)
                },
                PosicoesInimigosIniciais = new[]
                {
                    new Vector3(-3.2f, -12.2f, 0f)
                },
                TemChefeGolem = false,

                NomeEstacaoHUD = "Ilha 4/5 • Arquipélago Glacial",
                TituloE1 = "Etapa 1/3 — Infusão Gélida",
                E1TipoA = TipoIngrediente.Fruta, E1MetaA = 5,
                E1TemB = true, E1TipoB = TipoIngrediente.Raiz, E1MetaB = 5,
                TituloE2 = "Etapa 2/3 — Cristal Ártico",
                E2TipoA = TipoIngrediente.Cristal, E2MetaA = 6,
                E2TemB = true, E2TipoB = TipoIngrediente.Pedra, E2MetaB = 4,
                TituloE3 = "Etapa 3/3 — Essência do Inverno",
                E3TipoA = TipoIngrediente.Essencia, E3MetaA = 7,
                DuracaoFervura = 20f,

                QtdArvores = 7,
                QtdRochas = 6,
                QtdCristais = 7,
                QtdRaizes = 6,

                PosicoesArbustos = new[]
                {
                    new Vector3(-4.8f, -1.5f, 0f),
                    new Vector3(2.8f, -1.5f, 0f),
                    new Vector3(-2.5f, 12.0f, 0f),
                    new Vector3(2.8f, 11.8f, 0f),
                    new Vector3(13.2f, -2.2f, 0f),
                    new Vector3(-4.8f, -13.2f, 0f)
                },
                PontesQuebradas = new[]
                {
                    new ConfigPonteQuebrada
                    {
                        Orientacao = OrientacaoPonte.Vertical,
                        UsarPedra = false,
                        PosicaoMundo = new Vector3(0.0f, -6.0f, 0f),
                        Colunas = 2,
                        Linhas = 4,
                        CustoMadeira = 4,
                        CustoPedra = 3
                    }
                },
                ZonasGelo = new[]
                {
                    new ConfigZonaGelo { Nome = "ZonaGelo_Leste1", PosicaoMundo = new Vector3(12.5f, 0.5f, 0f), TamanhoCollider = new Vector2(3.0f, 3.0f) },
                    new ConfigZonaGelo { Nome = "ZonaGelo_Sul", PosicaoMundo = new Vector3(0.0f, -11.5f, 0f), TamanhoCollider = new Vector2(4.0f, 2.5f) }
                },
                PosicoesGeiseres = null
            },

            // ILHA 5 — VULCÂNICA ("Caldeira Primordial")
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
                TilePonteH = "Tile_PontePedra_H",
                TilePonteV = "Tile_PontePedra_V",
                CorFundoCamera = new Color(1.0f, 0.420f, 0.102f, 1f),

                NomeIngredienteSazonal = "Enxofre",
                NomeSpriteNoSazonal = "No_Enxofre",
                NomeSpriteDropSazonal = "Drop_Enxofre",
                CorIngredienteSazonal = new Color(0.98f, 0.90f, 0.24f, 1f),
                EscalaNoSazonal = 1.0f,

                NomeSpriteArvore = "Arvore_Vulcao",
                EscalaArvore = 1.55f,
                NomeSpriteArbustoCheio = "Arbusto_Vulcao_Cheio",
                NomeSpriteArbustoVazio = "Arbusto_Vulcao_Vazio",
                NomeSpriteRocha = "Rocha_Vulcao",
                EscalaRocha = 1.15f,
                NomeSpriteCristal = "Cristal_Vulcao",
                EscalaCristal = 1.15f,
                NomesDecoracao = new[] { "Decor_Cranio", "Decor_Pedrinha" },

                CaminhoPrefabInimigo = "Assets/Prefabs/Inimigo_EsqueletoFogo.prefab",
                TintInimigo = Color.white,
                CaminhoOverrideProjetilFenda = null,
                VidaFenda = 12,
                PosicoesFendas = new[]
                {
                    new Vector3(-17.8f, 2.4f, 0f),
                    new Vector3(16.8f, -1.8f, 0f),
                    new Vector3(-0.5f, -17.8f, 0f)
                },
                PosicoesInimigosIniciais = Array.Empty<Vector3>(),
                TemChefeGolem = true,
                PosicaoChefe = new Vector3(-0.5f, -13.5f, 0f),

                NomeEstacaoHUD = "Ilha 5/5 • Caldeira Primordial",
                TituloE1 = "Etapa 1/3 — Elixir de Cinzas",
                E1TipoA = TipoIngrediente.Fruta, E1MetaA = 5,
                E1TemB = true, E1TipoB = TipoIngrediente.Raiz, E1MetaB = 5,
                TituloE2 = "Etapa 2/3 — Forja Vulcânica",
                E2TipoA = TipoIngrediente.Cristal, E2MetaA = 6,
                E2TemB = true, E2TipoB = TipoIngrediente.Pedra, E2MetaB = 5,
                TituloE3 = "Etapa 3/3 — Essência Primordial",
                E3TipoA = TipoIngrediente.Essencia, E3MetaA = 8,
                DuracaoFervura = 22f,

                QtdArvores = 6,
                QtdRochas = 7,
                QtdCristais = 7,
                QtdRaizes = 6,

                PosicoesArbustos = new[]
                {
                    new Vector3(-5.8f, -2.2f, 0f),
                    new Vector3(4.2f, 2.2f, 0f),
                    new Vector3(-14.5f, 2.8f, 0f),
                    new Vector3(-18.2f, -2.8f, 0f),
                    new Vector3(13.5f, -2.2f, 0f),
                    new Vector3(-4.5f, -16.2f, 0f)
                },
                PontesQuebradas = null,
                ZonasGelo = null,
                PosicoesGeiseres = new[]
                {
                    new Vector3(-14.8f, -2.2f, 0f),
                    new Vector3(13.8f, 2.6f, 0f),
                    new Vector3(-4.5f, -12.0f, 0f),
                    new Vector3(3.5f, -12.0f, 0f),
                    new Vector3(3.2f, -16.5f, 0f)
                }
            }
        };
    }

    private enum TipoTilePonte
    {
        Nenhum,
        HorizontalInteira,
        VerticalInteira,
        VaoQuebrado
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

        ConstruirTilemapsIlha(cfg);

        LimparFilhos("RecursosIlha");
        LimparFilhos("DecoracoesIlha");
        LimparFilhos("InimigosIlha");
        RemoverAntigosPorNome("ExtrasIlha");

        Transform containerRecursos = GameObject.Find("RecursosIlha")?.transform;
        Transform containerDecor = GameObject.Find("DecoracoesIlha")?.transform;
        Transform containerInimigos = GameObject.Find("InimigosIlha")?.transform;

        GameObject containerExtrasGo = new GameObject("ExtrasIlha");
        Transform containerExtras = containerExtrasGo.transform;

        PopularMecanicasExclusivas(cfg, containerExtras);
        CorrigirColisaoAguaCenaAtual();

        var campAnchors = ColetarAncorasAcampamento();
        var entradasPontes = ColetarEntradasPontes(cfg.Estacao);
        var ocupadasSolidas = new List<Vector3>();
        var candidatasSolidas = GerarCandidatas(cfg.Estacao, 1.2f, 2.5f, campAnchors, entradasPontes);
        var rng = new System.Random(500 + (int)cfg.Estacao * 53);
        Embaralhar(candidatasSolidas, rng);

        ReposicionarGeiseres(cfg, containerExtras, campAnchors, entradasPontes, ocupadasSolidas, candidatasSolidas);
        PopularInimigosEFendas(cfg, containerInimigos, campAnchors, entradasPontes, ocupadasSolidas, candidatasSolidas);
        PopularArbustos(cfg, containerRecursos, campAnchors, entradasPontes, ocupadasSolidas, candidatasSolidas);
        PopularRecursosMineraveis(cfg, prefabRecursoRaiz, containerRecursos, ocupadasSolidas, candidatasSolidas);
        PopularDecoracoes(cfg, containerDecor, ocupadasSolidas, campAnchors, entradasPontes);

        ConfigurarCaldeirao(cfg);
        ConfigurarSpawner(cfg, prefabRecursoRaiz, containerRecursos);
        ConfigurarGameManager(cfg);
        ConfigurarTemaEstacaoNaCena(
            cfg.NomeEstacaoHUD,
            true,
            cfg.NomeIngredienteSazonal,
            cfg.NomeSpriteDropSazonal,
            cfg.CorIngredienteSazonal
        );

        GameObject canvas = GameObject.Find("Canvas");
        if (canvas != null)
        {
            ConfigurarHUD6Recursos(canvas, true, cfg.NomeSpriteDropSazonal);
        }

        AlinharTodasSombrasCenaAtual();

        EditorSceneManager.MarkSceneDirty(cena);
        EditorSceneManager.SaveScene(cena);
    }

    private static List<Vector3> ColetarAncorasAcampamento()
    {
        var ancoras = new List<Vector3>();
        var pm = UnityEngine.Object.FindAnyObjectByType<PlayerMovement>();
        if (pm != null) ancoras.Add(pm.transform.position);
        var cald = UnityEngine.Object.FindAnyObjectByType<Caldeirao>();
        if (cald != null) ancoras.Add(cald.transform.position);
        var banc = UnityEngine.Object.FindAnyObjectByType<BancadaCraft>();
        if (banc != null) ancoras.Add(banc.transform.position);
        if (ancoras.Count == 0) ancoras.Add(new Vector3(-1f, 0.5f, 0f));
        return ancoras;
    }

    private static List<Vector3> ColetarEntradasPontes(EstacaoIlha estacao)
    {
        var entradas = new List<Vector3>();
        for (int x = -28; x <= 28; x++)
        {
            for (int y = -26; y <= 22; y++)
            {
                if (ObterTipoPonteTile(estacao, x, y) != TipoTilePonte.Nenhum)
                {
                    entradas.Add(new Vector3(x + 0.5f, y + 0.5f, 0f));
                }
            }
        }
        return entradas;
    }

    private static float DistanciaMinimaParaAgua(EstacaoIlha estacao, Vector3 pos)
    {
        int cx = Mathf.FloorToInt(pos.x);
        int cy = Mathf.FloorToInt(pos.y);
        float minDistSq = float.MaxValue;
        for (int gx = cx - 3; gx <= cx + 3; gx++)
        {
            for (int gy = cy - 3; gy <= cy + 3; gy++)
            {
                if (IsSolo(estacao, gx, gy)) continue;
                float clampedX = Mathf.Clamp(pos.x, gx, gx + 1f);
                float clampedY = Mathf.Clamp(pos.y, gy, gy + 1f);
                float dx = pos.x - clampedX;
                float dy = pos.y - clampedY;
                float dSq = dx * dx + dy * dy;
                if (dSq < minDistSq) minDistSq = dSq;
            }
        }
        return Mathf.Sqrt(minDistSq);
    }

    private static List<Vector3> GerarCandidatas(
        EstacaoIlha estacao,
        float distMinAgua,
        float distMinAncoras,
        List<Vector3> campAnchors,
        List<Vector3> entradasPontes)
    {
        var candidatas = new List<Vector3>();
        for (int x = -28; x <= 28; x++)
        {
            for (int y = -26; y <= 22; y++)
            {
                if (!IsSolo(estacao, x, y) || IsCaminho(estacao, x, y) ||
                    IsGeloEscorregadio(estacao, x, y) || ObterTipoPonteTile(estacao, x, y) != TipoTilePonte.Nenhum)
                {
                    continue;
                }

                Vector3 world = new Vector3(x + 0.5f, y + 0.5f, 0f);
                if (DistanciaMinimaParaAgua(estacao, world) < distMinAgua) continue;

                bool pertoAncora = false;
                for (int i = 0; i < campAnchors.Count; i++)
                {
                    if (Vector2.Distance(world, campAnchors[i]) < distMinAncoras) { pertoAncora = true; break; }
                }
                if (pertoAncora) continue;

                for (int i = 0; i < entradasPontes.Count; i++)
                {
                    if (Vector2.Distance(world, entradasPontes[i]) < distMinAncoras) { pertoAncora = true; break; }
                }
                if (pertoAncora) continue;

                candidatas.Add(world);
            }
        }
        return candidatas;
    }

    private static bool PosicaoLivre(
        EstacaoIlha estacao,
        Vector3 pos,
        float distMinAgua,
        float distMinAncora,
        float distMinSolidos,
        List<Vector3> campAnchors,
        List<Vector3> entradasPontes,
        List<Vector3> ocupadas)
    {
        int gx = Mathf.FloorToInt(pos.x);
        int gy = Mathf.FloorToInt(pos.y);
        if (!IsSolo(estacao, gx, gy) || ObterTipoPonteTile(estacao, gx, gy) != TipoTilePonte.Nenhum) return false;
        if (DistanciaMinimaParaAgua(estacao, pos) < distMinAgua) return false;

        for (int i = 0; i < campAnchors.Count; i++)
        {
            if (Vector2.Distance(pos, campAnchors[i]) < distMinAncora) return false;
        }
        for (int i = 0; i < entradasPontes.Count; i++)
        {
            if (Vector2.Distance(pos, entradasPontes[i]) < distMinAncora) return false;
        }
        for (int i = 0; i < ocupadas.Count; i++)
        {
            if (Vector2.Distance(pos, ocupadas[i]) < distMinSolidos) return false;
        }
        return true;
    }

    private static Vector3 ValidarOuAjustarPosicao(
        EstacaoIlha estacao,
        Vector3 desejada,
        List<Vector3> campAnchors,
        List<Vector3> entradasPontes,
        List<Vector3> ocupadas,
        List<Vector3> candidatas,
        float distMinSolidos = 2.05f)
    {
        if (PosicaoLivre(estacao, desejada, 1.2f, 2.5f, distMinSolidos, campAnchors, entradasPontes, ocupadas))
        {
            return desejada;
        }

        Vector3 melhor = desejada;
        float melhorDist = float.MaxValue;
        for (int i = 0; i < candidatas.Count; i++)
        {
            Vector3 c = candidatas[i];
            if (!PosicaoLivre(estacao, c, 1.2f, 2.5f, distMinSolidos, campAnchors, entradasPontes, ocupadas)) continue;
            float d = Vector2.Distance(desejada, c);
            if (d < melhorDist)
            {
                melhorDist = d;
                melhor = c;
            }
        }
        return melhor;
    }

    private static void RemoverAntigosPorNome(string nome)
    {
        GameObject antigo = GameObject.Find(nome);
        if (antigo != null) UnityEngine.Object.DestroyImmediate(antigo);
    }

    private static bool DentroElipse(int x, int y, float cx, float cy, float rx, float ry)
    {
        float dx = (x - cx) / rx;
        float dy = (y - cy) / ry;
        return (dx * dx + dy * dy) <= 1.0f;
    }

    private static bool IsSolo(EstacaoIlha estacao, int x, int y)
    {
        switch (estacao)
        {
            case EstacaoIlha.Verao:
                bool corpoOesteV = DentroElipse(x, y, -5.5f, 0.5f, 8.6f, 7.4f);
                bool bracoNorteV = DentroElipse(x, y, 0.2f, 6.2f, 6.4f, 4.2f);
                bool bracoSulV = DentroElipse(x, y, 0.8f, -6.2f, 6.6f, 4.4f);
                bool caisCentroV = DentroElipse(x, y, 3.2f, 0.5f, 3.6f, 1.9f);
                bool enseadaNorteV = DentroElipse(x, y, 5.6f, 3.4f, 1.6f, 1.3f);
                bool enseadaSulV = DentroElipse(x, y, 5.6f, -2.4f, 1.6f, 1.3f);
                bool meiaLuaV = (corpoOesteV || bracoNorteV || bracoSulV || caisCentroV) && !enseadaNorteV && !enseadaSulV;

                bool recifeLesteV = DentroElipse(x, y, 16.5f, 0.8f, 6.2f, 6.2f) ||
                                    DentroElipse(x, y, 18.5f, -2.6f, 4.0f, 3.8f);
                return meiaLuaV || recifeLesteV;

            case EstacaoIlha.Outono:
                bool clareiraNWO = DentroElipse(x, y, -3.5f, 2.2f, 8.6f, 5.8f) ||
                                   DentroElipse(x, y, -10.5f, 3.5f, 6.2f, 5.0f) ||
                                   DentroElipse(x, y, -8.5f, -3.0f, 4.4f, 3.8f);
                bool clareiraNEO = DentroElipse(x, y, 15.2f, 3.2f, 6.4f, 5.6f) ||
                                   DentroElipse(x, y, 17.5f, 0.2f, 4.2f, 3.8f);
                bool ilhaSulO = DentroElipse(x, y, -1.5f, -12.2f, 7.6f, 4.4f) ||
                                DentroElipse(x, y, 4.2f, -12.6f, 4.6f, 3.6f);
                return clareiraNWO || clareiraNEO || ilhaSulO;

            case EstacaoIlha.Inverno:
                bool centralI = DentroElipse(x, y, -1.0f, 0.5f, 6.4f, 5.0f) ||
                                DentroElipse(x, y, -5.0f, 0.5f, 4.5f, 4.2f);
                bool norteI = DentroElipse(x, y, -0.5f, 12.6f, 8.0f, 5.0f) ||
                              DentroElipse(x, y, -6.5f, 12.2f, 4.2f, 3.4f);
                bool lesteI = DentroElipse(x, y, 14.8f, 0.5f, 6.0f, 5.8f) ||
                              DentroElipse(x, y, 18.2f, -2.0f, 3.8f, 3.4f);
                bool sulI = DentroElipse(x, y, -0.8f, -13.8f, 7.8f, 5.0f) ||
                            DentroElipse(x, y, 4.5f, -14.0f, 4.2f, 3.4f);
                return centralI || norteI || lesteI || sulI;

            case EstacaoIlha.Vulcanica:
            default:
                bool centralVu = DentroElipse(x, y, -1.0f, 0.5f, 7.2f, 5.2f) ||
                                 DentroElipse(x, y, 4.5f, 2.8f, 3.5f, 2.8f) ||
                                 DentroElipse(x, y, -5.8f, -2.8f, 3.5f, 2.8f);
                bool oesteVu = DentroElipse(x, y, -17.9f, 0.5f, 6.8f, 6.0f) ||
                               DentroElipse(x, y, -19.5f, -2.8f, 3.8f, 3.4f);
                bool lesteVu = DentroElipse(x, y, 16.8f, 0.5f, 7.0f, 6.2f) ||
                               DentroElipse(x, y, 18.5f, 3.5f, 3.8f, 3.4f);
                bool arenaSulVu = DentroElipse(x, y, -0.5f, -15.4f, 8.4f, 7.2f);
                return centralVu || oesteVu || lesteVu || arenaSulVu;
        }
    }

    private static TipoTilePonte ObterTipoPonteTile(EstacaoIlha estacao, int x, int y)
    {
        switch (estacao)
        {
            case EstacaoIlha.Verao:
                if (y >= 0 && y <= 1)
                {
                    if (x == 6 || x == 11) return TipoTilePonte.HorizontalInteira;
                    if (x >= 7 && x <= 10) return TipoTilePonte.VaoQuebrado;
                }
                return TipoTilePonte.Nenhum;

            case EstacaoIlha.Outono:
                if (x >= 5 && x <= 9 && y >= 2 && y <= 3) return TipoTilePonte.HorizontalInteira;
                if (x >= -4 && x <= -3 && y >= -8 && y <= -3) return TipoTilePonte.VerticalInteira;
                return TipoTilePonte.Nenhum;

            case EstacaoIlha.Inverno:
                if (x >= -1 && x <= 0 && y >= 5 && y <= 8) return TipoTilePonte.VerticalInteira;
                if (x >= 5 && x <= 9 && y >= 0 && y <= 1) return TipoTilePonte.HorizontalInteira;
                if (x >= -1 && x <= 0)
                {
                    if (y == -4 || y == -9) return TipoTilePonte.VerticalInteira;
                    if (y >= -8 && y <= -5) return TipoTilePonte.VaoQuebrado;
                }
                return TipoTilePonte.Nenhum;

            case EstacaoIlha.Vulcanica:
            default:
                if (y >= 0 && y <= 1 && ((x >= -12 && x <= -8) || (x >= 6 && x <= 10)))
                {
                    return TipoTilePonte.HorizontalInteira;
                }
                if (x >= -1 && x <= 0 && y >= -9 && y <= -4)
                {
                    return TipoTilePonte.VerticalInteira;
                }
                return TipoTilePonte.Nenhum;
        }
    }

    private static bool IsGeloEscorregadio(EstacaoIlha estacao, int x, int y)
    {
        if (estacao != EstacaoIlha.Inverno) return false;
        bool leste = x >= 11 && x <= 13 && y >= -1 && y <= 1;
        bool sul = x >= -2 && x <= 1 && y >= -12 && y <= -10;
        return (leste || sul) && IsSolo(estacao, x, y);
    }

    private static bool IsCaminho(EstacaoIlha estacao, int x, int y)
    {
        if (!IsSolo(estacao, x, y)) return false;

        switch (estacao)
        {
            case EstacaoIlha.Verao:
                return ((y == 0 || y == 1) && x >= -4 && x <= 15) ||
                       ((x == -1 || x == 0) && y >= -5 && y <= 3);

            case EstacaoIlha.Outono:
                return ((y == 2 || y == 3) && x >= -4 && x <= 13) ||
                       ((x == -4 || x == -3) && y >= -10 && y <= 2) ||
                       ((x == -1 || x == 0) && y >= -1 && y <= 3);

            case EstacaoIlha.Inverno:
                return ((y == 0 || y == 1) && x >= -4 && x <= 10) ||
                       ((x == -1 || x == 0) && y >= -10 && y <= 10);

            case EstacaoIlha.Vulcanica:
            default:
                return ((y == 0 || y == 1) && x >= -15 && x <= 14) ||
                       ((x == -1 || x == 0) && y >= -11 && y <= 2);
        }
    }

    private static void ConstruirTilemapsIlha(ConfigIlha cfg)
    {
        Tilemap tmAgua = GameObject.Find("Tilemap_Agua")?.GetComponent<Tilemap>();
        Tilemap tmBorda = GameObject.Find("Tilemap_Borda")?.GetComponent<Tilemap>();
        Tilemap tmChao = GameObject.Find("Tilemap_Chao")?.GetComponent<Tilemap>();

        if (tmAgua == null || tmBorda == null || tmChao == null)
        {
            Debug.LogWarning("[ConstrutorIlhas] Um ou mais Tilemaps não encontrados na cena.");
            return;
        }

        tmAgua.ClearAllTiles();
        tmBorda.ClearAllTiles();
        tmChao.ClearAllTiles();

        Tile tAgua = AssetDatabase.LoadAssetAtPath<Tile>($"{PastaTiles}/{cfg.TileAgua}.asset");
        Tile tBorda = AssetDatabase.LoadAssetAtPath<Tile>($"{PastaTiles}/{cfg.TileBorda}.asset");
        Tile tSolo1 = AssetDatabase.LoadAssetAtPath<Tile>($"{PastaTiles}/{cfg.TileSoloPrincipal}.asset");
        Tile tSolo2 = AssetDatabase.LoadAssetAtPath<Tile>($"{PastaTiles}/{cfg.TileSoloSecundario}.asset");
        Tile tCam = AssetDatabase.LoadAssetAtPath<Tile>($"{PastaTiles}/{cfg.TileCaminho}.asset");
        Tile tPonteH = AssetDatabase.LoadAssetAtPath<Tile>($"{PastaTiles}/{cfg.TilePonteH}.asset");
        Tile tPonteV = AssetDatabase.LoadAssetAtPath<Tile>($"{PastaTiles}/{cfg.TilePonteV}.asset");
        Tile tGelo = AssetDatabase.LoadAssetAtPath<Tile>($"{PastaTiles}/Tile_GeloEscorregadio.asset");

        for (int x = -44; x <= 44; x++)
        {
            for (int y = -36; y <= 30; y++)
            {
                tmAgua.SetTile(new Vector3Int(x, y, 0), tAgua);
            }
        }

        for (int x = -30; x <= 30; x++)
        {
            for (int y = -28; y <= 24; y++)
            {
                Vector3Int pos = new Vector3Int(x, y, 0);
                bool solo = IsSolo(cfg.Estacao, x, y);
                TipoTilePonte tipoPonte = ObterTipoPonteTile(cfg.Estacao, x, y);

                if (tipoPonte == TipoTilePonte.HorizontalInteira)
                {
                    tmChao.SetTile(pos, tPonteH);
                }
                else if (tipoPonte == TipoTilePonte.VerticalInteira)
                {
                    tmChao.SetTile(pos, tPonteV);
                }
                else if (tipoPonte == TipoTilePonte.VaoQuebrado)
                {
                    // Deixar vão aberto sobre Tilemap_Agua para revelar água/lava por baixo das pontas quebradas
                }
                else if (solo)
                {
                    if (IsGeloEscorregadio(cfg.Estacao, x, y) && tGelo != null)
                    {
                        tmChao.SetTile(pos, tGelo);
                    }
                    else if (IsCaminho(cfg.Estacao, x, y))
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
                }

                if (solo && !IsSolo(cfg.Estacao, x, y - 1) && ObterTipoPonteTile(cfg.Estacao, x, y - 1) == TipoTilePonte.Nenhum)
                {
                    tmBorda.SetTile(new Vector3Int(x, y - 1, 0), tBorda);
                }
            }
        }
    }

    private static void PopularMecanicasExclusivas(ConfigIlha cfg, Transform containerExtras)
    {
        if (cfg.PontesQuebradas != null)
        {
            GameObject prefabPonte = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Ponte_Quebrada.prefab");
            Sprite spQueb = AssetDatabase.LoadAssetAtPath<Sprite>($"{PastaPixelArt}/Tile_PonteQuebrada.png");
            Sprite spPontaEsq = AssetDatabase.LoadAssetAtPath<Sprite>($"{PastaPixelArt}/PonteQuebrada_PontaEsq.png");
            Sprite spPontaDir = AssetDatabase.LoadAssetAtPath<Sprite>($"{PastaPixelArt}/PonteQuebrada_PontaDir.png");
            Sprite spPontaCima = AssetDatabase.LoadAssetAtPath<Sprite>($"{PastaPixelArt}/PonteQuebrada_PontaCima.png");
            Sprite spPontaBaixo = AssetDatabase.LoadAssetAtPath<Sprite>($"{PastaPixelArt}/PonteQuebrada_PontaBaixo.png");
            Tilemap tmChao = GameObject.Find("Tilemap_Chao")?.GetComponent<Tilemap>();

            for (int i = 0; i < cfg.PontesQuebradas.Length; i++)
            {
                ConfigPonteQuebrada cp = cfg.PontesQuebradas[i];
                bool horiz = cp.Orientacao == OrientacaoPonte.Horizontal;
                string nomeTileCons = horiz ? cfg.TilePonteH : cfg.TilePonteV;
                Sprite spCons = AssetDatabase.LoadAssetAtPath<Sprite>($"{PastaPixelArt}/{nomeTileCons}.png");
                TileBase tileCons = AssetDatabase.LoadAssetAtPath<TileBase>($"{PastaTiles}/{nomeTileCons}.asset");
                Sprite spInicio = horiz ? spPontaEsq : spPontaBaixo;
                Sprite spFim = horiz ? spPontaDir : spPontaCima;

                GameObject go = (GameObject)PrefabUtility.InstantiatePrefab(prefabPonte, containerExtras);
                go.name = $"Ponte_Quebrada_{i + 1}";
                go.transform.position = cp.PosicaoMundo;

                for (int c = go.transform.childCount - 1; c >= 0; c--)
                {
                    UnityEngine.Object.DestroyImmediate(go.transform.GetChild(c).gameObject);
                }

                var visuals = new List<SpriteRenderer>();
                float startX = -((cp.Colunas - 1) * 0.5f);
                float startY = -((cp.Linhas - 1) * 0.5f);
                for (int dx = 0; dx < cp.Colunas; dx++)
                {
                    for (int dy = 0; dy < cp.Linhas; dy++)
                    {
                        GameObject v = new GameObject($"Visual_{dx}_{dy}");
                        v.transform.SetParent(go.transform, false);
                        v.transform.localPosition = new Vector3(startX + dx, startY + dy, 0f);
                        SpriteRenderer sr = v.AddComponent<SpriteRenderer>();
                        sr.sprite = spQueb;
                        sr.sortingLayerName = "Default";
                        sr.sortingOrder = -9;
                        visuals.Add(sr);
                    }
                }

                BoxCollider2D[] boxes = go.GetComponents<BoxCollider2D>();
                BoxCollider2D blocker = null;
                BoxCollider2D trigger = null;
                for (int b = 0; b < boxes.Length; b++)
                {
                    if (boxes[b].isTrigger) trigger = boxes[b];
                    else blocker = boxes[b];
                }
                if (blocker != null) blocker.size = new Vector2(cp.Colunas, cp.Linhas);
                if (trigger != null) trigger.size = new Vector2(cp.Colunas + 2.0f, cp.Linhas + 2.0f);

                PonteQuebrada pq = go.GetComponent<PonteQuebrada>();
                if (pq != null)
                {
                    SerializedObject so = new SerializedObject(pq);
                    so.FindProperty("_orientacao").enumValueIndex = (int)cp.Orientacao;
                    so.FindProperty("_custoMadeira").intValue = cp.CustoMadeira;
                    so.FindProperty("_custoPedra").intValue = cp.CustoPedra;
                    if (spQueb != null) so.FindProperty("_spriteQuebrada").objectReferenceValue = spQueb;
                    if (spInicio != null) so.FindProperty("_spritePontaInicio").objectReferenceValue = spInicio;
                    if (spFim != null) so.FindProperty("_spritePontaFim").objectReferenceValue = spFim;
                    if (spCons != null) so.FindProperty("_spriteConsertada").objectReferenceValue = spCons;
                    if (blocker != null) so.FindProperty("_bloqueadorFisico").objectReferenceValue = blocker;
                    if (trigger != null) so.FindProperty("_triggerInteracao").objectReferenceValue = trigger;
                    if (tmChao != null) so.FindProperty("_tilemapChao").objectReferenceValue = tmChao;
                    if (tileCons != null) so.FindProperty("_tileConsertada").objectReferenceValue = tileCons;

                    SerializedProperty arr = so.FindProperty("_renderizadoresVisual");
                    arr.arraySize = visuals.Count;
                    for (int v = 0; v < visuals.Count; v++)
                    {
                        arr.GetArrayElementAtIndex(v).objectReferenceValue = visuals[v];
                    }
                    so.ApplyModifiedPropertiesWithoutUndo();
                    pq.AplicarVisualAtual();
                }
            }
        }

        if (cfg.ZonasGelo != null)
        {
            for (int i = 0; i < cfg.ZonasGelo.Length; i++)
            {
                ConfigZonaGelo zg = cfg.ZonasGelo[i];
                GameObject go = new GameObject(zg.Nome);
                go.transform.SetParent(containerExtras, false);
                go.transform.position = zg.PosicaoMundo;
                BoxCollider2D col = go.AddComponent<BoxCollider2D>();
                col.isTrigger = true;
                col.size = zg.TamanhoCollider;
                go.AddComponent<ZonaGelo>();
            }
        }
    }

    private static void ReposicionarGeiseres(
        ConfigIlha cfg,
        Transform containerExtras,
        List<Vector3> campAnchors,
        List<Vector3> entradasPontes,
        List<Vector3> ocupadasSolidas,
        List<Vector3> candidatas)
    {
        if (cfg.PosicoesGeiseres == null || cfg.PosicoesGeiseres.Length == 0) return;

        GameObject prefabGeiser = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Geiser_Lava.prefab");
        for (int i = 0; i < cfg.PosicoesGeiseres.Length; i++)
        {
            Vector3 pos = ValidarOuAjustarPosicao(cfg.Estacao, cfg.PosicoesGeiseres[i], campAnchors, entradasPontes, ocupadasSolidas, candidatas, 2.2f);
            GameObject go = (GameObject)PrefabUtility.InstantiatePrefab(prefabGeiser, containerExtras);
            go.name = $"Geiser_Lava_{i + 1}";
            go.transform.position = pos;
            ocupadasSolidas.Add(pos);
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

    private static void PopularArbustos(
        ConfigIlha cfg,
        Transform containerRecursos,
        List<Vector3> campAnchors,
        List<Vector3> entradasPontes,
        List<Vector3> ocupadasSolidas,
        List<Vector3> candidatas)
    {
        GameObject prefabArbusto = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Arbusto_Frutas.prefab");
        Sprite spArbCheio = AssetDatabase.LoadAssetAtPath<Sprite>($"{PastaPixelArt}/{cfg.NomeSpriteArbustoCheio}.png");
        Sprite spArbVazio = AssetDatabase.LoadAssetAtPath<Sprite>($"{PastaPixelArt}/{cfg.NomeSpriteArbustoVazio}.png");

        if (prefabArbusto == null || cfg.PosicoesArbustos == null) return;

        for (int i = 0; i < cfg.PosicoesArbustos.Length; i++)
        {
            Vector3 pos = ValidarOuAjustarPosicao(cfg.Estacao, cfg.PosicoesArbustos[i], campAnchors, entradasPontes, ocupadasSolidas, candidatas, 2.05f);
            GameObject arb = (GameObject)PrefabUtility.InstantiatePrefab(prefabArbusto, containerRecursos);
            arb.name = $"Arbusto_Frutas_{i + 1}";
            arb.transform.position = pos;

            SpriteRenderer sr = arb.GetComponent<SpriteRenderer>();
            if (sr != null && spArbCheio != null)
            {
                sr.sprite = spArbCheio;
                sr.color = Color.white;
            }

            ArbustoFrutas af = arb.GetComponent<ArbustoFrutas>();
            if (af != null)
            {
                SerializedObject so = new SerializedObject(af);
                if (spArbCheio != null) so.FindProperty("_spriteComFrutas").objectReferenceValue = spArbCheio;
                if (spArbVazio != null) so.FindProperty("_spriteVazio").objectReferenceValue = spArbVazio;
                so.ApplyModifiedPropertiesWithoutUndo();
            }

            arb.GetComponent<OrdenacaoProfundidade>()?.AtualizarOrdem();
            ocupadasSolidas.Add(pos);
        }
    }

    private static void PopularDecoracoes(
        ConfigIlha cfg,
        Transform containerDecor,
        List<Vector3> ocupadasSolidas,
        List<Vector3> campAnchors,
        List<Vector3> entradasPontes)
    {
        if (cfg.NomesDecoracao == null || containerDecor == null) return;

        var spritesDecor = new List<Sprite>();
        foreach (string nd in cfg.NomesDecoracao)
        {
            Sprite sp = AssetDatabase.LoadAssetAtPath<Sprite>($"{PastaPixelArt}/{nd}.png");
            if (sp != null) spritesDecor.Add(sp);
        }
        if (spritesDecor.Count == 0) return;

        var candDecor = GerarCandidatas(cfg.Estacao, 0.85f, 1.8f, campAnchors, entradasPontes);
        var rng = new System.Random(100 + (int)cfg.Estacao * 37);
        Embaralhar(candDecor, rng);

        var aceitasDecor = new List<Vector3>();
        int criados = 0;

        for (int i = 0; i < candDecor.Count && criados < 26; i++)
        {
            Vector3 pos = candDecor[i];

            bool pertoSolido = false;
            for (int s = 0; s < ocupadasSolidas.Count; s++)
            {
                if (Vector2.Distance(pos, ocupadasSolidas[s]) < 1.25f) { pertoSolido = true; break; }
            }
            if (pertoSolido) continue;

            bool pertoOutraDecor = false;
            for (int d = 0; d < aceitasDecor.Count; d++)
            {
                if (Vector2.Distance(pos, aceitasDecor[d]) < 1.35f) { pertoOutraDecor = true; break; }
            }
            if (pertoOutraDecor) continue;

            GameObject go = new GameObject($"Decor_{criados + 1}");
            go.transform.SetParent(containerDecor, false);
            go.transform.position = pos;
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = spritesDecor[rng.Next(spritesDecor.Count)];
            sr.color = Color.white;
            sr.sortingLayerName = "Default";
            sr.sortingOrder = -8;

            aceitasDecor.Add(pos);
            criados++;
        }
    }

    private static void PopularRecursosMineraveis(
        ConfigIlha cfg,
        GameObject prefabRaiz,
        Transform containerRecursos,
        List<Vector3> ocupadasSolidas,
        List<Vector3> candidatas)
    {
        GameObject prefabArvore = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Recurso_Arvore.prefab");
        GameObject prefabRocha = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Recurso_Rocha.prefab");
        GameObject prefabCristal = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Recurso_VeioCristal.prefab");

        Sprite spArvore = !string.IsNullOrEmpty(cfg.NomeSpriteArvore) ? AssetDatabase.LoadAssetAtPath<Sprite>($"{PastaPixelArt}/{cfg.NomeSpriteArvore}.png") : null;
        Sprite spRocha = !string.IsNullOrEmpty(cfg.NomeSpriteRocha) ? AssetDatabase.LoadAssetAtPath<Sprite>($"{PastaPixelArt}/{cfg.NomeSpriteRocha}.png") : null;
        Sprite spCristal = !string.IsNullOrEmpty(cfg.NomeSpriteCristal) ? AssetDatabase.LoadAssetAtPath<Sprite>($"{PastaPixelArt}/{cfg.NomeSpriteCristal}.png") : null;
        Sprite spNoSazonal = !string.IsNullOrEmpty(cfg.NomeSpriteNoSazonal) ? AssetDatabase.LoadAssetAtPath<Sprite>($"{PastaPixelArt}/{cfg.NomeSpriteNoSazonal}.png") : null;

        Predicate<Vector3> filtroCristal = cfg.Estacao switch
        {
            EstacaoIlha.Verao => p => p.x >= 11.0f,
            EstacaoIlha.Outono => p => p.y <= -7.0f,
            EstacaoIlha.Inverno => p => p.y <= -8.0f,
            _ => p => p.x >= 9.0f || p.y <= -9.0f
        };
        Predicate<Vector3> filtroArvore = cfg.Estacao switch
        {
            EstacaoIlha.Verao => p => p.x <= 6.0f && p.y >= 1.0f,
            EstacaoIlha.Outono => p => p.x <= 4.0f && p.y >= -4.0f,
            EstacaoIlha.Inverno => p => p.y >= 6.0f,
            _ => p => p.x <= -11.0f
        };
        Predicate<Vector3> filtroRocha = cfg.Estacao switch
        {
            EstacaoIlha.Verao => p => p.x <= 6.0f && p.y <= 0.0f,
            EstacaoIlha.Outono => p => p.x >= 8.0f,
            EstacaoIlha.Inverno => p => p.x >= 9.0f,
            _ => p => p.x >= 9.0f
        };
        Predicate<Vector3> filtroSazonal = cfg.Estacao switch
        {
            EstacaoIlha.Verao => p => p.x <= 6.0f && p.y <= 2.5f,
            EstacaoIlha.Outono => p => p.x <= 5.0f && p.y >= -4.0f,
            EstacaoIlha.Inverno => p => p.y >= 6.0f || (p.y >= -4.5f && p.y <= 5.5f && p.x <= 5.5f),
            _ => p => p.x <= -11.0f || (p.x >= -7.5f && p.x <= 5.5f && p.y >= -4.5f)
        };

        SpawnarLoteRecurso(prefabCristal, "Recurso_VeioCristal", cfg.QtdCristais, spCristal, cfg.EscalaCristal, candidatas, ocupadasSolidas, containerRecursos, filtroCristal);
        SpawnarLoteRecurso(prefabRocha, "Recurso_Rocha", cfg.QtdRochas, spRocha, cfg.EscalaRocha, candidatas, ocupadasSolidas, containerRecursos, filtroRocha);
        SpawnarLoteRecurso(prefabArvore, "Recurso_Arvore", cfg.QtdArvores, spArvore, cfg.EscalaArvore, candidatas, ocupadasSolidas, containerRecursos, filtroArvore);
        int criadosRaiz = SpawnarLoteRecurso(prefabRaiz, "Recurso_Raiz", cfg.QtdRaizes, spNoSazonal, cfg.EscalaNoSazonal, candidatas, ocupadasSolidas, containerRecursos, filtroSazonal, cfg.CorIngredienteSazonal);

        int totalEsperado = cfg.QtdCristais + cfg.QtdRochas + cfg.QtdArvores + cfg.QtdRaizes;
        if (criadosRaiz < cfg.QtdRaizes)
        {
            Debug.LogWarning($"[ConstrutorIlhas] {cfg.NomeEstacaoHUD}: nós sazonais spawnados {criadosRaiz}/{cfg.QtdRaizes}. Candidatas={candidatas.Count}, Ocupadas={ocupadasSolidas.Count}/{totalEsperado}");
        }
    }

    private static int SpawnarLoteRecurso(
        GameObject prefab,
        string prefixoNome,
        int quantidade,
        Sprite spriteOverride,
        float escalaOverride,
        List<Vector3> candidatas,
        List<Vector3> ocupadas,
        Transform container,
        Predicate<Vector3> filtroPreferido = null,
        Color? corParticulaOverride = null)
    {
        if (prefab == null || quantidade <= 0) return 0;

        int criados = 0;
        for (int passo = 0; passo < 2 && criados < quantidade; passo++)
        {
            bool usarFiltro = passo == 0 && filtroPreferido != null;
            foreach (Vector3 cand in candidatas)
            {
                if (criados >= quantidade) break;
                if (usarFiltro && !filtroPreferido(cand)) continue;

                bool livre = true;
                foreach (Vector3 oc in ocupadas)
                {
                    if (Vector2.Distance(cand, oc) < 2.02f)
                    {
                        livre = false;
                        break;
                    }
                }
                if (!livre) continue;

                GameObject go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, container);
                go.name = $"{prefixoNome}_{criados + 1}";
                go.transform.position = cand;
                if (escalaOverride > 0f)
                {
                    go.transform.localScale = new Vector3(escalaOverride, escalaOverride, 1f);
                }

                SpriteRenderer sr = go.GetComponent<SpriteRenderer>();
                if (sr != null)
                {
                    if (spriteOverride != null) sr.sprite = spriteOverride;
                    sr.color = Color.white;
                }

                if (corParticulaOverride.HasValue)
                {
                    RecursoMineravel rm = go.GetComponent<RecursoMineravel>();
                    if (rm != null)
                    {
                        SerializedObject soRm = new SerializedObject(rm);
                        soRm.FindProperty("_corParticula").colorValue = corParticulaOverride.Value;
                        soRm.ApplyModifiedPropertiesWithoutUndo();
                    }
                }

                go.GetComponent<OrdenacaoProfundidade>()?.AtualizarOrdem();
                ocupadas.Add(cand);
                criados++;
            }
        }
        return criados;
    }

    private static void PopularInimigosEFendas(
        ConfigIlha cfg,
        Transform containerInimigos,
        List<Vector3> campAnchors,
        List<Vector3> entradasPontes,
        List<Vector3> ocupadasSolidas,
        List<Vector3> candidatas)
    {
        GameObject prefabFenda = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Fenda_Elemental.prefab");
        GameObject prefabInimigo = AssetDatabase.LoadAssetAtPath<GameObject>(cfg.CaminhoPrefabInimigo);
        GameObject overrideProj = !string.IsNullOrEmpty(cfg.CaminhoOverrideProjetilFenda)
            ? AssetDatabase.LoadAssetAtPath<GameObject>(cfg.CaminhoOverrideProjetilFenda)
            : null;

        if (prefabFenda != null && cfg.PosicoesFendas != null)
        {
            for (int i = 0; i < cfg.PosicoesFendas.Length; i++)
            {
                Vector3 pos = ValidarOuAjustarPosicao(cfg.Estacao, cfg.PosicoesFendas[i], campAnchors, entradasPontes, ocupadasSolidas, candidatas, 2.2f);
                GameObject fenda = (GameObject)PrefabUtility.InstantiatePrefab(prefabFenda, containerInimigos);
                fenda.name = $"Fenda_Elemental_{i + 1}";
                fenda.transform.position = pos;

                FendaElemental fe = fenda.GetComponent<FendaElemental>();
                if (fe != null)
                {
                    SerializedObject so = new SerializedObject(fe);
                    so.FindProperty("_vidaMaxima").intValue = cfg.VidaFenda;
                    if (prefabInimigo != null) so.FindProperty("_prefabInimigo").objectReferenceValue = prefabInimigo;
                    so.FindProperty("_tintSlimeInvocado").colorValue = cfg.TintInimigo;
                    so.FindProperty("_velocidadeSlimeInvocado").floatValue = 0f;
                    so.FindProperty("_overrideProjetilInimigo").objectReferenceValue = overrideProj;
                    so.ApplyModifiedPropertiesWithoutUndo();
                }
                fenda.GetComponent<OrdenacaoProfundidade>()?.AtualizarOrdem();
                ocupadasSolidas.Add(pos);
            }
        }

        if (prefabInimigo != null && cfg.PosicoesInimigosIniciais != null)
        {
            for (int i = 0; i < cfg.PosicoesInimigosIniciais.Length; i++)
            {
                Vector3 pos = ValidarOuAjustarPosicao(cfg.Estacao, cfg.PosicoesInimigosIniciais[i], campAnchors, entradasPontes, ocupadasSolidas, candidatas, 2.05f);
                GameObject ini = (GameObject)PrefabUtility.InstantiatePrefab(prefabInimigo, containerInimigos);
                ini.name = $"{prefabInimigo.name}_{i + 1}";
                ini.transform.position = pos;
                SpriteRenderer sr = ini.GetComponent<SpriteRenderer>();
                if (sr != null) sr.color = cfg.TintInimigo;
                ocupadasSolidas.Add(pos);
            }
        }

        if (cfg.TemChefeGolem)
        {
            GameObject prefabChefe = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Inimigo_GolemMagma_Chefe.prefab");
            if (prefabChefe != null)
            {
                Vector3 pos = ValidarOuAjustarPosicao(cfg.Estacao, cfg.PosicaoChefe, campAnchors, entradasPontes, ocupadasSolidas, candidatas, 2.2f);
                GameObject chefe = (GameObject)PrefabUtility.InstantiatePrefab(prefabChefe, containerInimigos);
                chefe.name = "Inimigo_GolemMagma_Chefe";
                chefe.transform.position = pos;
                ocupadasSolidas.Add(pos);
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
        Sprite spArvore = !string.IsNullOrEmpty(cfg.NomeSpriteArvore) ? AssetDatabase.LoadAssetAtPath<Sprite>($"{PastaPixelArt}/{cfg.NomeSpriteArvore}.png") : null;
        Sprite spRocha = !string.IsNullOrEmpty(cfg.NomeSpriteRocha) ? AssetDatabase.LoadAssetAtPath<Sprite>($"{PastaPixelArt}/{cfg.NomeSpriteRocha}.png") : null;
        Sprite spCristal = !string.IsNullOrEmpty(cfg.NomeSpriteCristal) ? AssetDatabase.LoadAssetAtPath<Sprite>($"{PastaPixelArt}/{cfg.NomeSpriteCristal}.png") : null;
        Sprite spNoSazonal = !string.IsNullOrEmpty(cfg.NomeSpriteNoSazonal) ? AssetDatabase.LoadAssetAtPath<Sprite>($"{PastaPixelArt}/{cfg.NomeSpriteNoSazonal}.png") : null;

        SerializedObject so = new SerializedObject(sp);
        so.FindProperty("_prefabRaiz").objectReferenceValue = prefabRaiz;
        so.FindProperty("_maxArvores").intValue = cfg.QtdArvores;
        so.FindProperty("_maxRochas").intValue = cfg.QtdRochas;
        so.FindProperty("_maxCristais").intValue = cfg.QtdCristais;
        so.FindProperty("_maxRaizes").intValue = cfg.QtdRaizes;

        so.FindProperty("_spriteArvore").objectReferenceValue = spArvore;
        so.FindProperty("_spriteRocha").objectReferenceValue = spRocha;
        so.FindProperty("_spriteCristal").objectReferenceValue = spCristal;
        so.FindProperty("_spriteRaizSazonal").objectReferenceValue = spNoSazonal;
        so.FindProperty("_escalaArvore").floatValue = cfg.EscalaArvore;
        so.FindProperty("_escalaRocha").floatValue = cfg.EscalaRocha;
        so.FindProperty("_escalaCristal").floatValue = cfg.EscalaCristal;
        so.FindProperty("_escalaRaizSazonal").floatValue = cfg.EscalaNoSazonal;
        so.FindProperty("_raioEspacoLivre").floatValue = 1.9f;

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
