using UnityEngine;
using UnityEngine.Tilemaps;

[RequireComponent(typeof(CircleCollider2D), typeof(SpriteRenderer))]
public class ProjetilInimigo : MonoBehaviour
{
    [Header("Atributos do Projétil")]
    [SerializeField] private float _velocidade = 6.5f;
    [SerializeField] private int _dano = 1;
    [SerializeField] private float _tempoVida = 3f;
    [SerializeField] private float _velocidadeRotacao = 0f;
    [SerializeField] private Color _corParticula = Color.white;
    [SerializeField] private bool _destruirEmObstaculo = true;

    private Vector2 _direcao = Vector2.right;
    private float _tempoCriacao;

    private void Awake()
    {
        CircleCollider2D col = GetComponent<CircleCollider2D>();
        if (col != null) col.isTrigger = true;
    }

    private void Start()
    {
        _tempoCriacao = Time.time;
    }

    public void Inicializar(Vector2 direcao, int danoOverride = -1, float velocidadeOverride = -1f)
    {
        _direcao = direcao.sqrMagnitude > 0.001f ? direcao.normalized : Vector2.right;
        if (danoOverride > 0) _dano = danoOverride;
        if (velocidadeOverride > 0f) _velocidade = velocidadeOverride;

        if (Mathf.Approximately(_velocidadeRotacao, 0f))
        {
            float angulo = Mathf.Atan2(_direcao.y, _direcao.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0f, 0f, angulo);
        }
    }

    private void Update()
    {
        if (Time.time - _tempoCriacao >= _tempoVida)
        {
            Destroy(gameObject);
            return;
        }

        transform.position += (Vector3)(_direcao * (_velocidade * Time.deltaTime));
        if (!Mathf.Approximately(_velocidadeRotacao, 0f))
        {
            transform.Rotate(0f, 0f, _velocidadeRotacao * Time.deltaTime);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other == null) return;

        // Ignorar inimigos, fendas, outros projéteis e colisores de água/lava
        if (other.GetComponent<InimigoElemental>() != null ||
            other.GetComponent<FendaElemental>() != null ||
            other.GetComponent<ProjetilInimigo>() != null ||
            other.GetComponent<TilemapCollider2D>() != null ||
            other.GetComponent<CompositeCollider2D>() != null)
        {
            return;
        }

        if (other.CompareTag("Player") || other.GetComponent<PlayerVida>() != null)
        {
            PlayerVida playerVida = other.GetComponent<PlayerVida>() ?? PlayerVida.Instance;
            if (playerVida != null && !playerVida.EstaMorto)
            {
                playerVida.TomarDano(_dano);
            }
            EfeitosVisuais2D.CriarBurstParticulas(transform.position, _corParticula, 10, 2.4f);
            Destroy(gameObject);
            return;
        }

        if (_destruirEmObstaculo && !other.isTrigger &&
            (other.GetComponent<RecursoMineravel>() != null ||
             other.GetComponent<Caldeirao>() != null ||
             other.GetComponent<BancadaCraft>() != null))
        {
            EfeitosVisuais2D.CriarBurstParticulas(transform.position, _corParticula, 6, 1.8f);
            Destroy(gameObject);
        }
    }
}
