using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Collider2D), typeof(SpriteRenderer))]
public class RecursoMineravel : MonoBehaviour
{
    public static event Action<string> OnAvisoJogador;

    [SerializeField] private int _vidaMaxima = 3;
    [SerializeField] private bool _precisaPicareta = false;
    [SerializeField] private GameObject _prefabDrop;
    [SerializeField] private int _quantidadeDrop = 2;
    [SerializeField] private string _nomeRecurso = "Recurso";
    [SerializeField] private Color _corParticula = new Color(0.75f, 0.65f, 0.45f, 1f);

    private int _vidaAtual;
    private SpriteRenderer _spriteRenderer;
    private Color _corOriginal;
    private Vector3 _posicaoInicial;
    private Coroutine _rotinaFeedback;

    public string NomeRecurso => _nomeRecurso;
    public bool PrecisaPicareta => _precisaPicareta;

    public static void EmitirAviso(string mensagem)
    {
        OnAvisoJogador?.Invoke(mensagem);
    }

    private void Awake()
    {
        _vidaAtual = Mathf.Max(1, _vidaMaxima);
        _spriteRenderer = GetComponent<SpriteRenderer>();
        if (_spriteRenderer != null)
        {
            _corOriginal = _spriteRenderer.color;
        }
        _posicaoInicial = transform.position;
    }

    private void Start()
    {
        _posicaoInicial = transform.position;
    }

    public void ReceberGolpe(int dano, bool picaretaEquipada, bool possuiPicareta = false)
    {
        if (_precisaPicareta && !picaretaEquipada)
        {
            AcionarFeedback(false);
            EfeitosVisuais2D.CriarBurstParticulas(transform.position, new Color(0.85f, 0.85f, 0.85f, 1f), 5, 1.8f);
            string msg = possuiPicareta
                ? "Equipe a Picareta [1] para minerar Cristais!"
                : "Forje a Picareta na Bancada! (3 Madeiras, 2 Pedras)";
            OnAvisoJogador?.Invoke(msg);
            return;
        }

        int danoAplicado = Mathf.Max(1, dano);
        _vidaAtual -= danoAplicado;
        SFXManager.Instance?.TocarMinerar();

        Color corEfeito = ObterCorParticulaEfetiva();
        EfeitosVisuais2D.CriarBurstParticulas(transform.position, corEfeito, _vidaAtual <= 0 ? 16 : 8, _vidaAtual <= 0 ? 3.1f : 2.3f);

        if (_vidaAtual <= 0)
        {
            DroparRecursos();
            Destroy(gameObject);
            return;
        }

        AcionarFeedback(true);
    }

    private Color ObterCorParticulaEfetiva()
    {
        if (_corParticula.a > 0.01f) return _corParticula;
        if (_nomeRecurso == "Arvore") return new Color(0.58f, 0.36f, 0.16f, 1f);
        if (_nomeRecurso == "Rocha") return new Color(0.62f, 0.65f, 0.70f, 1f);
        if (_nomeRecurso == "Cristal") return new Color(0.18f, 0.92f, 1f, 1f);
        if (_nomeRecurso == "Raiz") return new Color(0.95f, 0.78f, 0.25f, 1f);
        return Color.white;
    }

    private void DroparRecursos()
    {
        if (_prefabDrop == null) return;

        for (int i = 0; i < _quantidadeDrop; i++)
        {
            Vector2 offset = UnityEngine.Random.insideUnitCircle * 0.55f;
            Vector3 posDrop = _posicaoInicial + new Vector3(offset.x, offset.y, 0f);
            Instantiate(_prefabDrop, posDrop, _prefabDrop.transform.rotation);
        }
    }

    private void AcionarFeedback(bool piscarBranco)
    {
        if (_rotinaFeedback != null)
        {
            StopCoroutine(_rotinaFeedback);
            transform.position = _posicaoInicial;
            if (_spriteRenderer != null) _spriteRenderer.color = _corOriginal;
        }
        _rotinaFeedback = StartCoroutine(RotinaTremorEPiscar(piscarBranco));
    }

    private IEnumerator RotinaTremorEPiscar(bool piscarBranco)
    {
        float duracao = 0.1f;
        float t = 0f;

        if (piscarBranco && _spriteRenderer != null)
        {
            _spriteRenderer.color = new Color(1.4f, 1.4f, 1.4f, 1f);
        }

        while (t < duracao)
        {
            t += Time.deltaTime;
            Vector2 shake = UnityEngine.Random.insideUnitCircle * 0.08f;
            transform.position = _posicaoInicial + new Vector3(shake.x, shake.y, 0f);
            yield return null;
        }

        transform.position = _posicaoInicial;
        if (_spriteRenderer != null)
        {
            _spriteRenderer.color = _corOriginal;
        }
        _rotinaFeedback = null;
    }
}
