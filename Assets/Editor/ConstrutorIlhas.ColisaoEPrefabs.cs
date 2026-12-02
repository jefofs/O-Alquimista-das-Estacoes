using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;

public static partial class ConstrutorIlhas
{
    private static readonly string[] CenasCincoIlhas =
    {
        "Assets/Scenes/Ilha_01_Primavera.unity",
        "Assets/Scenes/Ilha_02_Verao.unity",
        "Assets/Scenes/Ilha_03_Outono.unity",
        "Assets/Scenes/Ilha_04_Inverno.unity",
        "Assets/Scenes/Ilha_05_Vulcanica.unity"
    };

    [MenuItem("Alquimista/Corrigir Colisao Agua 5 Ilhas")]
    public static void CorrigirColisaoTodasIlhas()
    {
        GarantirTileColisaoSolida();

        for (int i = 0; i < CenasCincoIlhas.Length; i++)
        {
            string caminho = CenasCincoIlhas[i];
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(caminho) == null)
            {
                Debug.LogWarning($"[ConstrutorIlhas] Cena não encontrada: {caminho}");
                continue;
            }

            Scene cena = EditorSceneManager.OpenScene(caminho, OpenSceneMode.Single);
            CorrigirColisaoAguaCenaAtual();
            EditorSceneManager.MarkSceneDirty(cena);
            EditorSceneManager.SaveScene(cena);
        }

        EditorSceneManager.OpenScene(CenaIlha1, OpenSceneMode.Single);
        AssetDatabase.SaveAssets();
        Debug.Log("[ConstrutorIlhas] Colisão água/lava reconstruída nas 5 ilhas com sucesso!");
    }

    public static Tile GarantirTileColisaoSolida()
    {
        if (!AssetDatabase.IsValidFolder(PastaTiles))
        {
            AssetDatabase.CreateFolder(PastaPixelArt, "Tiles");
        }

        const string caminhoTile = "Assets/Sprites/PixelArt/Tiles/Tile_ColisaoAgua.asset";
        Sprite spSolido = AssetDatabase.LoadAssetAtPath<Sprite>($"{PastaPixelArt}/Tile_ColisaoSolida.png");
        if (spSolido == null)
        {
            spSolido = AssetDatabase.LoadAssetAtPath<Sprite>($"{PastaPixelArt}/Tile_Agua.png");
        }

        Tile tile = AssetDatabase.LoadAssetAtPath<Tile>(caminhoTile);
        if (tile == null)
        {
            tile = ScriptableObject.CreateInstance<Tile>();
            tile.sprite = spSolido;
            tile.color = Color.white;
            tile.colliderType = Tile.ColliderType.Grid;
            AssetDatabase.CreateAsset(tile, caminhoTile);
        }
        else
        {
            tile.sprite = spSolido;
            tile.color = Color.white;
            tile.colliderType = Tile.ColliderType.Grid;
            EditorUtility.SetDirty(tile);
        }
        AssetDatabase.SaveAssets();
        return tile;
    }

    public static void CorrigirColisaoAguaCenaAtual()
    {
        Tile tileCol = GarantirTileColisaoSolida();

        GameObject goChao = GameObject.Find("Tilemap_Chao");
        GameObject goCol = GameObject.Find("Tilemap_ColisaoAgua");
        if (goChao == null || goCol == null)
        {
            Debug.LogWarning("[ConstrutorIlhas] Tilemap_Chao ou Tilemap_ColisaoAgua não encontrado na cena.");
            return;
        }

        Tilemap tmChao = goChao.GetComponent<Tilemap>();
        Tilemap tmCol = goCol.GetComponent<Tilemap>();
        if (tmChao == null || tmCol == null) return;

        goCol.layer = 0;
        Physics2D.IgnoreLayerCollision(0, 0, false);

        GameObject player = GameObject.Find("Player");
        if (player != null)
        {
            Physics2D.IgnoreLayerCollision(player.layer, goCol.layer, false);
        }

        if (goCol.TryGetComponent<TilemapRenderer>(out var tmr))
        {
            tmr.enabled = false;
        }

        Rigidbody2D rb = goCol.GetComponent<Rigidbody2D>();
        if (rb == null) rb = goCol.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Static;
        rb.simulated = true;

        TilemapCollider2D tc = goCol.GetComponent<TilemapCollider2D>();
        if (tc == null) tc = goCol.AddComponent<TilemapCollider2D>();
        tc.enabled = true;
        tc.isTrigger = false;
        tc.compositeOperation = Collider2D.CompositeOperation.Merge;

        CompositeCollider2D cc = goCol.GetComponent<CompositeCollider2D>();
        if (cc == null) cc = goCol.AddComponent<CompositeCollider2D>();
        cc.enabled = true;
        cc.isTrigger = false;
        cc.geometryType = CompositeCollider2D.GeometryType.Polygons;
        cc.generationType = CompositeCollider2D.GenerationType.Synchronous;

        tmChao.CompressBounds();
        BoundsInt b = tmChao.cellBounds;

        tmCol.ClearAllTiles();
        for (int x = b.xMin - 6; x < b.xMax + 6; x++)
        {
            for (int y = b.yMin - 6; y < b.yMax + 6; y++)
            {
                Vector3Int pos = new Vector3Int(x, y, 0);
                if (!tmChao.HasTile(pos))
                {
                    tmCol.SetTile(pos, tileCol);
                }
            }
        }

        tmCol.CompressBounds();
        tmCol.RefreshAllTiles();
        tc.ProcessTilemapChanges();
        cc.GenerateGeometry();
        Physics2D.SyncTransforms();

        Debug.Log($"[ConstrutorIlhas] '{SceneManager.GetActiveScene().name}' Tilemap_ColisaoAgua -> shapeCount={cc.shapeCount}, pathCount={cc.pathCount}");
    }

    [MenuItem("Alquimista/Criar Prefabs Inimigos e Projeteis")]
    public static void CriarPrefabsSazonais()
    {
        AtualizarPrefabIngredienteRaiz();
        GarantirPrefabRecursoRaiz();
        AtualizarPrefabCanvasGameplay();

        GameObject projOsso = CriarOuAtualizarPrefabProjetil(
            "Assets/Prefabs/Projetil_Osso.prefab",
            "Projetil_Osso",
            $"{PastaPixelArt}/Projetil_Osso.png",
            1.0f,
            0.28f,
            6.2f,
            1,
            540f,
            new Color(0.95f, 0.92f, 0.85f, 1f)
        );

        GameObject projFogo = CriarOuAtualizarPrefabProjetil(
            "Assets/Prefabs/Projetil_BolaFogo.prefab",
            "Projetil_BolaFogo",
            $"{PastaPixelArt}/Projetil_BolaFogo.png",
            1.15f,
            0.30f,
            5.6f,
            2,
            0f,
            new Color(1f, 0.48f, 0.12f, 1f)
        );

        GameObject dropEssencia = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Ingrediente_Essencia.prefab");

        // 1. Escorpião Solar (Verão — InvestidaDash)
        CriarOuAtualizarPrefabInimigo(
            "Assets/Prefabs/Inimigo_EscorpiaoSolar.prefab",
            "Inimigo_EscorpiaoSolar",
            $"{PastaPixelArt}/Inimigo_Escorpiao.png",
            1.15f,
            ComportamentoInimigo.InvestidaDash,
            4, 2.4f, 1, 6.5f,
            null, 5.0f, 2.2f, 9.5f, 0.5f, 0.35f,
            0.6f, 2.5f, 6,
            dropEssencia, 1
        );

        // 2. Esqueleto Arqueiro (Outono / Vulcão — ArqueiroProjetil)
        CriarOuAtualizarPrefabInimigo(
            "Assets/Prefabs/Inimigo_EsqueletoArqueiro.prefab",
            "Inimigo_EsqueletoArqueiro",
            $"{PastaPixelArt}/Inimigo_Esqueleto.png",
            1.15f,
            ComportamentoInimigo.ArqueiroProjetil,
            4, 2.0f, 1, 7.5f,
            projOsso, 5.5f, 2.0f, 9.5f, 0.3f, 0.35f,
            0.6f, 2.5f, 6,
            dropEssencia, 1
        );

        // 3. Espectro de Gelo (Inverno — EspectroGelo)
        CriarOuAtualizarPrefabInimigo(
            "Assets/Prefabs/Inimigo_EspectroGelo.prefab",
            "Inimigo_EspectroGelo",
            $"{PastaPixelArt}/Inimigo_Espectro.png",
            1.15f,
            ComportamentoInimigo.EspectroGelo,
            4, 2.45f, 1, 6.8f,
            null, 5.0f, 2.2f, 9.5f, 0.5f, 0.35f,
            0.6f, 2.5f, 6,
            dropEssencia, 1
        );

        // 4. Golem de Magma Chefe (Ilha 5 — ChefeMagma)
        CriarOuAtualizarPrefabInimigo(
            "Assets/Prefabs/Inimigo_GolemMagma_Chefe.prefab",
            "Inimigo_GolemMagma_Chefe",
            $"{PastaPixelArt}/Inimigo_GolemMagma.png",
            1.6f,
            ComportamentoInimigo.ChefeMagma,
            15, 1.65f, 2, 8.5f,
            projFogo, 8.5f, 3.2f, 9.5f, 0.7f, 0.35f,
            0.6f, 2.5f, 6,
            dropEssencia, 3
        );

        CriarOuAtualizarPrefabPonteQuebrada();
        CriarOuAtualizarPrefabGeiserLava();

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[ConstrutorIlhas] Prefabs sazonais (projéteis, inimigos, Ponte_Quebrada e Geiser_Lava) atualizados!");
    }

    private static void CriarOuAtualizarPrefabPonteQuebrada()
    {
        const string path = "Assets/Prefabs/Ponte_Quebrada.prefab";
        Sprite spQueb = AssetDatabase.LoadAssetAtPath<Sprite>($"{PastaPixelArt}/Tile_PonteQuebrada.png");
        Sprite spCons = AssetDatabase.LoadAssetAtPath<Sprite>($"{PastaPixelArt}/Tile_PonteMadeira.png");
        TileBase tileCons = AssetDatabase.LoadAssetAtPath<TileBase>($"{PastaTiles}/Tile_PonteMadeira.asset");

        GameObject root = new GameObject("Ponte_Quebrada");
        root.layer = 0;

        BoxCollider2D blocker = root.AddComponent<BoxCollider2D>();
        blocker.isTrigger = false;
        blocker.size = new Vector2(4.0f, 2.0f);

        BoxCollider2D trigger = root.AddComponent<BoxCollider2D>();
        trigger.isTrigger = true;
        trigger.size = new Vector2(5.8f, 3.2f);

        var renderizadores = new SpriteRenderer[8];
        int idx = 0;
        for (int dx = 0; dx < 4; dx++)
        {
            for (int dy = 0; dy < 2; dy++)
            {
                GameObject tileGo = new GameObject($"Visual_{dx}_{dy}");
                tileGo.transform.SetParent(root.transform, false);
                tileGo.transform.localPosition = new Vector3(-1.5f + dx, -0.5f + dy, 0f);
                SpriteRenderer sr = tileGo.AddComponent<SpriteRenderer>();
                sr.sprite = spQueb;
                sr.sortingLayerName = "Default";
                sr.sortingOrder = -9;
                renderizadores[idx++] = sr;
            }
        }

        PonteQuebrada pq = root.AddComponent<PonteQuebrada>();
        SerializedObject so = new SerializedObject(pq);
        so.FindProperty("_custoMadeira").intValue = 3;
        so.FindProperty("_custoPedra").intValue = 2;
        if (spQueb != null) so.FindProperty("_spriteQuebrada").objectReferenceValue = spQueb;
        if (spCons != null) so.FindProperty("_spriteConsertada").objectReferenceValue = spCons;
        so.FindProperty("_bloqueadorFisico").objectReferenceValue = blocker;
        so.FindProperty("_triggerInteracao").objectReferenceValue = trigger;
        if (tileCons != null) so.FindProperty("_tileConsertada").objectReferenceValue = tileCons;

        SerializedProperty arr = so.FindProperty("_renderizadoresVisual");
        arr.arraySize = renderizadores.Length;
        for (int i = 0; i < renderizadores.Length; i++)
        {
            arr.GetArrayElementAtIndex(i).objectReferenceValue = renderizadores[i];
        }
        so.ApplyModifiedPropertiesWithoutUndo();

        PrefabUtility.SaveAsPrefabAsset(root, path);
        Object.DestroyImmediate(root);
    }

    private static void CriarOuAtualizarPrefabGeiserLava()
    {
        const string path = "Assets/Prefabs/Geiser_Lava.prefab";
        Sprite spInat = AssetDatabase.LoadAssetAtPath<Sprite>($"{PastaPixelArt}/Geiser_Inativo.png");
        Sprite spAvis = AssetDatabase.LoadAssetAtPath<Sprite>($"{PastaPixelArt}/Geiser_Aviso.png");
        Sprite spErup = AssetDatabase.LoadAssetAtPath<Sprite>($"{PastaPixelArt}/Geiser_Erupcao.png");

        GameObject root = new GameObject("Geiser_Lava");
        root.layer = 0;
        root.transform.localScale = new Vector3(1.25f, 1.25f, 1f);

        SpriteRenderer sr = root.AddComponent<SpriteRenderer>();
        sr.sprite = spInat;
        sr.color = Color.white;
        sr.sortingLayerName = "Default";
        sr.sortingOrder = -6;

        GeiserLava gl = root.AddComponent<GeiserLava>();
        SerializedObject so = new SerializedObject(gl);
        if (spInat != null) so.FindProperty("_spriteInativo").objectReferenceValue = spInat;
        if (spAvis != null) so.FindProperty("_spriteAviso").objectReferenceValue = spAvis;
        if (spErup != null) so.FindProperty("_spriteErupcao").objectReferenceValue = spErup;
        so.FindProperty("_duracaoInativo").floatValue = 4.5f;
        so.FindProperty("_duracaoAviso").floatValue = 1.6f;
        so.FindProperty("_duracaoErupcao").floatValue = 1.2f;
        so.FindProperty("_raioDano").floatValue = 0.85f;
        so.FindProperty("_dano").intValue = 1;
        so.ApplyModifiedPropertiesWithoutUndo();

        PrefabUtility.SaveAsPrefabAsset(root, path);
        Object.DestroyImmediate(root);
    }

    private static GameObject CriarOuAtualizarPrefabProjetil(
        string caminhoPrefab,
        string nomeObjeto,
        string caminhoSprite,
        float escala,
        float raioCollider,
        float velocidade,
        int dano,
        float velocidadeRotacao,
        Color corParticula)
    {
        Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(caminhoSprite);
        GameObject root = new GameObject(nomeObjeto);
        root.layer = 0;
        root.transform.localScale = new Vector3(escala, escala, 1f);

        SpriteRenderer sr = root.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.color = Color.white;
        sr.sortingLayerName = "Default";
        sr.sortingOrder = 5500;

        CircleCollider2D col = root.AddComponent<CircleCollider2D>();
        col.isTrigger = true;
        col.radius = raioCollider;

        ProjetilInimigo proj = root.AddComponent<ProjetilInimigo>();
        SerializedObject so = new SerializedObject(proj);
        so.FindProperty("_velocidade").floatValue = velocidade;
        so.FindProperty("_dano").intValue = dano;
        so.FindProperty("_tempoVida").floatValue = 3f;
        so.FindProperty("_velocidadeRotacao").floatValue = velocidadeRotacao;
        so.FindProperty("_corParticula").colorValue = corParticula;
        so.FindProperty("_destruirEmObstaculo").boolValue = true;
        so.ApplyModifiedPropertiesWithoutUndo();

        GameObject salvo = PrefabUtility.SaveAsPrefabAsset(root, caminhoPrefab);
        Object.DestroyImmediate(root);
        return salvo;
    }

    private static GameObject CriarOuAtualizarPrefabInimigo(
        string caminhoPrefab,
        string nomeObjeto,
        string caminhoSprite,
        float escala,
        ComportamentoInimigo comportamento,
        int vidaMaxima,
        float velocidade,
        int dano,
        float raioDeteccao,
        GameObject prefabProjetil,
        float distanciaEspecial,
        float cooldownEspecial,
        float velocidadeDash,
        float duracaoTelegraph,
        float duracaoDash,
        float multiplicadorLentidao,
        float duracaoLentidao,
        int quantidadeProjeteisRadial,
        GameObject prefabDrop,
        int quantidadeDrop)
    {
        const string baseSlimePath = "Assets/Prefabs/Inimigo_SlimeElemental.prefab";
        if (AssetDatabase.LoadAssetAtPath<GameObject>(caminhoPrefab) == null)
        {
            AssetDatabase.CopyAsset(baseSlimePath, caminhoPrefab);
            AssetDatabase.Refresh();
        }

        Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(caminhoSprite);
        GameObject root = PrefabUtility.LoadPrefabContents(caminhoPrefab);
        root.name = nomeObjeto;
        root.transform.localScale = new Vector3(escala, escala, 1f);

        SpriteRenderer sr = root.GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            sr.sprite = sprite;
            sr.color = Color.white;
            sr.sortingLayerName = "Default";
        }

        InimigoElemental ie = root.GetComponent<InimigoElemental>();
        if (ie != null)
        {
            SerializedObject so = new SerializedObject(ie);
            so.FindProperty("_vidaMaxima").intValue = vidaMaxima;
            so.FindProperty("_velocidade").floatValue = velocidade;
            so.FindProperty("_dano").intValue = dano;
            so.FindProperty("_raioDeteccao").floatValue = raioDeteccao;
            so.FindProperty("_prefabDrop").objectReferenceValue = prefabDrop;
            so.FindProperty("_quantidadeDrop").intValue = quantidadeDrop;

            so.FindProperty("_comportamento").enumValueIndex = (int)comportamento;
            so.FindProperty("_prefabProjetil").objectReferenceValue = prefabProjetil;
            so.FindProperty("_distanciaAtaqueEspecial").floatValue = distanciaEspecial;
            so.FindProperty("_cooldownEspecial").floatValue = cooldownEspecial;
            so.FindProperty("_velocidadeDash").floatValue = velocidadeDash;
            so.FindProperty("_duracaoTelegraph").floatValue = duracaoTelegraph;
            so.FindProperty("_duracaoDash").floatValue = duracaoDash;
            so.FindProperty("_multiplicadorLentidao").floatValue = multiplicadorLentidao;
            so.FindProperty("_duracaoLentidao").floatValue = duracaoLentidao;
            so.FindProperty("_quantidadeProjeteisRadial").intValue = quantidadeProjeteisRadial;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        OrdenacaoProfundidade op = root.GetComponent<OrdenacaoProfundidade>();
        if (op == null) op = root.AddComponent<OrdenacaoProfundidade>();
        SerializedObject soOp = new SerializedObject(op);
        soOp.FindProperty("_objetoEstatico").boolValue = false;
        soOp.ApplyModifiedPropertiesWithoutUndo();

        AnimacaoProcedural2D anim = root.GetComponent<AnimacaoProcedural2D>();
        if (anim == null) anim = root.AddComponent<AnimacaoProcedural2D>();

        Transform sombra = root.transform.Find("Sombra");
        if (sombra != null)
        {
            sombra.localPosition = new Vector3(0f, -0.42f, 0f);
            sombra.localScale = new Vector3(1.1f, 0.72f, 1f);
        }

        PrefabUtility.SaveAsPrefabAsset(root, caminhoPrefab);
        PrefabUtility.UnloadPrefabContents(root);
        return AssetDatabase.LoadAssetAtPath<GameObject>(caminhoPrefab);
    }
}
