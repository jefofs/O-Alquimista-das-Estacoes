using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class GeradorUIEstacoes
{
    private const string PastaUI = "Assets/Sprites/UI";
    private const string PastaPixelArt = "Assets/Sprites/PixelArt";
    private const string PastaSprites = "Assets/Sprites";

    private static readonly Color32 ContornoEscuro = new Color32(26, 21, 38, 255);
    private static readonly Color32 BordaDourada = new Color32(218, 174, 86, 255);

    private struct PaletaFaixa
    {
        public Color32 AguaBase;
        public Color32 AguaOnda;
        public Color32 SoloBase;
        public Color32 SoloClaro;
        public Color32 SoloEscuro;
        public Color32 BordaCosta;
        public Color32 PenhascoClaro;
        public Color32 PenhascoEscuro;
        public Color32 CaminhoBase;
        public Color32 CaminhoDetalhe;
    }

    [MenuItem("Alquimista/Estilizar Menu e VitoriaFinal")]
    public static void AplicarVisualCompleto()
    {
        if (!AssetDatabase.IsValidFolder(PastaUI))
        {
            AssetDatabase.CreateFolder("Assets/Sprites", "UI");
        }

        GerarFaixasEstacoes();
        AssetDatabase.Refresh();

        EstilizarCenaMenu();
        EstilizarCenaVitoriaFinal();

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        EditorSceneManager.OpenScene("Assets/Scenes/Ilha_01_Primavera.unity", OpenSceneMode.Single);
        Debug.Log("[GeradorUIEstacoes] Menu, PainelControles e VitoriaFinal estilizados com o padrão pixel art de gameplay!");
    }

    private static void GerarFaixasEstacoes()
    {
        // 1. Primavera
        SalvarFaixaEstacao("UI_MenuFaixa_Primavera.png", 101, new PaletaFaixa
        {
            AguaBase = new Color32(34, 152, 206, 255),
            AguaOnda = new Color32(94, 198, 236, 255),
            SoloBase = new Color32(76, 168, 66, 255),
            SoloClaro = new Color32(102, 194, 84, 255),
            SoloEscuro = new Color32(58, 138, 52, 255),
            BordaCosta = new Color32(118, 204, 92, 255),
            PenhascoClaro = new Color32(154, 102, 56, 255),
            PenhascoEscuro = new Color32(106, 68, 36, 255),
            CaminhoBase = new Color32(194, 154, 98, 255),
            CaminhoDetalhe = new Color32(168, 128, 76, 255)
        });

        // 2. Verao (predominancia de areia dourada + pequeno oasis verde tropical)
        SalvarFaixaEstacao("UI_MenuFaixa_Verao.png", 202, new PaletaFaixa
        {
            AguaBase = new Color32(42, 179, 214, 255),
            AguaOnda = new Color32(126, 224, 246, 255),
            SoloBase = new Color32(238, 206, 126, 255),
            SoloClaro = new Color32(249, 224, 154, 255),
            SoloEscuro = new Color32(216, 180, 102, 255),
            BordaCosta = new Color32(246, 220, 148, 255),
            PenhascoClaro = new Color32(198, 152, 84, 255),
            PenhascoEscuro = new Color32(146, 104, 54, 255),
            CaminhoBase = new Color32(212, 170, 96, 255),
            CaminhoDetalhe = new Color32(194, 150, 82, 255)
        }, ehPraiaVerao: true);

        // 3. Outono
        SalvarFaixaEstacao("UI_MenuFaixa_Outono.png", 303, new PaletaFaixa
        {
            AguaBase = new Color32(54, 138, 162, 255),
            AguaOnda = new Color32(102, 178, 198, 255),
            SoloBase = new Color32(196, 134, 48, 255),
            SoloClaro = new Color32(218, 154, 62, 255),
            SoloEscuro = new Color32(168, 108, 36, 255),
            BordaCosta = new Color32(226, 168, 74, 255),
            PenhascoClaro = new Color32(146, 88, 48, 255),
            PenhascoEscuro = new Color32(102, 58, 32, 255),
            CaminhoBase = new Color32(174, 132, 86, 255),
            CaminhoDetalhe = new Color32(148, 106, 66, 255)
        });

        // 4. Inverno
        SalvarFaixaEstacao("UI_MenuFaixa_Inverno.png", 404, new PaletaFaixa
        {
            AguaBase = new Color32(46, 112, 164, 255),
            AguaOnda = new Color32(114, 180, 224, 255),
            SoloBase = new Color32(228, 240, 250, 255),
            SoloClaro = new Color32(246, 252, 255, 255),
            SoloEscuro = new Color32(188, 214, 236, 255),
            BordaCosta = new Color32(164, 214, 242, 255),
            PenhascoClaro = new Color32(118, 146, 178, 255),
            PenhascoEscuro = new Color32(82, 106, 136, 255),
            CaminhoBase = new Color32(196, 212, 228, 255),
            CaminhoDetalhe = new Color32(172, 190, 210, 255)
        });
    }

    private static void SalvarFaixaEstacao(string nomeArquivo, int seed, PaletaFaixa p, bool ehPraiaVerao = false)
    {
        const int w = 80;
        const int h = 180;
        var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        var pixels = new Color32[w * h];
        var rng = new System.Random(seed);

        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                float perfilCosta = 24f + Mathf.Sin(x * 0.14f + seed) * 2.4f;
                float perfilTopo = 146f + Mathf.Cos(x * 0.12f + seed) * 3.0f;
                int yCliTop = Mathf.RoundToInt(perfilCosta);
                int yCliBot = yCliTop - 10;
                int yIslTop = Mathf.RoundToInt(perfilTopo);

                Color32 cor;
                if (x == 0 || x == w - 1)
                {
                    cor = ContornoEscuro;
                }
                else if (y < yCliBot || y > yIslTop + 2)
                {
                    cor = p.AguaBase;
                    if (((x + (y * 3)) % 13 == 0 || (x * 5 + y) % 19 == 0) && (y % 4 == 0))
                    {
                        cor = p.AguaOnda;
                    }
                    // Espuma leve perto do topo/penhasco
                    if (Mathf.Abs(y - (yCliBot - 1)) <= 1 || Mathf.Abs(y - (yIslTop + 3)) <= 1)
                    {
                        if ((x + y) % 3 != 0) cor = p.AguaOnda;
                    }
                }
                else if (y >= yCliBot && y < yCliTop)
                {
                    cor = (y == yCliBot || y == yCliTop - 1) ? ContornoEscuro :
                          (y >= yCliTop - 4 ? p.PenhascoClaro : p.PenhascoEscuro);
                    if (y > yCliBot + 1 && y < yCliTop - 1 && (x + y * 2) % 7 == 0)
                    {
                        cor = p.PenhascoEscuro;
                    }
                }
                else
                {
                    // Solo principal da ilha
                    float caminhoCentroX = w * 0.5f + Mathf.Sin(y * 0.06f + seed) * 11f;
                    bool ehCaminho = Mathf.Abs(x - caminhoCentroX) <= 6.5f;
                    bool ehCosta = y <= yCliTop + 3 || y >= yIslTop - 3 || x <= 4 || x >= w - 5;

                    if (y >= yIslTop)
                    {
                        cor = ContornoEscuro;
                    }
                    else if (ehCosta)
                    {
                        cor = p.BordaCosta;
                    }
                    else if (ehPraiaVerao)
                    {
                        float dx = (x - 23f) / 19f;
                        float dy = (y - 98f) / 23f;
                        float normDist = Mathf.Sqrt(dx * dx + dy * dy);
                        float ang = Mathf.Atan2(dy, dx);
                        float lim = 1f + 0.14f * Mathf.Sin(ang * 4f + 0.6f);
                        bool ehOasisGrama = normDist <= lim && y >= yCliTop + 18 && x >= 7;

                        if (ehOasisGrama)
                        {
                            int rG = rng.Next(10);
                            cor = rG == 0 ? new Color32(114, 202, 74, 255) :
                                  (rG == 1 ? new Color32(66, 142, 44, 255) : new Color32(84, 172, 56, 255));
                        }
                        else if (ehCaminho)
                        {
                            cor = rng.Next(6) == 0 ? p.CaminhoDetalhe : p.CaminhoBase;
                        }
                        else
                        {
                            int r = rng.Next(12);
                            cor = r == 0 ? p.SoloClaro : (r == 1 ? p.SoloEscuro : p.SoloBase);
                        }
                    }
                    else if (ehCaminho)
                    {
                        cor = rng.Next(6) == 0 ? p.CaminhoDetalhe : p.CaminhoBase;
                    }
                    else
                    {
                        int r = rng.Next(12);
                        cor = r == 0 ? p.SoloClaro : (r == 1 ? p.SoloEscuro : p.SoloBase);
                    }
                }

                pixels[y * w + x] = cor;
            }
        }

        tex.SetPixels32(pixels);
        tex.Apply();

        string caminho = $"{PastaUI}/{nomeArquivo}";
        File.WriteAllBytes(caminho, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
        AssetDatabase.ImportAsset(caminho, ImportAssetOptions.ForceUpdate);

        var imp = AssetImporter.GetAtPath(caminho) as TextureImporter;
        if (imp != null)
        {
            imp.textureType = TextureImporterType.Sprite;
            imp.spritePixelsPerUnit = 16f;
            imp.filterMode = FilterMode.Point;
            imp.textureCompression = TextureImporterCompression.Uncompressed;
            imp.mipmapEnabled = false;
            imp.SaveAndReimport();
        }
    }

    private static void EstilizarCenaMenu()
    {
        Scene cena = EditorSceneManager.OpenScene("Assets/Scenes/Menu.unity", OpenSceneMode.Single);
        Canvas cv = Object.FindAnyObjectByType<Canvas>();
        if (cv == null) return;

        Sprite spPainelMadeira = AssetDatabase.LoadAssetAtPath<Sprite>($"{PastaUI}/UI_PainelMadeira.png");
        Sprite spBotaoNormal = AssetDatabase.LoadAssetAtPath<Sprite>($"{PastaUI}/UI_BotaoNormal.png");
        Sprite spBotaoHover = AssetDatabase.LoadAssetAtPath<Sprite>($"{PastaUI}/UI_BotaoHover.png");

        // 1. Estilizar 4 faixas de estacao com pixel art e elementos de gameplay
        string[] nomesFaixasSprites =
        {
            $"{PastaUI}/UI_MenuFaixa_Primavera.png",
            $"{PastaUI}/UI_MenuFaixa_Verao.png",
            $"{PastaUI}/UI_MenuFaixa_Outono.png",
            $"{PastaUI}/UI_MenuFaixa_Inverno.png"
        };

        Transform fundo = cv.transform.Find("FundoTematico");
        if (fundo != null)
        {
            for (int i = 0; i < 4; i++)
            {
                Transform faixa = fundo.Find($"FaixaEstacao_{i + 1}");
                if (faixa == null) continue;

                Image imgFaixa = faixa.GetComponent<Image>();
                Sprite spF = AssetDatabase.LoadAssetAtPath<Sprite>(nomesFaixasSprites[i]);
                if (imgFaixa != null && spF != null)
                {
                    imgFaixa.sprite = spF;
                    imgFaixa.type = Image.Type.Simple;
                    imgFaixa.color = Color.white;
                    imgFaixa.raycastTarget = false;
                }

                if (faixa.GetComponent<RectMask2D>() == null)
                {
                    faixa.gameObject.AddComponent<RectMask2D>();
                }

                LimparFilhosTransform(faixa);
                PopularDioramaFaixa(faixa, i);
            }

            // Vinheta bem sutil para destaque dos paineis de madeira
            Transform oldVignette = cv.transform.Find("VinhetaMenu");
            if (oldVignette != null) Object.DestroyImmediate(oldVignette.gameObject);
            GameObject vig = new GameObject("VinhetaMenu");
            vig.transform.SetParent(cv.transform, false);
            vig.transform.SetSiblingIndex(fundo.GetSiblingIndex() + 1);
            RectTransform rtVig = vig.AddComponent<RectTransform>();
            rtVig.anchorMin = Vector2.zero;
            rtVig.anchorMax = Vector2.one;
            rtVig.offsetMin = Vector2.zero;
            rtVig.offsetMax = Vector2.zero;
            Image imgVig = vig.AddComponent<Image>();
            imgVig.color = new Color(0.03f, 0.04f, 0.08f, 0.16f);
            imgVig.raycastTarget = false;
        }

        // 2. Placa de madeira do Titulo (topo central)
        Transform oldPlacaTit = cv.transform.Find("MolduraTituloMenu");
        if (oldPlacaTit != null) Object.DestroyImmediate(oldPlacaTit.gameObject);

        GameObject placaTit = new GameObject("MolduraTituloMenu");
        placaTit.transform.SetParent(cv.transform, false);
        Transform tituloTr = cv.transform.Find("TituloJogo");
        Transform subTr = cv.transform.Find("SubtituloJogo");
        int idxTit = tituloTr != null ? tituloTr.GetSiblingIndex() : 2;
        placaTit.transform.SetSiblingIndex(idxTit);

        RectTransform rtPlacaTit = placaTit.AddComponent<RectTransform>();
        rtPlacaTit.anchorMin = new Vector2(0.5f, 1f);
        rtPlacaTit.anchorMax = new Vector2(0.5f, 1f);
        rtPlacaTit.pivot = new Vector2(0.5f, 0.5f);
        rtPlacaTit.anchoredPosition = new Vector2(0f, -112f);
        rtPlacaTit.sizeDelta = new Vector2(860f, 146f);
        Image imgPlacaTit = placaTit.AddComponent<Image>();
        imgPlacaTit.sprite = spPainelMadeira;
        imgPlacaTit.type = Image.Type.Sliced;
        imgPlacaTit.pixelsPerUnitMultiplier = 1f;
        imgPlacaTit.color = Color.white;
        imgPlacaTit.raycastTarget = false;

        // Icones pixel art flanqueando o titulo dentro da moldura
        CriarIconeUI(placaTit.transform, "IconeAlquimistaMenu", $"{PastaPixelArt}/Alquimista_Idle_0.png", new Vector2(-360f, 0f), new Vector2(86f, 86f));
        CriarIconeUI(placaTit.transform, "IconeCaldeiraoMenu", $"{PastaSprites}/Caldeirao.png", new Vector2(360f, 0f), new Vector2(92f, 92f));

        if (tituloTr != null)
        {
            RectTransform rt = tituloTr.GetComponent<RectTransform>();
            rt.anchoredPosition = new Vector2(0f, -86f);
            rt.sizeDelta = new Vector2(640f, 64f);
            Text t = tituloTr.GetComponent<Text>();
            if (t != null)
            {
                EstilizarTextoUI(t, 44, FontStyle.Bold, new Color(1f, 0.90f, 0.42f, 1f), true, true);
                t.raycastTarget = false;
            }
        }
        if (subTr != null)
        {
            RectTransform rt = subTr.GetComponent<RectTransform>();
            rt.anchoredPosition = new Vector2(0f, -142f);
            rt.sizeDelta = new Vector2(620f, 38f);
            Text t = subTr.GetComponent<Text>();
            if (t != null)
            {
                EstilizarTextoUI(t, 20, FontStyle.Bold, new Color(0.98f, 0.94f, 0.84f, 1f), true, false);
                t.raycastTarget = false;
            }
        }

        // 3. Placa de madeira dos Botoes Principais
        Transform oldPlacaBtn = cv.transform.Find("MolduraBotoesMenu");
        if (oldPlacaBtn != null) Object.DestroyImmediate(oldPlacaBtn.gameObject);

        GameObject placaBtn = new GameObject("MolduraBotoesMenu");
        placaBtn.transform.SetParent(cv.transform, false);
        Transform btnJogarTr = cv.transform.Find("BotaoJogar");
        int idxBtn = btnJogarTr != null ? btnJogarTr.GetSiblingIndex() : cv.transform.childCount - 1;
        placaBtn.transform.SetSiblingIndex(idxBtn);

        RectTransform rtPlacaBtn = placaBtn.AddComponent<RectTransform>();
        rtPlacaBtn.anchorMin = new Vector2(0.5f, 0.5f);
        rtPlacaBtn.anchorMax = new Vector2(0.5f, 0.5f);
        rtPlacaBtn.pivot = new Vector2(0.5f, 0.5f);
        rtPlacaBtn.anchoredPosition = new Vector2(0f, -68f);
        rtPlacaBtn.sizeDelta = new Vector2(360f, 258f);
        Image imgPlacaBtn = placaBtn.AddComponent<Image>();
        imgPlacaBtn.sprite = spPainelMadeira;
        imgPlacaBtn.type = Image.Type.Sliced;
        imgPlacaBtn.pixelsPerUnitMultiplier = 1f;
        imgPlacaBtn.color = Color.white;
        imgPlacaBtn.raycastTarget = false;

        EstilizarBotaoGameplay(cv.transform.Find("BotaoJogar"), new Vector2(0f, 4f), new Vector2(280f, 56f), 22, spBotaoNormal, spBotaoHover);
        EstilizarBotaoGameplay(cv.transform.Find("BotaoComoJogar"), new Vector2(0f, -68f), new Vector2(280f, 56f), 22, spBotaoNormal, spBotaoHover);
        EstilizarBotaoGameplay(cv.transform.Find("BotaoSair"), new Vector2(0f, -140f), new Vector2(280f, 56f), 22, spBotaoNormal, spBotaoHover);

        // 4. PainelControles ("Como Jogar") seguindo visual exato dos modais de gameplay
        Transform painelCtrl = cv.transform.Find("PainelControles");
        if (painelCtrl != null)
        {
            Image bgCtrl = painelCtrl.GetComponent<Image>();
            if (bgCtrl != null)
            {
                bgCtrl.sprite = null;
                bgCtrl.color = new Color(0.05f, 0.07f, 0.12f, 0.82f);
            }

            Transform oldModal = painelCtrl.Find("MolduraModal");
            if (oldModal != null) Object.DestroyImmediate(oldModal.gameObject);

            GameObject modal = new GameObject("MolduraModal");
            modal.transform.SetParent(painelCtrl, false);
            modal.transform.SetAsFirstSibling();
            RectTransform rtModal = modal.AddComponent<RectTransform>();
            rtModal.anchorMin = new Vector2(0.5f, 0.5f);
            rtModal.anchorMax = new Vector2(0.5f, 0.5f);
            rtModal.pivot = new Vector2(0.5f, 0.5f);
            rtModal.anchoredPosition = Vector2.zero;
            rtModal.sizeDelta = new Vector2(1020f, 570f);
            Image imgModal = modal.AddComponent<Image>();
            imgModal.sprite = spPainelMadeira;
            imgModal.type = Image.Type.Sliced;
            imgModal.pixelsPerUnitMultiplier = 1f;
            imgModal.color = Color.white;
            imgModal.raycastTarget = false;

            GameObject fundoModal = new GameObject("FundoMadeiraInterno");
            fundoModal.transform.SetParent(modal.transform, false);
            RectTransform rtFundoModal = fundoModal.AddComponent<RectTransform>();
            rtFundoModal.anchorMin = Vector2.zero;
            rtFundoModal.anchorMax = Vector2.one;
            rtFundoModal.offsetMin = new Vector2(14f, 14f);
            rtFundoModal.offsetMax = new Vector2(-14f, -14f);
            Image imgFundoModal = fundoModal.AddComponent<Image>();
            imgFundoModal.color = new Color(0.14f, 0.09f, 0.06f, 0.96f);
            imgFundoModal.raycastTarget = false;

            Transform titComo = painelCtrl.Find("TituloComoJogar");
            if (titComo != null)
            {
                titComo.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, 224f);
                titComo.GetComponent<RectTransform>().sizeDelta = new Vector2(720f, 54f);
                Text t = titComo.GetComponent<Text>();
                if (t != null) EstilizarTextoUI(t, 36, FontStyle.Bold, new Color(1f, 0.90f, 0.42f, 1f), true, true);
            }

            Transform txtInst = painelCtrl.Find("TextoInstrucoes");
            if (txtInst != null)
            {
                RectTransform rt = txtInst.GetComponent<RectTransform>();
                rt.anchoredPosition = new Vector2(0f, 14f);
                rt.sizeDelta = new Vector2(890f, 320f);
                Text t = txtInst.GetComponent<Text>();
                if (t != null)
                {
                    t.text =
                        "• WASD / Setas : Mover o Alquimista\n" +
                        "• 1 a 5 / Scroll / Clique na Hotbar : Trocar item (Picareta, Espada, Fruta, Poção de Vida, Elixir)\n" +
                        "• Espaço / Clique Esquerdo : Minerar, Atacar ou Usar item equipado\n" +
                        "• E : Colher Arbustos, abrir Bancada Alquímica ou Reparar Pontes\n" +
                        "• F : Cura rápida (Poção +2 HP ou Fruta +1 HP)   |   Q : Elixir de Velocidade (+50% por 10s)\n" +
                        "• ESC : Pausar / Fechar Bancada\n\n" +
                        "OBJETIVO: Colete recursos, forje ferramentas, sele Fendas Elementais e conclua\n" +
                        "as 3 etapas + Fervura Final do Caldeirão nas 5 ilhas!";
                    EstilizarTextoUI(t, 19, FontStyle.Bold, new Color(0.98f, 0.95f, 0.87f, 1f), true, false);
                    t.lineSpacing = 1.15f;
                    t.resizeTextForBestFit = true;
                    t.resizeTextMinSize = 15;
                    t.resizeTextMaxSize = 20;
                }
            }

            EstilizarBotaoGameplay(painelCtrl.Find("BotaoVoltar"), new Vector2(0f, -214f), new Vector2(260f, 56f), 20, spBotaoNormal, spBotaoHover);
            painelCtrl.gameObject.SetActive(false);
        }

        EditorSceneManager.MarkSceneDirty(cena);
        EditorSceneManager.SaveScene(cena);
    }

    private static void PopularDioramaFaixa(Transform faixa, int estacaoIdx)
    {
        switch (estacaoIdx)
        {
            case 0: // Primavera (Oeste visivel, bem afastado da borda da agua)
                CriarSpriteComSombra(faixa, "Arvore_Prim", $"{PastaPixelArt}/Arvore_Primavera.png", new Vector2(-48f, 38f), new Vector2(102f, 102f));
                CriarSpriteComSombra(faixa, "Arbusto_Prim", $"{PastaPixelArt}/Arbusto_ComFrutas.png", new Vector2(54f, -22f), new Vector2(68f, 68f));
                CriarSpriteSimples(faixa, "Drop_Prim", $"{PastaPixelArt}/Drop_Fruta.png", new Vector2(24f, -104f), new Vector2(34f, 34f));
                CriarSpriteComSombra(faixa, "Slime_Prim", $"{PastaPixelArt}/Slime_0.png", new Vector2(-44f, -138f), new Vector2(68f, 68f));
                CriarSpriteSimples(faixa, "Flor_Prim", $"{PastaPixelArt}/Decor_FlorAzul.png", new Vector2(56f, -158f), new Vector2(36f, 36f));
                break;

            case 1: // Verao (Faixa 2: evita placa do titulo e botoes, bem afastado do penhasco)
                CriarSpriteSimples(faixa, "Concha_Ver", $"{PastaPixelArt}/Decor_Concha.png", new Vector2(-78f, 122f), new Vector2(38f, 38f));
                CriarSpriteComSombra(faixa, "Cristal_Ver", $"{PastaPixelArt}/Cristal_Verao.png", new Vector2(64f, 118f), new Vector2(72f, 72f));
                CriarSpriteComSombra(faixa, "Arvore_Ver", $"{PastaPixelArt}/Arvore_Verao.png", new Vector2(-82f, 26f), new Vector2(98f, 98f));
                CriarSpriteComSombra(faixa, "FlorSolar_Ver", $"{PastaPixelArt}/No_FlorSolar.png", new Vector2(-84f, -76f), new Vector2(64f, 64f));
                CriarSpriteComSombra(faixa, "Escorpiao_Ver", $"{PastaPixelArt}/Escorpiao_0.png", new Vector2(-82f, -166f), new Vector2(66f, 66f));
                break;

            case 2: // Outono (Faixa 3: evita placa do titulo e botoes, bem afastado do penhasco)
                CriarSpriteComSombra(faixa, "Cristal_Out", $"{PastaPixelArt}/Cristal_Outono.png", new Vector2(-64f, 118f), new Vector2(72f, 72f));
                CriarSpriteSimples(faixa, "Lapide_Out", $"{PastaPixelArt}/Decor_Lapide.png", new Vector2(16f, 110f), new Vector2(40f, 40f));
                CriarSpriteSimples(faixa, "Abobora_Out", $"{PastaPixelArt}/Decor_Abobora.png", new Vector2(80f, 122f), new Vector2(42f, 42f));
                CriarSpriteComSombra(faixa, "Arvore_Out", $"{PastaPixelArt}/Arvore_Outono.png", new Vector2(82f, 26f), new Vector2(98f, 98f));
                CriarSpriteComSombra(faixa, "Raiz_Out", $"{PastaPixelArt}/No_Raiz.png", new Vector2(84f, -76f), new Vector2(64f, 64f));
                CriarSpriteComSombra(faixa, "Esqueleto_Out", $"{PastaPixelArt}/Esqueleto_Outono_0.png", new Vector2(82f, -164f), new Vector2(68f, 68f));
                break;

            case 3: // Inverno (Faixa 4: Leste visivel, bem afastado da borda da agua)
                CriarSpriteComSombra(faixa, "Arvore_Inv", $"{PastaPixelArt}/Arvore_Inverno.png", new Vector2(52f, 34f), new Vector2(102f, 102f));
                CriarSpriteComSombra(faixa, "Lotus_Inv", $"{PastaPixelArt}/No_LotusGlacial.png", new Vector2(-48f, -28f), new Vector2(68f, 68f));
                CriarSpriteComSombra(faixa, "Cristal_Inv", $"{PastaPixelArt}/Cristal_Inverno.png", new Vector2(54f, -108f), new Vector2(74f, 74f));
                CriarSpriteComSombra(faixa, "Espectro_Inv", $"{PastaPixelArt}/Espectro_0.png", new Vector2(-42f, -142f), new Vector2(70f, 70f));
                CriarSpriteSimples(faixa, "Estalag_Inv", $"{PastaPixelArt}/Decor_Estalagmite.png", new Vector2(36f, -178f), new Vector2(40f, 40f));
                break;
        }
    }

    private static void EstilizarCenaVitoriaFinal()
    {
        Scene cena = EditorSceneManager.OpenScene("Assets/Scenes/VitoriaFinal.unity", OpenSceneMode.Single);
        Canvas cv = Object.FindAnyObjectByType<Canvas>();
        if (cv == null) return;

        Sprite spPainelMadeira = AssetDatabase.LoadAssetAtPath<Sprite>($"{PastaUI}/UI_PainelMadeira.png");
        Sprite spBotaoNormal = AssetDatabase.LoadAssetAtPath<Sprite>($"{PastaUI}/UI_BotaoNormal.png");
        Sprite spBotaoHover = AssetDatabase.LoadAssetAtPath<Sprite>($"{PastaUI}/UI_BotaoHover.png");

        // 1. Fundo tematico com as 4 estacoes + veu escuro elegante (como PainelVitoria da gameplay)
        Transform fundo = cv.transform.Find("FundoVitoriaFinal");
        if (fundo != null)
        {
            LimparFilhosTransform(fundo);
            Image imgFundo = fundo.GetComponent<Image>();
            if (imgFundo != null)
            {
                imgFundo.sprite = null;
                imgFundo.color = new Color(0.04f, 0.10f, 0.08f, 1f);
                imgFundo.raycastTarget = false;
            }

            string[] faixas =
            {
                $"{PastaUI}/UI_MenuFaixa_Primavera.png",
                $"{PastaUI}/UI_MenuFaixa_Verao.png",
                $"{PastaUI}/UI_MenuFaixa_Outono.png",
                $"{PastaUI}/UI_MenuFaixa_Inverno.png"
            };
            for (int i = 0; i < 4; i++)
            {
                GameObject fx = new GameObject($"FaixaVitoria_{i + 1}");
                fx.transform.SetParent(fundo, false);
                RectTransform rtFx = fx.AddComponent<RectTransform>();
                rtFx.anchorMin = new Vector2(i * 0.25f, 0f);
                rtFx.anchorMax = new Vector2((i + 1) * 0.25f, 1f);
                rtFx.offsetMin = Vector2.zero;
                rtFx.offsetMax = Vector2.zero;
                Image im = fx.AddComponent<Image>();
                im.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(faixas[i]);
                im.color = Color.white;
                im.raycastTarget = false;
            }

            GameObject overlay = new GameObject("OverlayEscuro");
            overlay.transform.SetParent(fundo, false);
            RectTransform rtOv = overlay.AddComponent<RectTransform>();
            rtOv.anchorMin = Vector2.zero;
            rtOv.anchorMax = Vector2.one;
            rtOv.offsetMin = Vector2.zero;
            rtOv.offsetMax = Vector2.zero;
            Image imOv = overlay.AddComponent<Image>();
            imOv.color = new Color(0.03f, 0.09f, 0.07f, 0.72f);
            imOv.raycastTarget = false;
        }

        // 2. Moldura principal de madeira igual aos modais da gameplay
        Transform oldModal = cv.transform.Find("MolduraModal");
        if (oldModal != null) Object.DestroyImmediate(oldModal.gameObject);

        GameObject modal = new GameObject("MolduraModal");
        modal.transform.SetParent(cv.transform, false);
        int idxFundo = fundo != null ? fundo.GetSiblingIndex() + 1 : 1;
        modal.transform.SetSiblingIndex(idxFundo);
        RectTransform rtModal = modal.AddComponent<RectTransform>();
        rtModal.anchorMin = new Vector2(0.5f, 0.5f);
        rtModal.anchorMax = new Vector2(0.5f, 0.5f);
        rtModal.pivot = new Vector2(0.5f, 0.5f);
        rtModal.anchoredPosition = Vector2.zero;
        rtModal.sizeDelta = new Vector2(960f, 590f);
        Image imgModal = modal.AddComponent<Image>();
        imgModal.sprite = spPainelMadeira;
        imgModal.type = Image.Type.Sliced;
        imgModal.pixelsPerUnitMultiplier = 1f;
        imgModal.color = Color.white;
        imgModal.raycastTarget = false;

        // Sprites comemorativos discretos dentro da moldura
        CriarIconeUI(modal.transform, "IconeAlquimistaVitoria", $"{PastaPixelArt}/Alquimista_Idle_0.png", new Vector2(-400f, 200f), new Vector2(76f, 76f));
        CriarIconeUI(modal.transform, "IconeCaldeiraoVitoria", $"{PastaSprites}/Caldeirao.png", new Vector2(400f, 200f), new Vector2(82f, 82f));
        CriarIconeUI(modal.transform, "IconePrim", $"{PastaPixelArt}/Drop_Fruta.png", new Vector2(-385f, -205f), new Vector2(36f, 36f));
        CriarIconeUI(modal.transform, "IconeVer", $"{PastaPixelArt}/Drop_FlorSolar.png", new Vector2(-335f, -205f), new Vector2(36f, 36f));
        CriarIconeUI(modal.transform, "IconeOut", $"{PastaPixelArt}/Drop_Raiz.png", new Vector2(335f, -205f), new Vector2(36f, 36f));
        CriarIconeUI(modal.transform, "IconeInv", $"{PastaPixelArt}/Drop_LotusGlacial.png", new Vector2(385f, -205f), new Vector2(36f, 36f));

        // 3. Titulo e subtitulo
        Transform titTr = cv.transform.Find("TituloVitoriaFinal");
        if (titTr != null)
        {
            RectTransform rt = titTr.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = new Vector2(0f, 224f);
            rt.sizeDelta = new Vector2(740f, 58f);
            Text t = titTr.GetComponent<Text>();
            if (t != null) EstilizarTextoUI(t, 34, FontStyle.Bold, new Color(0.50f, 0.96f, 0.64f, 1f), true, true);
        }

        Transform msgTr = cv.transform.Find("MensagemParabens");
        if (msgTr != null)
        {
            RectTransform rt = msgTr.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = new Vector2(0f, 170f);
            rt.sizeDelta = new Vector2(820f, 40f);
            Text t = msgTr.GetComponent<Text>();
            if (t != null) EstilizarTextoUI(t, 19, FontStyle.Bold, new Color(1f, 0.90f, 0.45f, 1f), true, false);
        }

        // 4. Painel de creditos estilizado + creditos definitivos
        Transform painelCred = cv.transform.Find("PainelCreditos");
        if (painelCred != null)
        {
            RectTransform rt = painelCred.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = new Vector2(0f, -6f);
            rt.sizeDelta = new Vector2(760f, 290f);
            Image imgCred = painelCred.GetComponent<Image>();
            if (imgCred != null)
            {
                imgCred.sprite = spPainelMadeira;
                imgCred.type = Image.Type.Sliced;
                imgCred.pixelsPerUnitMultiplier = 1f;
                imgCred.color = new Color(0.84f, 0.78f, 0.74f, 1f);
                imgCred.raycastTarget = false;
            }

            Transform txtCredTr = painelCred.Find("TextoCreditos");
            if (txtCredTr != null)
            {
                RectTransform rtTxt = txtCredTr.GetComponent<RectTransform>();
                rtTxt.anchoredPosition = Vector2.zero;
                rtTxt.sizeDelta = new Vector2(680f, 212f);
                Text t = txtCredTr.GetComponent<Text>();
                if (t != null)
                {
                    t.text =
                        "CRÉDITOS\n\n" +
                        "Equipe:\n" +
                        "• Ruan Gouveia e Jeferson F. S.\n\n" +
                        "Arte e Programação:\n" +
                        "• Ruan Gouveia e Jeferson F. S.\n\n" +
                        "Áudio e Trilhas:\n" +
                        "• Jeferson F. S.";
                    EstilizarTextoUI(t, 17, FontStyle.Bold, new Color(0.99f, 0.96f, 0.89f, 1f), true, false);
                    t.lineSpacing = 1.05f;
                    t.resizeTextForBestFit = true;
                    t.resizeTextMinSize = 13;
                    t.resizeTextMaxSize = 17;
                }
            }
        }

        // 5. Botoes padronizados com UI de gameplay
        EstilizarBotaoGameplay(cv.transform.Find("BotaoJogarNovamente"), new Vector2(-150f, -206f), new Vector2(260f, 56f), 20, spBotaoNormal, spBotaoHover, true);
        EstilizarBotaoGameplay(cv.transform.Find("BotaoMenuPrincipal"), new Vector2(150f, -206f), new Vector2(260f, 56f), 20, spBotaoNormal, spBotaoHover, true);

        EditorSceneManager.MarkSceneDirty(cena);
        EditorSceneManager.SaveScene(cena);
    }

    private static void EstilizarBotaoGameplay(
        Transform btnTr,
        Vector2 pos,
        Vector2 tamanho,
        int fontSize,
        Sprite spNormal,
        Sprite spHover,
        bool ancorarCentro = false)
    {
        if (btnTr == null) return;

        RectTransform rt = btnTr.GetComponent<RectTransform>();
        if (rt != null)
        {
            if (ancorarCentro)
            {
                rt.anchorMin = new Vector2(0.5f, 0.5f);
                rt.anchorMax = new Vector2(0.5f, 0.5f);
                rt.pivot = new Vector2(0.5f, 0.5f);
            }
            rt.anchoredPosition = pos;
            rt.sizeDelta = tamanho;
        }

        Image img = btnTr.GetComponent<Image>();
        if (img != null && spNormal != null)
        {
            img.sprite = spNormal;
            img.type = Image.Type.Sliced;
            img.pixelsPerUnitMultiplier = 1f;
            img.color = Color.white;
        }

        Button btn = btnTr.GetComponent<Button>();
        if (btn != null && spHover != null)
        {
            btn.transition = Selectable.Transition.SpriteSwap;
            SpriteState st = btn.spriteState;
            st.highlightedSprite = spHover;
            st.selectedSprite = spHover;
            st.pressedSprite = spHover;
            btn.spriteState = st;
        }

        Text txt = btnTr.GetComponentInChildren<Text>(true);
        if (txt != null)
        {
            RectTransform rtTxt = txt.GetComponent<RectTransform>();
            if (rtTxt != null) rtTxt.sizeDelta = new Vector2(tamanho.x - 16f, tamanho.y - 10f);
            EstilizarTextoUI(txt, fontSize, FontStyle.Bold, Color.white, true, true);
        }
    }

    private static void EstilizarTextoUI(Text t, int tamanho, FontStyle estilo, Color cor, bool comSombra, bool comContorno)
    {
        if (t == null) return;
        Font legacy = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (legacy != null) t.font = legacy;
        t.fontSize = tamanho;
        t.fontStyle = estilo;
        t.color = cor;

        Shadow sh = t.GetComponent<Shadow>();
        if (comSombra)
        {
            if (sh == null) sh = t.gameObject.AddComponent<Shadow>();
            sh.effectColor = new Color(0.08f, 0.05f, 0.03f, 0.85f);
            sh.effectDistance = new Vector2(1.5f, -1.5f);
        }

        Outline ol = t.GetComponent<Outline>();
        if (comContorno)
        {
            if (ol == null) ol = t.gameObject.AddComponent<Outline>();
            ol.effectColor = new Color(0.10f, 0.06f, 0.04f, 0.90f);
            ol.effectDistance = new Vector2(1.2f, -1.2f);
        }
        else if (ol != null)
        {
            Object.DestroyImmediate(ol);
        }
    }

    private static void CriarSpriteComSombra(Transform parent, string nome, string caminhoSprite, Vector2 pos, Vector2 tamanho)
    {
        Sprite spSombra = AssetDatabase.LoadAssetAtPath<Sprite>($"{PastaPixelArt}/Sombra_Oval.png");
        if (spSombra != null)
        {
            GameObject sGo = new GameObject($"Sombra_{nome}");
            sGo.transform.SetParent(parent, false);
            RectTransform rtS = sGo.AddComponent<RectTransform>();
            rtS.anchorMin = new Vector2(0.5f, 0.5f);
            rtS.anchorMax = new Vector2(0.5f, 0.5f);
            rtS.anchoredPosition = pos + new Vector2(0f, -tamanho.y * 0.42f);
            rtS.sizeDelta = new Vector2(tamanho.x * 0.72f, tamanho.y * 0.30f);
            Image imS = sGo.AddComponent<Image>();
            imS.sprite = spSombra;
            imS.color = new Color(0f, 0f, 0f, 0.36f);
            imS.raycastTarget = false;
        }
        CriarSpriteSimples(parent, nome, caminhoSprite, pos, tamanho);
    }

    private static void CriarSpriteSimples(Transform parent, string nome, string caminhoSprite, Vector2 pos, Vector2 tamanho)
    {
        Sprite sp = AssetDatabase.LoadAssetAtPath<Sprite>(caminhoSprite);
        if (sp == null) return;

        GameObject go = new GameObject(nome);
        go.transform.SetParent(parent, false);
        RectTransform rt = go.AddComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = tamanho;
        Image img = go.AddComponent<Image>();
        img.sprite = sp;
        img.preserveAspect = true;
        img.color = Color.white;
        img.raycastTarget = false;
    }

    private static void CriarIconeUI(Transform parent, string nome, string caminhoSprite, Vector2 pos, Vector2 tamanho)
    {
        CriarSpriteSimples(parent, nome, caminhoSprite, pos, tamanho);
    }

    private static void LimparFilhosTransform(Transform t)
    {
        for (int i = t.childCount - 1; i >= 0; i--)
        {
            Object.DestroyImmediate(t.GetChild(i).gameObject);
        }
    }
}
