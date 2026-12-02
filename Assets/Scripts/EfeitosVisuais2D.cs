using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public static class EfeitosVisuais2D
{
    private static Material _materialParticula;
    private static Font _fontePadrao;

    public static void CriarBurstParticulas(Vector3 posicao, Color cor, int quantidade = 10, float velocidade = 2.6f)
    {
        GameObject go = new GameObject("BurstParticulas2D");
        go.transform.position = new Vector3(posicao.x, posicao.y, 0f);

        ParticleSystem ps = go.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        var main = ps.main;
        main.duration = 0.5f;
        main.loop = false;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.25f, 0.48f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(velocidade * 0.45f, velocidade);
        main.startSize = new ParticleSystem.MinMaxCurve(0.10f, 0.20f);
        main.startColor = cor;
        main.gravityModifier = 0.35f;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.stopAction = ParticleSystemStopAction.Destroy;

        var emission = ps.emission;
        emission.enabled = true;
        emission.rateOverTime = 0f;
        emission.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)Mathf.Clamp(quantidade, 1, 40)) });

        var shape = ps.shape;
        shape.enabled = true;
        shape.shapeType = ParticleSystemShapeType.Circle;
        shape.radius = 0.18f;

        var sizeOverLifetime = ps.sizeOverLifetime;
        sizeOverLifetime.enabled = true;
        AnimationCurve curva = new AnimationCurve();
        curva.AddKey(0f, 1f);
        curva.AddKey(1f, 0f);
        sizeOverLifetime.size = new ParticleSystem.MinMaxCurve(1f, curva);

        ParticleSystemRenderer renderer = ps.GetComponent<ParticleSystemRenderer>();
        if (renderer != null)
        {
            renderer.material = ObterMaterialParticula();
            renderer.sortingOrder = 7000;
        }

        ps.Play();
    }

    public static void CriarTextoIngredienteFlutuante(Vector3 posicao, TipoIngrediente tipo, int quantidade)
    {
        string nome = TemaEstacao.ObterNomeIngrediente(tipo);
        Color cor = TemaEstacao.ObterCorIngrediente(tipo);
        CriarTextoFlutuante(posicao, $"+{quantidade} {nome}", cor);
    }

    public static void CriarTextoFlutuante(Vector3 posicao, string mensagem, Color cor)
    {
        GameObject go = new GameObject("TextoFlutuante2D");
        go.transform.position = new Vector3(posicao.x, posicao.y + 0.45f, 0f);

        Canvas canvas = go.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        canvas.sortingOrder = 8000;

        RectTransform rtCanvas = go.GetComponent<RectTransform>();
        rtCanvas.sizeDelta = new Vector2(280f, 50f);
        rtCanvas.localScale = Vector3.one * 0.012f;

        GameObject txtGo = new GameObject("Texto");
        txtGo.transform.SetParent(go.transform, false);
        RectTransform rtTxt = txtGo.AddComponent<RectTransform>();
        rtTxt.anchorMin = Vector2.zero;
        rtTxt.anchorMax = Vector2.one;
        rtTxt.offsetMin = Vector2.zero;
        rtTxt.offsetMax = Vector2.zero;

        Text txt = txtGo.AddComponent<Text>();
        if (_fontePadrao == null)
        {
            _fontePadrao = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        }
        txt.font = _fontePadrao;
        txt.fontSize = 26;
        txt.fontStyle = FontStyle.Bold;
        txt.alignment = TextAnchor.MiddleCenter;
        txt.horizontalOverflow = HorizontalWrapMode.Overflow;
        txt.verticalOverflow = VerticalWrapMode.Overflow;
        txt.color = cor;
        txt.text = mensagem;

        Outline outline = txtGo.AddComponent<Outline>();
        outline.effectColor = new Color(0f, 0f, 0f, 0.9f);
        outline.effectDistance = new Vector2(1.8f, -1.8f);

        TextoFlutuanteComportamento comp = go.AddComponent<TextoFlutuanteComportamento>();
        comp.Inicializar(txt);
    }

    public static void IniciarAnimacaoSurgimento(GameObject alvo, float escalaInicial, float escalaOvershoot, float duracao, Color corParticula)
    {
        if (alvo == null) return;
        AnimacaoSurgimento2D anim = alvo.GetComponent<AnimacaoSurgimento2D>();
        if (anim == null) anim = alvo.AddComponent<AnimacaoSurgimento2D>();
        anim.Iniciar(escalaInicial, escalaOvershoot, duracao, corParticula);
    }

    private static Material ObterMaterialParticula()
    {
        if (_materialParticula != null) return _materialParticula;

        Shader shader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
        if (shader == null) shader = Shader.Find("Sprites/Default");
        _materialParticula = new Material(shader);
        return _materialParticula;
    }
}

public class AnimacaoSurgimento2D : MonoBehaviour
{
    public void Iniciar(float escalaInicial, float escalaOvershoot, float duracao, Color corParticula)
    {
        StopAllCoroutines();
        StartCoroutine(RotinaSurgir(escalaInicial, escalaOvershoot, duracao, corParticula));
    }

    private IEnumerator RotinaSurgir(float escalaInicial, float escalaOvershoot, float duracao, Color corParticula)
    {
        Vector3 escalaFinal = transform.localScale;
        AnimacaoProcedural2D animProc = GetComponent<AnimacaoProcedural2D>();
        bool estavaAtivo = animProc != null && animProc.enabled;
        if (animProc != null) animProc.enabled = false;

        EfeitosVisuais2D.CriarBurstParticulas(transform.position, corParticula, 12, 2.2f);

        float tPico = duracao * 0.72f;
        float tAssentar = duracao * 0.28f;
        float t = 0f;

        while (t < tPico)
        {
            t += Time.deltaTime;
            float p = Mathf.Clamp01(t / tPico);
            float f = Mathf.Lerp(escalaInicial, escalaOvershoot, p);
            transform.localScale = escalaFinal * f;
            yield return null;
        }

        t = 0f;
        while (t < tAssentar)
        {
            t += Time.deltaTime;
            float p = Mathf.Clamp01(t / tAssentar);
            float f = Mathf.Lerp(escalaOvershoot, 1f, p);
            transform.localScale = escalaFinal * f;
            yield return null;
        }

        transform.localScale = escalaFinal;
        if (animProc != null && estavaAtivo) animProc.enabled = true;
    }
}

public class TextoFlutuanteComportamento : MonoBehaviour
{
    private Text _texto;
    private Color _corInicial;
    private float _tempo;
    private const float Duracao = 0.85f;

    public void Inicializar(Text texto)
    {
        _texto = texto;
        if (_texto != null) _corInicial = _texto.color;
    }

    private void Update()
    {
        _tempo += Time.deltaTime;
        transform.position += Vector3.up * (1.15f * Time.deltaTime);

        if (_texto != null)
        {
            float alpha = Mathf.Clamp01(1f - (_tempo / Duracao));
            _texto.color = new Color(_corInicial.r, _corInicial.g, _corInicial.b, alpha);
        }

        if (_tempo >= Duracao)
        {
            Destroy(gameObject);
        }
    }
}
