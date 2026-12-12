using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class GeradorSFXComplementares
{
    private const int SampleRate = 44100;
    private const string PastaSFX = "Assets/Audio/SFX";
    private const string PastaMusic = "Assets/Audio/Music";
    private const string CaminhoPrefabSFX = "Assets/Prefabs/SFXManager.prefab";

    private static readonly string[] CenasJogo =
    {
        "Assets/Scenes/Menu.unity",
        "Assets/Scenes/Ilha_01_Primavera.unity",
        "Assets/Scenes/Ilha_02_Verao.unity",
        "Assets/Scenes/Ilha_03_Outono.unity",
        "Assets/Scenes/Ilha_04_Inverno.unity",
        "Assets/Scenes/Ilha_05_Vulcanica.unity",
        "Assets/Scenes/VitoriaFinal.unity"
    };

    [MenuItem("Alquimista/Gerar SFX Complementares e Configurar Audio")]
    public static void ExecutarTudo()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Audio"))
        {
            AssetDatabase.CreateFolder("Assets", "Audio");
        }
        if (!AssetDatabase.IsValidFolder(PastaSFX))
        {
            AssetDatabase.CreateFolder("Assets/Audio", "SFX");
        }

        GerarTodosArquivosWAV();
        AssetDatabase.Refresh();

        AjustarImportSettingsAudio();
        AtualizarPrefabSFXManager();
        AtualizarTodasCenas();

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[GeradorSFXComplementares] SFX retro gerados, import settings otimizados, SFXManager/MusicManager e textos atualizados!");
    }

    private static void GerarTodosArquivosWAV()
    {
        SalvarWav("sfx_coleta.wav", SintetizarColeta());
        SalvarWav("sfx_minerar.wav", SintetizarMinerar());
        SalvarWav("sfx_inimigo_hit.wav", SintetizarInimigoHit());
        SalvarWav("sfx_cura.wav", SintetizarCura());
        SalvarWav("sfx_craft_ponte.wav", SintetizarCraftPonte());
        SalvarWav("sfx_caldeirao.wav", SintetizarCaldeirao());
        SalvarWav("sfx_botao.wav", SintetizarBotao());
        SalvarWav("sfx_vitoria.wav", SintetizarVitoria());
        SalvarWav("sfx_derrota.wav", SintetizarDerrota());
    }

    private static float[] SintetizarColeta()
    {
        // Plim agudo ascendente de 2 notas (E6 -> B6)
        float duracao = 0.14f;
        float[] samples = CriarBuffer(duracao);
        double fase = 0;
        for (int i = 0; i < samples.Length; i++)
        {
            float t = (float)i / SampleRate;
            float p = (float)i / samples.Length;
            float freq = t < 0.055f ? 1318.5f : 1975.5f;
            fase += 2.0 * Math.PI * freq / SampleRate;
            float env = Envelope(p, 0.04f) * (1f - p * 0.65f);
            float wave = 0.72f * Mathf.Sin((float)fase) + 0.28f * Triangle((float)(fase / (2.0 * Math.PI)));
            samples[i] = wave * env * 0.45f;
        }
        return samples;
    }

    private static float[] SintetizarMinerar()
    {
        // Batida percussiva seca para arvore/pedra/cristal
        float duracao = 0.11f;
        float[] samples = CriarBuffer(duracao);
        double fase = 0;
        var rng = new System.Random(42);
        for (int i = 0; i < samples.Length; i++)
        {
            float p = (float)i / samples.Length;
            float freq = Mathf.Lerp(260f, 88f, p);
            fase += 2.0 * Math.PI * freq / SampleRate;
            float thud = Triangle((float)(fase / (2.0 * Math.PI))) * Mathf.Exp(-p * 6.5f);
            float snap = ((float)rng.NextDouble() * 2f - 1f) * Mathf.Exp(-p * 18f) * 0.35f;
            float attack = Mathf.Clamp01(i / (0.002f * SampleRate));
            samples[i] = (thud + snap) * attack * 0.52f;
        }
        return samples;
    }

    private static float[] SintetizarInimigoHit()
    {
        // Impacto firme de combate
        float duracao = 0.13f;
        float[] samples = CriarBuffer(duracao);
        double fase = 0;
        var rng = new System.Random(107);
        for (int i = 0; i < samples.Length; i++)
        {
            float p = (float)i / samples.Length;
            float freq = Mathf.Lerp(360f, 105f, p);
            fase += 2.0 * Math.PI * freq / SampleRate;
            float sq = Mathf.Sign(Mathf.Sin((float)fase)) * 0.28f;
            float tri = Triangle((float)(fase / (2.0 * Math.PI))) * 0.55f;
            float grit = ((float)rng.NextDouble() * 2f - 1f) * Mathf.Exp(-p * 14f) * 0.25f;
            float env = Envelope(p, 0.03f) * Mathf.Exp(-p * 5.2f);
            samples[i] = (sq + tri + grit) * env * 0.50f;
        }
        return samples;
    }

    private static float[] SintetizarCura()
    {
        // Arpejo ascendente suave (C5 -> E5 -> G5 -> C6)
        float[] notas = { 523.25f, 659.25f, 783.99f, 1046.50f };
        float durNota = 0.075f;
        return SintetizarArpejo(notas, durNota, 0.44f, true);
    }

    private static float[] SintetizarCraftPonte()
    {
        // Duplo toque de forja/construcao (A5 -> E6)
        float duracao = 0.24f;
        float[] samples = CriarBuffer(duracao);
        double fase = 0;
        for (int i = 0; i < samples.Length; i++)
        {
            float t = (float)i / SampleRate;
            bool segundo = t >= 0.105f;
            float localT = segundo ? (t - 0.105f) : t;
            float localDur = segundo ? 0.135f : 0.105f;
            float p = Mathf.Clamp01(localT / localDur);
            float freq = segundo ? 1318.5f : 880f;
            fase += 2.0 * Math.PI * freq / SampleRate;
            float env = Envelope(p, 0.04f) * Mathf.Exp(-p * 5.0f);
            float wave = 0.65f * Triangle((float)(fase / (2.0 * Math.PI))) + 0.35f * Mathf.Sin((float)(fase * 2.0));
            samples[i] = wave * env * 0.48f;
        }
        return samples;
    }

    private static float[] SintetizarCaldeirao()
    {
        // 3 bolhas magicas ascendentes
        float duracao = 0.28f;
        float[] samples = CriarBuffer(duracao);
        double fase = 0;
        for (int i = 0; i < samples.Length; i++)
        {
            float t = (float)i / SampleRate;
            int bolha = t < 0.09f ? 0 : (t < 0.18f ? 1 : 2);
            float inicio = bolha * 0.09f;
            float localDur = bolha == 2 ? 0.10f : 0.09f;
            float p = Mathf.Clamp01((t - inicio) / localDur);
            float fStart = 320f + bolha * 110f;
            float fEnd = fStart * 1.95f;
            float freq = Mathf.Lerp(fStart, fEnd, p * p);
            fase += 2.0 * Math.PI * freq / SampleRate;
            float env = Envelope(p, 0.12f) * (1f - p);
            samples[i] = Mathf.Sin((float)fase) * env * 0.48f;
        }
        return samples;
    }

    private static float[] SintetizarBotao()
    {
        // Clique suave de UI
        float duracao = 0.055f;
        float[] samples = CriarBuffer(duracao);
        double fase = 0;
        for (int i = 0; i < samples.Length; i++)
        {
            float p = (float)i / samples.Length;
            float freq = Mathf.Lerp(820f, 1180f, p);
            fase += 2.0 * Math.PI * freq / SampleRate;
            float env = Envelope(p, 0.08f) * Mathf.Exp(-p * 7.0f);
            samples[i] = Mathf.Sin((float)fase) * env * 0.38f;
        }
        return samples;
    }

    private static float[] SintetizarVitoria()
    {
        // Fanfarra curta positiva (C5 -> E5 -> G5 -> C6 longo)
        float[] notas = { 523.25f, 659.25f, 783.99f, 1046.50f };
        float duracao = 0.62f;
        float[] samples = CriarBuffer(duracao);
        double fase = 0;
        for (int i = 0; i < samples.Length; i++)
        {
            float t = (float)i / SampleRate;
            int idx = t < 0.11f ? 0 : (t < 0.22f ? 1 : (t < 0.33f ? 2 : 3));
            float inicio = idx * 0.11f;
            float dur = idx == 3 ? 0.29f : 0.11f;
            float p = Mathf.Clamp01((t - inicio) / dur);
            fase += 2.0 * Math.PI * notas[idx] / SampleRate;
            float env = Envelope(p, 0.06f) * (idx == 3 ? Mathf.Exp(-p * 2.4f) : (1f - p * 0.25f));
            float wave = 0.65f * Mathf.Sin((float)fase) + 0.35f * Triangle((float)(fase / (2.0 * Math.PI)));
            samples[i] = wave * env * 0.48f;
        }
        return samples;
    }

    private static float[] SintetizarDerrota()
    {
        // Acorde descendente curto (E4 -> Eb4 -> D4 -> C4)
        float[] notas = { 329.63f, 311.13f, 293.66f, 261.63f };
        float duracao = 0.52f;
        float[] samples = CriarBuffer(duracao);
        double fase = 0;
        for (int i = 0; i < samples.Length; i++)
        {
            float t = (float)i / SampleRate;
            int idx = t < 0.11f ? 0 : (t < 0.22f ? 1 : (t < 0.33f ? 2 : 3));
            float inicio = idx * 0.11f;
            float dur = idx == 3 ? 0.19f : 0.11f;
            float p = Mathf.Clamp01((t - inicio) / dur);
            fase += 2.0 * Math.PI * notas[idx] / SampleRate;
            float env = Envelope(p, 0.06f) * (idx == 3 ? Mathf.Exp(-p * 3.0f) : (1f - p * 0.2f));
            float wave = 0.70f * Triangle((float)(fase / (2.0 * Math.PI))) + 0.30f * Mathf.Sin((float)fase);
            samples[i] = wave * env * 0.46f;
        }
        return samples;
    }

    private static float[] SintetizarArpejo(float[] notas, float durNota, float amplitude, bool senoSuave)
    {
        float[] samples = CriarBuffer(notas.Length * durNota);
        double fase = 0;
        int porNota = Mathf.Max(1, Mathf.RoundToInt(durNota * SampleRate));
        for (int i = 0; i < samples.Length; i++)
        {
            int idx = Mathf.Min(notas.Length - 1, i / porNota);
            float p = (float)(i % porNota) / porNota;
            fase += 2.0 * Math.PI * notas[idx] / SampleRate;
            float env = Envelope(p, 0.08f) * (1f - p * 0.35f);
            float wave = senoSuave
                ? (0.75f * Mathf.Sin((float)fase) + 0.25f * Triangle((float)(fase / (2.0 * Math.PI))))
                : Triangle((float)(fase / (2.0 * Math.PI)));
            samples[i] = wave * env * amplitude;
        }
        return samples;
    }

    private static float[] CriarBuffer(float duracao)
    {
        return new float[Mathf.Max(64, Mathf.RoundToInt(duracao * SampleRate))];
    }

    private static float Envelope(float p, float attackFrac)
    {
        if (p < attackFrac) return Mathf.Clamp01(p / Mathf.Max(0.001f, attackFrac));
        return 1f;
    }

    private static float Triangle(float cycles)
    {
        float frac = cycles - Mathf.Floor(cycles);
        return 1f - 4f * Mathf.Abs(frac - 0.5f);
    }

    private static void SalvarWav(string nomeArquivo, float[] samples)
    {
        string caminho = Path.Combine(PastaSFX, nomeArquivo);
        int byteCount = samples.Length * 2;
        using (var fs = new FileStream(caminho, FileMode.Create, FileAccess.Write))
        using (var bw = new BinaryWriter(fs))
        {
            bw.Write(new[] { 'R', 'I', 'F', 'F' });
            bw.Write(36 + byteCount);
            bw.Write(new[] { 'W', 'A', 'V', 'E' });
            bw.Write(new[] { 'f', 'm', 't', ' ' });
            bw.Write(16);
            bw.Write((short)1); // PCM
            bw.Write((short)1); // Mono
            bw.Write(SampleRate);
            bw.Write(SampleRate * 2);
            bw.Write((short)2);
            bw.Write((short)16);
            bw.Write(new[] { 'd', 'a', 't', 'a' });
            bw.Write(byteCount);

            for (int i = 0; i < samples.Length; i++)
            {
                float clamped = Mathf.Clamp(samples[i], -0.95f, 0.95f);
                short s16 = (short)Mathf.RoundToInt(clamped * 32767f);
                bw.Write(s16);
            }
        }
    }

    private static void AjustarImportSettingsAudio()
    {
        string[] musicGuids = AssetDatabase.FindAssets("t:AudioClip", new[] { PastaMusic });
        foreach (string g in musicGuids)
        {
            string p = AssetDatabase.GUIDToAssetPath(g);
            AudioImporter imp = AssetImporter.GetAtPath(p) as AudioImporter;
            if (imp == null) continue;
            AudioImporterSampleSettings ds = imp.defaultSampleSettings;
            ds.loadType = AudioClipLoadType.Streaming;
            imp.defaultSampleSettings = ds;
            imp.SaveAndReimport();
        }

        string[] sfxGuids = AssetDatabase.FindAssets("t:AudioClip", new[] { PastaSFX });
        foreach (string g in sfxGuids)
        {
            string p = AssetDatabase.GUIDToAssetPath(g);
            AudioImporter imp = AssetImporter.GetAtPath(p) as AudioImporter;
            if (imp == null) continue;
            imp.forceToMono = true;
            AudioImporterSampleSettings ds = imp.defaultSampleSettings;
            ds.loadType = AudioClipLoadType.DecompressOnLoad;
            ds.preloadAudioData = true;
            imp.defaultSampleSettings = ds;
            imp.SaveAndReimport();
        }
    }

    private static void AtualizarPrefabSFXManager()
    {
        GameObject root = new GameObject("SFXManager");
        AudioSource src = root.AddComponent<AudioSource>();
        src.playOnAwake = false;
        src.loop = false;
        src.spatialBlend = 0f;
        src.volume = 0.72f;
        src.ignoreListenerPause = true;

        SFXManager mgr = root.AddComponent<SFXManager>();
        SerializedObject so = new SerializedObject(mgr);
        so.FindProperty("_fonteSFX").objectReferenceValue = src;
        so.FindProperty("_sfxColeta").objectReferenceValue = CarregarClip("sfx_coleta.wav");
        so.FindProperty("_sfxMinerar").objectReferenceValue = CarregarClip("sfx_minerar.wav");
        so.FindProperty("_sfxInimigoHit").objectReferenceValue = CarregarClip("sfx_inimigo_hit.wav");
        so.FindProperty("_sfxCura").objectReferenceValue = CarregarClip("sfx_cura.wav");
        so.FindProperty("_sfxCraftPonte").objectReferenceValue = CarregarClip("sfx_craft_ponte.wav");
        so.FindProperty("_sfxCaldeirao").objectReferenceValue = CarregarClip("sfx_caldeirao.wav");
        so.FindProperty("_sfxBotao").objectReferenceValue = CarregarClip("sfx_botao.wav");
        so.FindProperty("_sfxVitoria").objectReferenceValue = CarregarClip("sfx_vitoria.wav");
        so.FindProperty("_sfxDerrota").objectReferenceValue = CarregarClip("sfx_derrota.wav");
        so.ApplyModifiedPropertiesWithoutUndo();

        PrefabUtility.SaveAsPrefabAsset(root, CaminhoPrefabSFX);
        UnityEngine.Object.DestroyImmediate(root);
    }

    private static AudioClip CarregarClip(string nomeArquivo)
    {
        return AssetDatabase.LoadAssetAtPath<AudioClip>($"{PastaSFX}/{nomeArquivo}");
    }

    private static void AtualizarTodasCenas()
    {
        GameObject prefabSFX = AssetDatabase.LoadAssetAtPath<GameObject>(CaminhoPrefabSFX);
        AudioClip trilhaMenuEVitoria = AssetDatabase.LoadAssetAtPath<AudioClip>($"{PastaMusic}/trilha-sonora-OADE.ogg");

        for (int i = 0; i < CenasJogo.Length; i++)
        {
            string caminho = CenasJogo[i];
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(caminho) == null) continue;

            Scene cena = EditorSceneManager.OpenScene(caminho, OpenSceneMode.Single);

            // Garantir exatamente 1 instancia do SFXManager.prefab em todas as 7 cenas
            SFXManager[] antigos = UnityEngine.Object.FindObjectsByType<SFXManager>(FindObjectsInactive.Include);
            for (int a = 0; a < antigos.Length; a++)
            {
                UnityEngine.Object.DestroyImmediate(antigos[a].gameObject);
            }
            if (prefabSFX != null)
            {
                PrefabUtility.InstantiatePrefab(prefabSFX);
            }

            if (cena.name == "Menu" || cena.name == "VitoriaFinal")
            {
                GarantirMusicManagerCena(trilhaMenuEVitoria, 0.45f);
            }

            if (cena.name == "Menu")
            {
                AtualizarTextoInstrucoesMenu(cena);
            }
            else if (cena.name == "VitoriaFinal")
            {
                AtualizarTextoCreditosVitoria(cena);
            }

            EditorSceneManager.MarkSceneDirty(cena);
            EditorSceneManager.SaveScene(cena);
        }

        EditorSceneManager.OpenScene("Assets/Scenes/Ilha_01_Primavera.unity", OpenSceneMode.Single);
    }

    private static void GarantirMusicManagerCena(AudioClip clip, float volume)
    {
        GameObject existing = GameObject.Find("MusicManager");
        if (existing == null)
        {
            existing = new GameObject("MusicManager");
        }

        AudioSource src = existing.GetComponent<AudioSource>();
        if (src == null) src = existing.AddComponent<AudioSource>();

        src.clip = clip;
        src.loop = true;
        src.playOnAwake = true;
        src.spatialBlend = 0f;
        src.volume = volume;
    }

    private static void AtualizarTextoInstrucoesMenu(Scene cena)
    {
        Text txt = BuscarTextPorNome(cena, "TextoInstrucoes");
        if (txt == null)
        {
            Debug.LogWarning("[GeradorSFXComplementares] TextoInstrucoes não encontrado em Menu.unity");
            return;
        }

        txt.text =
            "• WASD / Setas : Mover o Alquimista\n" +
            "• 1 a 5 / Scroll / Clique na Hotbar : Trocar item (Picareta, Espada, Fruta, Poção de Vida, Elixir de Velocidade)\n" +
            "• Espaço / Clique Esquerdo : Minerar, Atacar ou Usar item equipado\n" +
            "• E : Colher Arbustos, abrir Bancada Alquímica ou Reparar Pontes\n" +
            "• F : Cura rápida (Poção +2 HP ou Fruta +1 HP)   |   Q : Elixir de Velocidade (+50% por 10s)\n" +
            "• ESC : Pausar / Fechar Bancada\n\n" +
            "OBJETIVO: Colete recursos, forje ferramentas, sele Fendas Elementais e conclua as 3 etapas + Fervura Final do Caldeirão nas 5 ilhas!";

        txt.resizeTextForBestFit = true;
        txt.resizeTextMinSize = 14;
        txt.resizeTextMaxSize = 22;
    }

    private static void AtualizarTextoCreditosVitoria(Scene cena)
    {
        Text txt = BuscarTextPorNome(cena, "TextoCreditos");
        if (txt == null)
        {
            Debug.LogWarning("[GeradorSFXComplementares] TextoCreditos não encontrado em VitoriaFinal.unity");
            return;
        }

        txt.text =
            "CRÉDITOS DA EQUIPE E ASSETS\n\n" +
            "Equipe:\n" +
            "• Ruan Gouveia, Jeferson F. S., [PREENCHER NOMES DOS DEMAIS INTEGRANTES]\n\n" +
            "Arte e Programação:\n" +
            "• Equipe O Alquimista das Estações (Unity 6 URP 2D)\n\n" +
            "Áudio / Trilhas:\n" +
            "• [PREENCHER CRÉDITO DAS TRILHAS/SFX]";

        txt.resizeTextForBestFit = true;
        txt.resizeTextMinSize = 14;
        txt.resizeTextMaxSize = 20;
    }

    private static Text BuscarTextPorNome(Scene cena, string nomeObj)
    {
        foreach (GameObject root in cena.GetRootGameObjects())
        {
            foreach (Text t in root.GetComponentsInChildren<Text>(true))
            {
                if (t.gameObject.name == nomeObj) return t;
            }
        }
        return null;
    }
}
