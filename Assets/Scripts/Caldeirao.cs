using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Collider2D), typeof(SpriteRenderer))]
public class Caldeirao : MonoBehaviour
{
    public static Caldeirao Instance { get; private set; }

    public static event Action OnReceitaAlterada;
    public static event Action OnReceitaCompleta;

    [Header("Estação")]
    [SerializeField] private string _nomeEstacao = "Ilha 1/5 • Primavera";

    [Header("Etapa 1")]
    [SerializeField] private string _tituloEtapa1 = "Etapa 1/3 — Base Herbal";
    [SerializeField] private TipoIngrediente _e1TipoA = TipoIngrediente.Fruta;
    [SerializeField] private int _e1MetaA = 4;
    [SerializeField] private bool _e1TemB = true;
    [SerializeField] private TipoIngrediente _e1TipoB = TipoIngrediente.Madeira;
    [SerializeField] private int _e1MetaB = 4;

    [Header("Etapa 2")]
    [SerializeField] private string _tituloEtapa2 = "Etapa 2/3 — Catalisador Mineral";
    [SerializeField] private TipoIngrediente _e2TipoA = TipoIngrediente.Cristal;
    [SerializeField] private int _e2MetaA = 4;
    [SerializeField] private bool _e2TemB = true;
    [SerializeField] private TipoIngrediente _e2TipoB = TipoIngrediente.Pedra;
    [SerializeField] private int _e2MetaB = 3;

    [Header("Etapa 3")]
    [SerializeField] private string _tituloEtapa3 = "Etapa 3/3 — Essência da Estação";
    [SerializeField] private TipoIngrediente _e3TipoA = TipoIngrediente.Essencia;
    [SerializeField] private int _e3MetaA = 4;
    [SerializeField] private bool _e3TemB = false;
    [SerializeField] private TipoIngrediente _e3TipoB = TipoIngrediente.Fruta;
    [SerializeField] private int _e3MetaB = 0;

    [Header("Ritual de Fervura Final")]
    [SerializeField] private float _duracaoFervura = 15f;

    [Header("Feedback Visual")]
    [SerializeField] private Color _corEntrega = new Color(0.88f, 0.72f, 1f, 1f);
    [SerializeField] private Color _corCompleta = new Color(1f, 0.94f, 0.55f, 1f);
    [SerializeField] private float _duracaoPulso = 0.35f;
    [SerializeField] private ParticleSystem _particulasBolhas;

    private int _etapaAtual = 1; // 1, 2, 3 (4 = Fervura/Concluída)
    private int _e1AtualA;
    private int _e1AtualB;
    private int _e2AtualA;
    private int _e2AtualB;
    private int _e3AtualA;
    private int _e3AtualB;

    private bool _emFervuraFinal;
    private float _tempoRestanteFervura;
    private bool _receitaConcluida;

    private SpriteRenderer _spriteRenderer;
    private Color _corOriginal;
    private Vector3 _escalaOriginal;
    private Coroutine _rotinaFeedback;

    public string NomeEstacao => _nomeEstacao;
    public int EtapaAtual => _etapaAtual;
    public bool EmFervuraFinal => _emFervuraFinal;
    public float TempoRestanteFervura => _tempoRestanteFervura;
    public float DuracaoFervura => _duracaoFervura;
    public bool ReceitaConcluida => _receitaConcluida;

    public string ObterTituloEtapa()
    {
        if (_receitaConcluida) return "Ilha Purificada!";
        if (_emFervuraFinal) return $"Fervura Final... {Mathf.CeilToInt(_tempoRestanteFervura)}s";
        return _etapaAtual switch
        {
            1 => _tituloEtapa1,
            2 => _tituloEtapa2,
            _ => _tituloEtapa3
        };
    }

    public float ObterProgressoEtapa01()
    {
        if (_receitaConcluida) return 1f;
        if (_emFervuraFinal) return Mathf.Clamp01(1f - (_tempoRestanteFervura / Mathf.Max(0.1f, _duracaoFervura)));

        return _etapaAtual switch
        {
            1 => Mathf.Clamp01((float)(_e1AtualA + (_e1TemB ? _e1AtualB : 0)) / Mathf.Max(1, _e1MetaA + (_e1TemB ? _e1MetaB : 0))),
            2 => Mathf.Clamp01((float)(_e2AtualA + (_e2TemB ? _e2AtualB : 0)) / Mathf.Max(1, _e2MetaA + (_e2TemB ? _e2MetaB : 0))),
            _ => Mathf.Clamp01((float)(_e3AtualA + (_e3TemB ? _e3AtualB : 0)) / Mathf.Max(1, _e3MetaA + (_e3TemB ? _e3MetaB : 0)))
        };
    }

    public void ObterRequisitosEtapa(out TipoIngrediente tipoA, out int atualA, out int metaA, out bool temB, out TipoIngrediente tipoB, out int atualB, out int metaB)
    {
        if (_etapaAtual == 1)
        {
            tipoA = _e1TipoA; atualA = _e1AtualA; metaA = _e1MetaA;
            temB = _e1TemB; tipoB = _e1TipoB; atualB = _e1AtualB; metaB = _e1MetaB;
        }
        else if (_etapaAtual == 2)
        {
            tipoA = _e2TipoA; atualA = _e2AtualA; metaA = _e2MetaA;
            temB = _e2TemB; tipoB = _e2TipoB; atualB = _e2AtualB; metaB = _e2MetaB;
        }
        else
        {
            tipoA = _e3TipoA; atualA = _e3AtualA; metaA = _e3MetaA;
            temB = _e3TemB; tipoB = _e3TipoB; atualB = _e3AtualB; metaB = _e3MetaB;
        }
    }

    private void Awake()
    {
        Instance = this;
        _spriteRenderer = GetComponent<SpriteRenderer>();
        if (_spriteRenderer != null) _corOriginal = _spriteRenderer.color;
        _escalaOriginal = transform.localScale;
        if (_particulasBolhas == null)
        {
            _particulasBolhas = GetComponentInChildren<ParticleSystem>();
        }
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    private void Update()
    {
        if (!_emFervuraFinal || _receitaConcluida) return;

        _tempoRestanteFervura = Mathf.Max(0f, _tempoRestanteFervura - Time.deltaTime);

        // Pulso dourado suave durante a fervura final
        float pulso = 1f + (Mathf.Sin(Time.time * 8f) * 0.06f);
        transform.localScale = _escalaOriginal * pulso;

        if (_tempoRestanteFervura <= 0f)
        {
            FinalizarPurificacao();
        }
    }

    public string ObterTextoEtapaHUD()
    {
        if (_receitaConcluida)
        {
            return "Receita Completa! Ilha Purificada!";
        }

        if (_emFervuraFinal)
        {
            int seg = Mathf.CeilToInt(_tempoRestanteFervura);
            return $"FERVURA FINAL -> Purificando a Ilha... {seg}s";
        }

        return _etapaAtual switch
        {
            1 => $"{_tituloEtapa1}: {FormatarProgresso(_e1TipoA, _e1AtualA, _e1MetaA, _e1TemB, _e1TipoB, _e1AtualB, _e1MetaB)}",
            2 => $"{_tituloEtapa2}: {FormatarProgresso(_e2TipoA, _e2AtualA, _e2MetaA, _e2TemB, _e2TipoB, _e2AtualB, _e2MetaB)}",
            _ => $"{_tituloEtapa3}: {FormatarProgresso(_e3TipoA, _e3AtualA, _e3MetaA, _e3TemB, _e3TipoB, _e3AtualB, _e3MetaB)}"
        };
    }

    private static string FormatarProgresso(TipoIngrediente tipoA, int atualA, int metaA, bool temB, TipoIngrediente tipoB, int atualB, int metaB)
    {
        string nomeA = TemaEstacao.ObterNomeIngrediente(tipoA);
        if (!temB || metaB <= 0) return $"{nomeA} {atualA}/{metaA}";
        string nomeB = TemaEstacao.ObterNomeIngrediente(tipoB);
        return $"{nomeA} {atualA}/{metaA} | {nomeB} {atualB}/{metaB}";
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (_receitaConcluida || _emFervuraFinal) return;

        bool ehPlayer = other.CompareTag("Player") || other.GetComponent<PlayerMovement>() != null;
        if (!ehPlayer) return;

        InventarioAlquimista inventario = InventarioAlquimista.Instance != null
            ? InventarioAlquimista.Instance
            : other.GetComponent<InventarioAlquimista>();

        if (inventario == null) return;

        bool entregouAlgo = false;

        if (_etapaAtual == 1)
        {
            entregouAlgo |= EntregarItem(inventario, _e1TipoA, _e1MetaA, ref _e1AtualA);
            if (_e1TemB)
            {
                entregouAlgo |= EntregarItem(inventario, _e1TipoB, _e1MetaB, ref _e1AtualB);
            }

            bool concluiu1 = _e1AtualA >= _e1MetaA && (!_e1TemB || _e1AtualB >= _e1MetaB);
            if (entregouAlgo && concluiu1)
            {
                _etapaAtual = 2;
                SFXManager.Instance?.TocarCaldeirao();
                AtualizarCorBolhas(new Color(0.20f, 0.92f, 0.48f, 0.95f), new Color(0.45f, 1f, 0.65f, 0.95f), 10f);
                EfeitosVisuais2D.CriarBurstParticulas(transform.position + Vector3.up * 0.35f, new Color(0.25f, 0.95f, 0.55f, 1f), 20, 3.2f);
                EfeitosVisuais2D.CriarTextoFlutuante(transform.position + Vector3.up * 0.5f, "Etapa 1 Concluída!", new Color(0.45f, 1f, 0.62f, 1f));
                RecursoMineravel.EmitirAviso($"Etapa 1 concluída! {_tituloEtapa2}: {FormatarRequisitos(_e2TipoA, _e2MetaA, _e2TemB, _e2TipoB, _e2MetaB)}.");
                AcionarFeedbackVisual(new Color(0.75f, 1f, 0.80f, 1f), 1.18f, false);
                OnReceitaAlterada?.Invoke();
                return;
            }
        }
        else if (_etapaAtual == 2)
        {
            entregouAlgo |= EntregarItem(inventario, _e2TipoA, _e2MetaA, ref _e2AtualA);
            if (_e2TemB)
            {
                entregouAlgo |= EntregarItem(inventario, _e2TipoB, _e2MetaB, ref _e2AtualB);
            }

            bool concluiu2 = _e2AtualA >= _e2MetaA && (!_e2TemB || _e2AtualB >= _e2MetaB);
            if (entregouAlgo && concluiu2)
            {
                _etapaAtual = 3;
                SFXManager.Instance?.TocarCaldeirao();
                AtualizarCorBolhas(new Color(0.22f, 0.88f, 1f, 0.95f), new Color(0.65f, 0.98f, 1f, 0.95f), 13f);
                EfeitosVisuais2D.CriarBurstParticulas(transform.position + Vector3.up * 0.35f, new Color(0.28f, 0.92f, 1f, 1f), 22, 3.3f);
                EfeitosVisuais2D.CriarTextoFlutuante(transform.position + Vector3.up * 0.5f, "Etapa 2 Concluída!", new Color(0.35f, 0.95f, 1f, 1f));
                RecursoMineravel.EmitirAviso($"Etapa 2 concluída! {_tituloEtapa3}: {FormatarRequisitos(_e3TipoA, _e3MetaA, _e3TemB, _e3TipoB, _e3MetaB)}!");
                AcionarFeedbackVisual(new Color(0.72f, 0.96f, 1f, 1f), 1.20f, false);
                OnReceitaAlterada?.Invoke();
                return;
            }
        }
        else if (_etapaAtual == 3)
        {
            entregouAlgo |= EntregarItem(inventario, _e3TipoA, _e3MetaA, ref _e3AtualA);
            if (_e3TemB)
            {
                entregouAlgo |= EntregarItem(inventario, _e3TipoB, _e3MetaB, ref _e3AtualB);
            }

            bool concluiu3 = _e3AtualA >= _e3MetaA && (!_e3TemB || _e3AtualB >= _e3MetaB);
            if (entregouAlgo && concluiu3)
            {
                SFXManager.Instance?.TocarCaldeirao();
                IniciarFervuraFinal();
                return;
            }
        }

        if (!entregouAlgo) return;

        SFXManager.Instance?.TocarCaldeirao();
        AcionarFeedbackVisual(_corEntrega, 1.14f, false);
        EfeitosVisuais2D.CriarBurstParticulas(transform.position + Vector3.up * 0.35f, new Color(1f, 0.85f, 0.30f, 1f), 14, 2.8f);
        EfeitosVisuais2D.CriarTextoFlutuante(transform.position + Vector3.up * 0.45f, "Entregue!", new Color(0.85f, 1f, 0.55f, 1f));
        OnReceitaAlterada?.Invoke();
    }

    private static string FormatarRequisitos(TipoIngrediente tipoA, int metaA, bool temB, TipoIngrediente tipoB, int metaB)
    {
        string nomeA = TemaEstacao.ObterNomeIngrediente(tipoA);
        if (!temB || metaB <= 0) return $"{metaA} {nomeA}";
        string nomeB = TemaEstacao.ObterNomeIngrediente(tipoB);
        return $"{metaA} {nomeA}, {metaB} {nomeB}";
    }

    private bool EntregarItem(InventarioAlquimista inv, TipoIngrediente tipo, int meta, ref int entregueAtual)
    {
        int falta = Mathf.Max(0, meta - entregueAtual);
        if (falta <= 0) return false;

        int qtd = inv.ConsumirAte(tipo, falta);
        if (qtd > 0)
        {
            entregueAtual += qtd;
            return true;
        }
        return false;
    }

    private void IniciarFervuraFinal()
    {
        _emFervuraFinal = true;
        _tempoRestanteFervura = _duracaoFervura;
        AtualizarCorBolhas(new Color(1f, 0.86f, 0.22f, 1f), new Color(1f, 0.96f, 0.65f, 1f), 22f);

        if (_spriteRenderer != null) _spriteRenderer.color = _corCompleta;
        EfeitosVisuais2D.CriarBurstParticulas(transform.position + Vector3.up * 0.35f, new Color(1f, 0.88f, 0.25f, 1f), 28, 3.8f);
        EfeitosVisuais2D.CriarTextoFlutuante(transform.position + Vector3.up * 0.55f, "FERVURA FINAL!", new Color(1f, 0.92f, 0.32f, 1f));
        RecursoMineravel.EmitirAviso($"Ritual iniciado! Resista por {Mathf.CeilToInt(_duracaoFervura)}s enquanto a ilha é purificada!");
        OnReceitaAlterada?.Invoke();
    }

    private void FinalizarPurificacao()
    {
        _emFervuraFinal = false;
        _receitaConcluida = true;
        transform.localScale = _escalaOriginal;
        EfeitosVisuais2D.CriarBurstParticulas(transform.position + Vector3.up * 0.35f, new Color(1f, 0.92f, 0.32f, 1f), 32, 4.2f);
        Debug.Log("RECEITA COMPLETA! Ilha purificada!");
        OnReceitaAlterada?.Invoke();
        OnReceitaCompleta?.Invoke();
    }

    private void AtualizarCorBolhas(Color corA, Color corB, float taxaEmissao)
    {
        if (_particulasBolhas == null) return;
        var main = _particulasBolhas.main;
        main.startColor = new ParticleSystem.MinMaxGradient(corA, corB);
        var emission = _particulasBolhas.emission;
        emission.rateOverTime = taxaEmissao;
    }

    private void AcionarFeedbackVisual(Color corAlvo, float multiplicadorEscala, bool manterCorFinal)
    {
        if (_rotinaFeedback != null) StopCoroutine(_rotinaFeedback);
        _rotinaFeedback = StartCoroutine(RotinaPulso(corAlvo, multiplicadorEscala, manterCorFinal));
    }

    private IEnumerator RotinaPulso(Color corAlvo, float multiplicadorEscala, bool manterCorFinal)
    {
        if (_spriteRenderer != null) _spriteRenderer.color = corAlvo;

        Vector3 escalaPico = _escalaOriginal * multiplicadorEscala;
        float metade = _duracaoPulso * 0.5f;
        float t = 0f;

        while (t < metade)
        {
            t += Time.deltaTime;
            transform.localScale = Vector3.Lerp(_escalaOriginal, escalaPico, t / metade);
            yield return null;
        }

        t = 0f;
        while (t < metade)
        {
            t += Time.deltaTime;
            transform.localScale = Vector3.Lerp(escalaPico, _escalaOriginal, t / metade);
            yield return null;
        }

        transform.localScale = _escalaOriginal;
        if (_spriteRenderer != null && !manterCorFinal)
        {
            _spriteRenderer.color = _corOriginal;
        }
        _rotinaFeedback = null;
    }
}
