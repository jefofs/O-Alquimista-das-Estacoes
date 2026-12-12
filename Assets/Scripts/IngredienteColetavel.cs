using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class IngredienteColetavel : MonoBehaviour
{
    [SerializeField] private TipoIngrediente _tipo = TipoIngrediente.Fruta;
    [SerializeField] private int _valor = 1;
    [SerializeField] private float _amplitudeFlutuacao = 0.08f;
    [SerializeField] private float _frequenciaFlutuacao = 3.2f;
    [SerializeField] private float _duracaoSalto = 0.35f;
    [SerializeField] private float _alturaSalto = 0.55f;
    [SerializeField] private float _raioAtracao = 2.2f;
    [SerializeField] private float _velocidadeAtracao = 8.5f;

    private Vector3 _posicaoInicioSalto;
    private Vector3 _posicaoBase;
    private float _tempoSalto;
    private bool _emSalto = true;
    private float _faseAleatoria;
    private bool _coletado;
    private Transform _alvoPlayer;

    public TipoIngrediente Tipo => _tipo;

    private void Start()
    {
        if (_tipo == TipoIngrediente.Raiz)
        {
            SpriteRenderer sr = GetComponent<SpriteRenderer>();
            if (sr != null)
            {
                Sprite iconeSazonal = TemaEstacao.ObterIconeSazonal(sr.sprite);
                if (iconeSazonal != null) sr.sprite = iconeSazonal;
            }
        }

        _posicaoInicioSalto = transform.position;
        Vector2 deslocamento = Random.insideUnitCircle.normalized * Random.Range(0.28f, 0.55f);
        _posicaoBase = _posicaoInicioSalto + new Vector3(deslocamento.x, deslocamento.y, 0f);
        _faseAleatoria = Random.Range(0f, Mathf.PI * 2f);
        _tempoSalto = 0f;
        _emSalto = true;
    }

    private void Update()
    {
        if (_coletado) return;

        if (_emSalto)
        {
            _tempoSalto += Time.deltaTime;
            float t = Mathf.Clamp01(_tempoSalto / _duracaoSalto);
            Vector3 horizontal = Vector3.Lerp(_posicaoInicioSalto, _posicaoBase, t);
            float arcoY = Mathf.Sin(t * Mathf.PI) * _alturaSalto;
            transform.position = new Vector3(horizontal.x, horizontal.y + arcoY, 0f);

            if (t >= 1f)
            {
                _emSalto = false;
                transform.position = _posicaoBase;
            }
            return;
        }

        if (_alvoPlayer == null && PlayerVida.Instance != null)
        {
            _alvoPlayer = PlayerVida.Instance.transform;
        }

        if (_alvoPlayer != null)
        {
            float dist = Vector2.Distance(transform.position, _alvoPlayer.position);
            if (dist <= _raioAtracao)
            {
                float fator = Mathf.Lerp(1.6f, 0.6f, dist / _raioAtracao);
                transform.position = Vector3.MoveTowards(
                    transform.position,
                    _alvoPlayer.position,
                    _velocidadeAtracao * fator * Time.deltaTime
                );
                _posicaoBase = transform.position;

                if (dist <= 0.35f)
                {
                    Coletar(_alvoPlayer.gameObject);
                }
                return;
            }
        }

        float deslocamentoY = Mathf.Sin((Time.time * _frequenciaFlutuacao) + _faseAleatoria) * _amplitudeFlutuacao;
        transform.position = new Vector3(_posicaoBase.x, _posicaoBase.y + deslocamentoY, _posicaoBase.z);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (_coletado || _emSalto) return;

        bool ehPlayer = other.CompareTag("Player") || other.GetComponent<PlayerMovement>() != null;
        if (!ehPlayer) return;

        Coletar(other.gameObject);
    }

    private void Coletar(GameObject objetoPlayer)
    {
        if (_coletado) return;

        InventarioAlquimista inventario = InventarioAlquimista.Instance != null
            ? InventarioAlquimista.Instance
            : objetoPlayer.GetComponent<InventarioAlquimista>();

        if (inventario != null)
        {
            _coletado = true;
            inventario.Adicionar(_tipo, _valor);
            SFXManager.Instance?.TocarColeta();

            Color corFeedback = TemaEstacao.ObterCorIngrediente(_tipo);
            EfeitosVisuais2D.CriarBurstParticulas(transform.position, corFeedback, 7, 2.0f);
            EfeitosVisuais2D.CriarTextoIngredienteFlutuante(transform.position, _tipo, _valor);

            Destroy(gameObject);
        }
    }

    private static string ObterNomeFeedback(TipoIngrediente tipo)
    {
        return tipo switch
        {
            TipoIngrediente.Fruta => "Fruta",
            TipoIngrediente.Cristal => "Cristal",
            TipoIngrediente.Raiz => "Raiz",
            TipoIngrediente.Madeira => "Madeira",
            TipoIngrediente.Pedra => "Pedra",
            TipoIngrediente.Essencia => "Essência",
            _ => "Item"
        };
    }

    private static Color ObterCorFeedback(TipoIngrediente tipo)
    {
        return tipo switch
        {
            TipoIngrediente.Fruta => new Color(1f, 0.42f, 0.56f, 1f),
            TipoIngrediente.Cristal => new Color(0.32f, 0.96f, 1f, 1f),
            TipoIngrediente.Raiz => new Color(0.95f, 0.78f, 0.35f, 1f),
            TipoIngrediente.Madeira => new Color(0.90f, 0.64f, 0.36f, 1f),
            TipoIngrediente.Pedra => new Color(0.84f, 0.88f, 0.94f, 1f),
            TipoIngrediente.Essencia => new Color(0.92f, 0.45f, 1f, 1f),
            _ => Color.white
        };
    }
}
