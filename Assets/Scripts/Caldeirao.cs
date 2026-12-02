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

    [Header("Etapa 1 — Base Herbal")]
    [SerializeField] private int _metaEtapa1Frutas = 4;
    [SerializeField] private int _metaEtapa1Madeiras = 4;

    [Header("Etapa 2 — Catalisador Mineral")]
    [SerializeField] private int _metaEtapa2Cristais = 4;
    [SerializeField] private int _metaEtapa2Pedras = 3;

    [Header("Etapa 3 — Essência da Estação")]
    [SerializeField] private int _metaEtapa3Essencias = 4;

    [Header("Ritual de Fervura Final")]
    [SerializeField] private float _duracaoFervura = 15f;

    [Header("Feedback Visual")]
    [SerializeField] private Color _corEntrega = new Color(0.88f, 0.72f, 1f, 1f);
    [SerializeField] private Color _corCompleta = new Color(1f, 0.94f, 0.55f, 1f);
    [SerializeField] private float _duracaoPulso = 0.35f;
    [SerializeField] private ParticleSystem _particulasBolhas;

    private int _etapaAtual = 1; // 1, 2, 3 (4 = Fervura/Concluída)
    private int _e1Frutas;
    private int _e1Madeiras;
    private int _e2Cristais;
    private int _e2Pedras;
    private int _e3Essencias;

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
            1 => "Etapa 1/3 — Base Herbal",
            2 => "Etapa 2/3 — Catalisador Mineral",
            _ => "Etapa 3/3 — Essência da Estação"
        };
    }

    public float ObterProgressoEtapa01()
    {
        if (_receitaConcluida) return 1f;
        if (_emFervuraFinal) return Mathf.Clamp01(1f - (_tempoRestanteFervura / Mathf.Max(0.1f, _duracaoFervura)));

        return _etapaAtual switch
        {
            1 => Mathf.Clamp01((float)(_e1Frutas + _e1Madeiras) / Mathf.Max(1, _metaEtapa1Frutas + _metaEtapa1Madeiras)),
            2 => Mathf.Clamp01((float)(_e2Cristais + _e2Pedras) / Mathf.Max(1, _metaEtapa2Cristais + _metaEtapa2Pedras)),
            _ => Mathf.Clamp01((float)_e3Essencias / Mathf.Max(1, _metaEtapa3Essencias))
        };
    }

    public void ObterRequisitosEtapa(out TipoIngrediente tipoA, out int atualA, out int metaA, out bool temB, out TipoIngrediente tipoB, out int atualB, out int metaB)
    {
        if (_etapaAtual == 1)
        {
            tipoA = TipoIngrediente.Fruta; atualA = _e1Frutas; metaA = _metaEtapa1Frutas;
            temB = true; tipoB = TipoIngrediente.Madeira; atualB = _e1Madeiras; metaB = _metaEtapa1Madeiras;
        }
        else if (_etapaAtual == 2)
        {
            tipoA = TipoIngrediente.Cristal; atualA = _e2Cristais; metaA = _metaEtapa2Cristais;
            temB = true; tipoB = TipoIngrediente.Pedra; atualB = _e2Pedras; metaB = _metaEtapa2Pedras;
        }
        else
        {
            tipoA = TipoIngrediente.Essencia; atualA = _e3Essencias; metaA = _metaEtapa3Essencias;
            temB = false; tipoB = TipoIngrediente.Fruta; atualB = 0; metaB = 0;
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
            1 => $"Etapa 1/3 — Base Herbal: Frutas {_e1Frutas}/{_metaEtapa1Frutas} | Madeira {_e1Madeiras}/{_metaEtapa1Madeiras}",
            2 => $"Etapa 2/3 — Catalisador Mineral: Cristais {_e2Cristais}/{_metaEtapa2Cristais} | Pedra {_e2Pedras}/{_metaEtapa2Pedras}",
            _ => $"Etapa 3/3 — Essência da Estação: Essência {_e3Essencias}/{_metaEtapa3Essencias}"
        };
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
            entregouAlgo |= EntregarItem(inventario, TipoIngrediente.Fruta, _metaEtapa1Frutas, ref _e1Frutas);
            entregouAlgo |= EntregarItem(inventario, TipoIngrediente.Madeira, _metaEtapa1Madeiras, ref _e1Madeiras);

            if (entregouAlgo && _e1Frutas >= _metaEtapa1Frutas && _e1Madeiras >= _metaEtapa1Madeiras)
            {
                _etapaAtual = 2;
                AtualizarCorBolhas(new Color(0.20f, 0.92f, 0.48f, 0.95f), new Color(0.45f, 1f, 0.65f, 0.95f), 10f);
                EfeitosVisuais2D.CriarBurstParticulas(transform.position + Vector3.up * 0.35f, new Color(0.25f, 0.95f, 0.55f, 1f), 20, 3.2f);
                EfeitosVisuais2D.CriarTextoFlutuante(transform.position + Vector3.up * 0.5f, "Etapa 1 Concluída!", new Color(0.45f, 1f, 0.62f, 1f));
                RecursoMineravel.EmitirAviso("Base Herbal pronta! Etapa 2: Catalisador Mineral (4 Cristais, 3 Pedras).");
                AcionarFeedbackVisual(new Color(0.75f, 1f, 0.80f, 1f), 1.18f, false);
                OnReceitaAlterada?.Invoke();
                return;
            }
        }
        else if (_etapaAtual == 2)
        {
            entregouAlgo |= EntregarItem(inventario, TipoIngrediente.Cristal, _metaEtapa2Cristais, ref _e2Cristais);
            entregouAlgo |= EntregarItem(inventario, TipoIngrediente.Pedra, _metaEtapa2Pedras, ref _e2Pedras);

            if (entregouAlgo && _e2Cristais >= _metaEtapa2Cristais && _e2Pedras >= _metaEtapa2Pedras)
            {
                _etapaAtual = 3;
                AtualizarCorBolhas(new Color(0.22f, 0.88f, 1f, 0.95f), new Color(0.65f, 0.98f, 1f, 0.95f), 13f);
                EfeitosVisuais2D.CriarBurstParticulas(transform.position + Vector3.up * 0.35f, new Color(0.28f, 0.92f, 1f, 1f), 22, 3.3f);
                EfeitosVisuais2D.CriarTextoFlutuante(transform.position + Vector3.up * 0.5f, "Etapa 2 Concluída!", new Color(0.35f, 0.95f, 1f, 1f));
                RecursoMineravel.EmitirAviso("Catalisador Mineral pronto! Etapa 3: traga 4 Essências Elementais!");
                AcionarFeedbackVisual(new Color(0.72f, 0.96f, 1f, 1f), 1.20f, false);
                OnReceitaAlterada?.Invoke();
                return;
            }
        }
        else if (_etapaAtual == 3)
        {
            entregouAlgo |= EntregarItem(inventario, TipoIngrediente.Essencia, _metaEtapa3Essencias, ref _e3Essencias);

            if (entregouAlgo && _e3Essencias >= _metaEtapa3Essencias)
            {
                IniciarFervuraFinal();
                return;
            }
        }

        if (!entregouAlgo) return;

        AcionarFeedbackVisual(_corEntrega, 1.14f, false);
        EfeitosVisuais2D.CriarBurstParticulas(transform.position + Vector3.up * 0.35f, new Color(1f, 0.85f, 0.30f, 1f), 14, 2.8f);
        EfeitosVisuais2D.CriarTextoFlutuante(transform.position + Vector3.up * 0.45f, "Entregue!", new Color(0.85f, 1f, 0.55f, 1f));
        OnReceitaAlterada?.Invoke();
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
