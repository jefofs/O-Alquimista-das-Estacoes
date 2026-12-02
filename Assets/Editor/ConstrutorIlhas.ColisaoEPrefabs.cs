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

        Physics2D.SyncTransforms();

        var areasPonteQuebrada = new System.Collections.Generic.List<Bounds>();
        foreach (PonteQuebrada pq in Object.FindObjectsByType<PonteQuebrada>())
        {
            if (pq == null) continue;
            foreach (BoxCollider2D bc in pq.GetComponents<BoxCollider2D>())
            {
                if (bc != null && !bc.isTrigger)
                {
                    Vector3 centroMundo = pq.transform.TransformPoint(bc.offset);
                    Vector3 escala = pq.transform.lossyScale;
                    Vector3 tamMundo = new Vector3(
                        Mathf.Abs(bc.size.x * escala.x),
                        Mathf.Abs(bc.size.y * escala.y),
                        1f
                    );
                    Bounds bb = new Bounds(centroMundo, tamMundo);
                    bb.Expand(-0.08f);
                    areasPonteQuebrada.Add(bb);
                }
            }
        }

        tmCol.ClearAllTiles();
        for (int x = b.xMin - 6; x < b.xMax + 6; x++)
        {
            for (int y = b.yMin - 6; y < b.yMax + 6; y++)
            {
                Vector3Int pos = new Vector3Int(x, y, 0);
                if (!tmChao.HasTile(pos))
                {
                    Vector3 centro = tmChao.GetCellCenterWorld(pos);
                    centro.z = 0f;
                    bool dentroPonteQuebrada = false;
                    for (int p = 0; p < areasPonteQuebrada.Count; p++)
                    {
                        Bounds bb = areasPonteQuebrada[p];
                        if (centro.x >= bb.min.x && centro.x <= bb.max.x &&
                            centro.y >= bb.min.y && centro.y <= bb.max.y)
                        {
                            dentroPonteQuebrada = true;
                            break;
                        }
                    }

                    if (!dentroPonteQuebrada)
                    {
                        tmCol.SetTile(pos, tileCol);
                    }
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
            $"{PastaPixelArt}/Escorpiao_0.png",
            1.15f,
            ComportamentoInimigo.InvestidaDash,
            4, 2.4f, 1, 6.5f,
            null, 5.0f, 2.2f, 9.5f, 0.5f, 0.35f,
            0.6f, 2.5f, 6,
            dropEssencia, 1
        );

        // 2. Esqueleto Arqueiro (Outono — ArqueiroProjetil)
        CriarOuAtualizarPrefabInimigo(
            "Assets/Prefabs/Inimigo_EsqueletoArqueiro.prefab",
            "Inimigo_EsqueletoArqueiro",
            $"{PastaPixelArt}/Esqueleto_Outono_0.png",
            1.15f,
            ComportamentoInimigo.ArqueiroProjetil,
            4, 2.0f, 1, 7.5f,
            projOsso, 5.5f, 2.0f, 9.5f, 0.3f, 0.35f,
            0.6f, 2.5f, 6,
            dropEssencia, 1
        );

        // 3. Esqueleto de Fogo (Vulcão — ArqueiroProjetil com Bola de Fogo)
        CriarOuAtualizarPrefabInimigo(
            "Assets/Prefabs/Inimigo_EsqueletoFogo.prefab",
            "Inimigo_EsqueletoFogo",
            $"{PastaPixelArt}/Esqueleto_Fogo_0.png",
            1.15f,
            ComportamentoInimigo.ArqueiroProjetil,
            5, 2.15f, 2, 7.8f,
            projFogo, 5.8f, 2.1f, 9.5f, 0.35f, 0.35f,
            0.6f, 2.5f, 6,
            dropEssencia, 1
        );

        // 4. Espectro de Gelo (Inverno — EspectroGelo)
        CriarOuAtualizarPrefabInimigo(
            "Assets/Prefabs/Inimigo_EspectroGelo.prefab",
            "Inimigo_EspectroGelo",
            $"{PastaPixelArt}/Espectro_0.png",
            1.15f,
            ComportamentoInimigo.EspectroGelo,
            4, 2.45f, 1, 6.8f,
            null, 5.0f, 2.2f, 9.5f, 0.5f, 0.35f,
            0.6f, 2.5f, 6,
            dropEssencia, 1
        );

        // 5. Golem de Magma Chefe (Ilha 5 — ChefeMagma)
        CriarOuAtualizarPrefabInimigo(
            "Assets/Prefabs/Inimigo_GolemMagma_Chefe.prefab",
            "Inimigo_GolemMagma_Chefe",
            $"{PastaPixelArt}/GolemMagma_0.png",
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
        Sprite spPontaEsq = AssetDatabase.LoadAssetAtPath<Sprite>($"{PastaPixelArt}/PonteQuebrada_PontaEsq.png");
        Sprite spPontaDir = AssetDatabase.LoadAssetAtPath<Sprite>($"{PastaPixelArt}/PonteQuebrada_PontaDir.png");
        Sprite spCons = AssetDatabase.LoadAssetAtPath<Sprite>($"{PastaPixelArt}/Tile_PonteMadeira_H.png");
        TileBase tileCons = AssetDatabase.LoadAssetAtPath<TileBase>($"{PastaTiles}/Tile_PonteMadeira_H.asset");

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
        so.FindProperty("_orientacao").enumValueIndex = (int)OrientacaoPonte.Horizontal;
        so.FindProperty("_custoMadeira").intValue = 3;
        so.FindProperty("_custoPedra").intValue = 2;
        if (spQueb != null) so.FindProperty("_spriteQuebrada").objectReferenceValue = spQueb;
        if (spPontaEsq != null) so.FindProperty("_spritePontaInicio").objectReferenceValue = spPontaEsq;
        if (spPontaDir != null) so.FindProperty("_spritePontaFim").objectReferenceValue = spPontaDir;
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

        pq.AplicarVisualAtual();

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

        AlinharSombraAoSprite(root);

        PrefabUtility.SaveAsPrefabAsset(root, caminhoPrefab);
        PrefabUtility.UnloadPrefabContents(root);
        return AssetDatabase.LoadAssetAtPath<GameObject>(caminhoPrefab);
    }

    public static void AlinharSombraAoSprite(GameObject obj)
    {
        if (obj == null) return;
        SpriteRenderer sr = obj.GetComponent<SpriteRenderer>();
        if (sr == null || sr.sprite == null) return;

        Bounds b = sr.sprite.bounds;
        Transform sombra = obj.transform.Find("Sombra");
        Sprite spSombra = AssetDatabase.LoadAssetAtPath<Sprite>($"{PastaPixelArt}/Sombra_Oval.png");
        SpriteRenderer ssr;
        if (sombra == null)
        {
            GameObject goSombra = new GameObject("Sombra");
            goSombra.transform.SetParent(obj.transform, false);
            sombra = goSombra.transform;
            ssr = goSombra.AddComponent<SpriteRenderer>();
            if (spSombra != null) ssr.sprite = spSombra;
            ssr.color = new Color(0f, 0f, 0f, 0.42f);
            ssr.sortingLayerName = sr.sortingLayerName;
            ssr.sortingOrder = -5;
        }
        else
        {
            ssr = sombra.GetComponent<SpriteRenderer>();
            if (ssr != null)
            {
                if (ssr.sprite == null && spSombra != null) ssr.sprite = spSombra;
                ssr.color = new Color(0f, 0f, 0f, 0.42f);
                ssr.sortingLayerName = sr.sortingLayerName;
                ssr.sortingOrder = -5;
            }
        }

        float sombraW = (ssr != null && ssr.sprite != null && ssr.sprite.bounds.size.x > 0.01f)
            ? ssr.sprite.bounds.size.x
            : 1f;
        float larguraAlvo = Mathf.Max(0.38f, b.size.x * 0.78f);

        sombra.localPosition = new Vector3(0f, b.min.y + b.size.y * 0.04f, 0f);
        sombra.localScale = new Vector3(larguraAlvo / sombraW, (larguraAlvo * 0.52f) / sombraW, 1f);
    }

    [MenuItem("Alquimista/Atualizar Prefabs Animados e Sombras")]
    public static void AtualizarTodosPrefabsESombras()
    {
        CriarPrefabsSazonais();

        // Player
        AplicarAnimadorNoPrefab(
            "Assets/Prefabs/Player.prefab",
            ModoAnimador2D.Caminhada,
            new[] { "Alquimista_Idle_0", "Alquimista_Idle_1" },
            new[] { "Alquimista_Walk_0", "Alquimista_Walk_1", "Alquimista_Walk_2", "Alquimista_Walk_3" },
            null,
            new Color(0.84f, 0.78f, 0.66f, 0.75f),
            4.0f, 3.2f, 8.5f, 4.5f, 0.24f, true
        );

        // Slime
        AplicarAnimadorNoPrefab(
            "Assets/Prefabs/Inimigo_SlimeElemental.prefab",
            ModoAnimador2D.PuloSlime,
            new[] { "Slime_0" },
            new[] { "Slime_0", "Slime_1", "Slime_2" },
            null,
            new Color(1f, 0.62f, 0.32f, 0.75f),
            0f, 3.0f, 6.5f, 2.2f, 0.35f, false
        );

        // Escorpião Solar
        AplicarAnimadorNoPrefab(
            "Assets/Prefabs/Inimigo_EscorpiaoSolar.prefab",
            ModoAnimador2D.Caminhada,
            new[] { "Escorpiao_0" },
            new[] { "Escorpiao_0", "Escorpiao_1", "Escorpiao_2" },
            "Escorpiao_Dash",
            new Color(0.95f, 0.82f, 0.54f, 0.75f),
            4.5f, 3.0f, 9.0f, 2.4f, 0.26f, false
        );

        // Esqueleto Arqueiro Outono
        AplicarAnimadorNoPrefab(
            "Assets/Prefabs/Inimigo_EsqueletoArqueiro.prefab",
            ModoAnimador2D.Caminhada,
            new[] { "Esqueleto_Outono_0" },
            new[] { "Esqueleto_Outono_0", "Esqueleto_Outono_1", "Esqueleto_Outono_2" },
            null,
            new Color(0.85f, 0.70f, 0.45f, 0.70f),
            4.2f, 3.0f, 7.5f, 2.0f, 0.32f, false
        );

        // Esqueleto de Fogo Vulcão
        AplicarAnimadorNoPrefab(
            "Assets/Prefabs/Inimigo_EsqueletoFogo.prefab",
            ModoAnimador2D.Caminhada,
            new[] { "Esqueleto_Fogo_0" },
            new[] { "Esqueleto_Fogo_0", "Esqueleto_Fogo_1", "Esqueleto_Fogo_2" },
            null,
            new Color(1f, 0.52f, 0.16f, 0.85f),
            4.2f, 3.0f, 7.8f, 2.15f, 0.30f, false
        );

        // Espectro de Gelo
        AplicarAnimadorNoPrefab(
            "Assets/Prefabs/Inimigo_EspectroGelo.prefab",
            ModoAnimador2D.Levitacao,
            new[] { "Espectro_0", "Espectro_1", "Espectro_2" },
            new[] { "Espectro_0", "Espectro_1", "Espectro_2" },
            null,
            new Color(0.68f, 0.94f, 1f, 0.80f),
            2.5f, 4.5f, 6.0f, 2.45f, 0.34f, false
        );

        // Golem de Magma Chefe
        AplicarAnimadorNoPrefab(
            "Assets/Prefabs/Inimigo_GolemMagma_Chefe.prefab",
            ModoAnimador2D.Caminhada,
            new[] { "GolemMagma_0" },
            new[] { "GolemMagma_0", "GolemMagma_1", "GolemMagma_2" },
            null,
            new Color(1f, 0.46f, 0.14f, 0.85f),
            3.0f, 2.5f, 5.5f, 1.65f, 0.36f, false
        );

        // Alinhar sombras nos prefabs de recursos
        string[] prefabsRecursos = {
            "Assets/Prefabs/Recurso_Arvore.prefab",
            "Assets/Prefabs/Recurso_Rocha.prefab",
            "Assets/Prefabs/Recurso_VeioCristal.prefab",
            "Assets/Prefabs/Recurso_Raiz.prefab",
            "Assets/Prefabs/Arbusto_Frutas.prefab"
        };
        foreach (string pr in prefabsRecursos)
        {
            if (AssetDatabase.LoadAssetAtPath<GameObject>(pr) == null) continue;
            GameObject root = PrefabUtility.LoadPrefabContents(pr);
            AlinharSombraAoSprite(root);
            PrefabUtility.SaveAsPrefabAsset(root, pr);
            PrefabUtility.UnloadPrefabContents(root);
        }

        // Alinhar sombras nas instâncias das 5 cenas
        for (int i = 0; i < CenasCincoIlhas.Length; i++)
        {
            string caminho = CenasCincoIlhas[i];
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(caminho) == null) continue;
            Scene cena = EditorSceneManager.OpenScene(caminho, OpenSceneMode.Single);
            foreach (var rm in Object.FindObjectsByType<RecursoMineravel>()) AlinharSombraAoSprite(rm.gameObject);
            foreach (var ab in Object.FindObjectsByType<ArbustoFrutas>()) AlinharSombraAoSprite(ab.gameObject);
            foreach (var ie in Object.FindObjectsByType<InimigoElemental>()) AlinharSombraAoSprite(ie.gameObject);
            foreach (var fe in Object.FindObjectsByType<FendaElemental>()) AlinharSombraAoSprite(fe.gameObject);
            var cald = Object.FindAnyObjectByType<Caldeirao>();
            if (cald != null) AlinharSombraAoSprite(cald.gameObject);
            var banc = Object.FindAnyObjectByType<BancadaCraft>();
            if (banc != null) AlinharSombraAoSprite(banc.gameObject);
            var pm = Object.FindAnyObjectByType<PlayerMovement>();
            if (pm != null) AlinharSombraAoSprite(pm.gameObject);
            EditorSceneManager.MarkSceneDirty(cena);
            EditorSceneManager.SaveScene(cena);
        }

        EditorSceneManager.OpenScene(CenaIlha1, OpenSceneMode.Single);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[ConstrutorIlhas] Todos os prefabs animados, AnimadorSprite2D e sombras alinhadas com sucesso!");
    }

    private static void AplicarAnimadorNoPrefab(
        string caminhoPrefab,
        ModoAnimador2D modo,
        string[] nomesIdle,
        string[] nomesMov,
        string nomeAcao,
        Color corParticulaPasso,
        float anguloBalanco,
        float fpsIdle,
        float fpsMov,
        float velRef,
        float intervaloParticula,
        bool atualizarPlayerMovement)
    {
        if (AssetDatabase.LoadAssetAtPath<GameObject>(caminhoPrefab) == null) return;

        GameObject root = PrefabUtility.LoadPrefabContents(caminhoPrefab);

        AnimacaoProcedural2D proc = root.GetComponent<AnimacaoProcedural2D>();
        if (proc != null) Object.DestroyImmediate(proc);

        SpriteRenderer sr = root.GetComponent<SpriteRenderer>();
        Sprite[] framesIdle = CarregarSprites(nomesIdle);
        Sprite[] framesMov = CarregarSprites(nomesMov);
        Sprite frameAcao = !string.IsNullOrEmpty(nomeAcao) ? AssetDatabase.LoadAssetAtPath<Sprite>($"{PastaPixelArt}/{nomeAcao}.png") : null;

        if (sr != null && framesIdle.Length > 0 && framesIdle[0] != null)
        {
            sr.sprite = framesIdle[0];
        }

        AlinharSombraAoSprite(root);

        AnimadorSprite2D anim = root.GetComponent<AnimadorSprite2D>();
        if (anim == null) anim = root.AddComponent<AnimadorSprite2D>();

        SerializedObject so = new SerializedObject(anim);
        so.FindProperty("_modo").enumValueIndex = (int)modo;
        PreencherArraySprites(so.FindProperty("_framesIdle"), framesIdle);
        PreencherArraySprites(so.FindProperty("_framesMovimento"), framesMov);
        so.FindProperty("_frameAcao").objectReferenceValue = frameAcao;
        so.FindProperty("_fpsIdle").floatValue = fpsIdle;
        so.FindProperty("_fpsMovimentoBase").floatValue = fpsMov;
        so.FindProperty("_velocidadeReferencia").floatValue = velRef;
        so.FindProperty("_anguloBalanco").floatValue = anguloBalanco;
        so.FindProperty("_sombra").objectReferenceValue = root.transform.Find("Sombra");
        so.FindProperty("_emitirParticulasPasso").boolValue = true;
        so.FindProperty("_corParticulaPasso").colorValue = corParticulaPasso;
        so.FindProperty("_intervaloParticulaPasso").floatValue = intervaloParticula;
        so.ApplyModifiedPropertiesWithoutUndo();

        if (atualizarPlayerMovement)
        {
            PlayerMovement pm = root.GetComponent<PlayerMovement>();
            if (pm != null && framesIdle.Length > 0 && framesMov.Length >= 3)
            {
                SerializedObject soPm = new SerializedObject(pm);
                soPm.FindProperty("_spriteIdle").objectReferenceValue = framesIdle[0];
                soPm.FindProperty("_spriteWalk1").objectReferenceValue = framesMov[0];
                soPm.FindProperty("_spriteWalk2").objectReferenceValue = framesMov[2];
                soPm.ApplyModifiedPropertiesWithoutUndo();
            }
        }

        PrefabUtility.SaveAsPrefabAsset(root, caminhoPrefab);
        PrefabUtility.UnloadPrefabContents(root);
    }

    private static Sprite[] CarregarSprites(string[] nomes)
    {
        if (nomes == null) return new Sprite[0];
        var res = new Sprite[nomes.Length];
        for (int i = 0; i < nomes.Length; i++)
        {
            res[i] = AssetDatabase.LoadAssetAtPath<Sprite>($"{PastaPixelArt}/{nomes[i]}.png");
        }
        return res;
    }

    private static void PreencherArraySprites(SerializedProperty prop, Sprite[] sprites)
    {
        prop.arraySize = sprites.Length;
        for (int i = 0; i < sprites.Length; i++)
        {
            prop.GetArrayElementAtIndex(i).objectReferenceValue = sprites[i];
        }
    }
}
