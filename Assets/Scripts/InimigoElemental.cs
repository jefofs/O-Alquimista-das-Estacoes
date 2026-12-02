using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D), typeof(SpriteRenderer))]
public class InimigoElemental : MonoBehaviour
{
    [Header("Atributos do Inimigo")]
    [SerializeField] private int _vidaMaxima = 3;
    [SerializeField] private float _velocidade = 2.2f;
    [SerializeField] private int _dano = 1;
    [SerializeField] private float _raioDeteccao = 6f;
    [SerializeField] private float _tempoRecargaAtaque = 1.2f;
    [SerializeField] private float _forcaKnockback = 4.2f;
    [SerializeField] private GameObject _prefabDrop;
    [SerializeField] private int _quantidadeDrop = 1;

    private int _vidaAtual;
    private Rigidbody2D _rb;
    private SpriteRenderer _spriteRenderer;
    private Color _corOriginal;
    private Transform _alvoPlayer;
    private Vector2 _posicaoInicial;
    private Vector2 _pontoPatrulha;
    private float _proximoAtaquePermitido;
    private float _tempoFimKnockback;
    private float _proximaTrocaPatrulha;
    private Coroutine _rotinaPisca;
    private GameObject _barraVidaRaiz;
    private Transform _barraVidaPreenchimento;

    private void Awake()
    {
        _vidaAtual = Mathf.Max(1, _vidaMaxima);
        _rb = GetComponent<Rigidbody2D>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
        if (_spriteRenderer != null)
        {
            _corOriginal = _spriteRenderer.color;
        }
        _posicaoInicial = transform.position;
        _pontoPatrulha = _posicaoInicial;
        CriarBarraVidaDiscreta();
    }

    private void Start()
    {
        _posicaoInicial = transform.position;
        EscolherNovoPontoPatrulha();
        LocalizarPlayer();
    }

    private void FixedUpdate()
    {
        if (Time.time < _tempoFimKnockback)
        {
            _rb.linearVelocity = Vector2.Lerp(_rb.linearVelocity, Vector2.zero, 10f * Time.fixedDeltaTime);
            return;
        }

        if (_alvoPlayer == null)
        {
            LocalizarPlayer();
        }

        if (_alvoPlayer != null)
        {
            float distancia = Vector2.Distance(transform.position, _alvoPlayer.position);
            if (distancia <= _raioDeteccao)
            {
                Vector2 direcao = ((Vector2)_alvoPlayer.position - (Vector2)transform.position).normalized;
                _rb.linearVelocity = direcao * _velocidade;
                AtualizarFlip(direcao.x);
                return;
            }
        }

        ExecutarPatrulhaSimples();
    }

    private void ExecutarPatrulhaSimples()
    {
        if (Time.time >= _proximaTrocaPatrulha)
        {
            EscolherNovoPontoPatrulha();
        }

        Vector2 diferenca = _pontoPatrulha - (Vector2)transform.position;
        if (diferenca.sqrMagnitude <= 0.08f)
        {
            _rb.linearVelocity = Vector2.zero;
            return;
        }

        Vector2 dir = diferenca.normalized;
        _rb.linearVelocity = dir * (_velocidade * 0.45f);
        AtualizarFlip(dir.x);
    }

    private void EscolherNovoPontoPatrulha()
    {
        _pontoPatrulha = _posicaoInicial + (Random.insideUnitCircle * 1.4f);
        _proximaTrocaPatrulha = Time.time + Random.Range(2.2f, 3.8f);
    }

    private void AtualizarFlip(float dirX)
    {
        if (_spriteRenderer == null) return;
        if (dirX < -0.05f) _spriteRenderer.flipX = true;
        else if (dirX > 0.05f) _spriteRenderer.flipX = false;
    }

    private void LocalizarPlayer()
    {
        if (PlayerVida.Instance != null)
        {
            _alvoPlayer = PlayerVida.Instance.transform;
            return;
        }

        PlayerMovement pm = FindAnyObjectByType<PlayerMovement>();
        if (pm != null)
        {
            _alvoPlayer = pm.transform;
        }
    }

    public void ConfigurarVariante(Color tint, float velocidadeOverride)
    {
        _corOriginal = tint;
        if (_spriteRenderer == null) _spriteRenderer = GetComponent<SpriteRenderer>();
        if (_spriteRenderer != null) _spriteRenderer.color = tint;
        if (velocidadeOverride > 0f) _velocidade = velocidadeOverride;
    }

    public void ReceberDano(int dano, Vector2 direcaoEmpurrao, float multiplicadorKnockback = 1f)
    {
        if (_vidaAtual <= 0) return;

        int danoAplicado = Mathf.Max(1, dano);
        _vidaAtual = Mathf.Max(0, _vidaAtual - danoAplicado);
        AtualizarBarraVida();

        Vector2 dirKnock = direcaoEmpurrao.sqrMagnitude > 0.001f
            ? direcaoEmpurrao.normalized
            : Vector2.up;

        _rb.linearVelocity = dirKnock * (_forcaKnockback * Mathf.Max(0.5f, multiplicadorKnockback));
        _tempoFimKnockback = Time.time + 0.20f;

        Color corParticula = new Color(1f, 0.42f, 0.18f, 1f);
        EfeitosVisuais2D.CriarBurstParticulas(transform.position, corParticula, _vidaAtual <= 0 ? 16 : 8, _vidaAtual <= 0 ? 3.2f : 2.3f);
        EfeitosVisuais2D.CriarTextoFlutuante(transform.position, $"-{danoAplicado}", new Color(1f, 0.82f, 0.3f, 1f));

        if (_vidaAtual <= 0)
        {
            if (_prefabDrop != null)
            {
                int totalDrops = Mathf.Max(1, _quantidadeDrop);
                for (int i = 0; i < totalDrops; i++)
                {
                    Vector2 offset = totalDrops > 1 ? Random.insideUnitCircle * 0.45f : Vector2.zero;
                    Instantiate(_prefabDrop, transform.position + (Vector3)offset, _prefabDrop.transform.rotation);
                }
            }
            Destroy(gameObject);
            return;
        }

        if (_rotinaPisca != null)
        {
            StopCoroutine(_rotinaPisca);
        }
        _rotinaPisca = StartCoroutine(RotinaPiscarDano());
    }

    private IEnumerator RotinaPiscarDano()
    {
        if (_spriteRenderer != null) _spriteRenderer.color = Color.white;
        yield return new WaitForSeconds(0.07f);

        if (_spriteRenderer != null) _spriteRenderer.color = new Color(1f, 0.2f, 0.2f, 1f);
        yield return new WaitForSeconds(0.07f);

        if (_spriteRenderer != null) _spriteRenderer.color = _corOriginal;
        _rotinaPisca = null;
    }

    private void CriarBarraVidaDiscreta()
    {
        _barraVidaRaiz = new GameObject("BarraVidaSlime");
        _barraVidaRaiz.transform.SetParent(transform, false);
        _barraVidaRaiz.transform.localPosition = new Vector3(0f, 0.62f, 0f);

        Sprite spQuad = Sprite.Create(Texture2D.whiteTexture, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f), 4f);

        GameObject fundo = new GameObject("Fundo");
        fundo.transform.SetParent(_barraVidaRaiz.transform, false);
        fundo.transform.localScale = new Vector3(0.84f, 0.12f, 1f);
        SpriteRenderer srf = fundo.AddComponent<SpriteRenderer>();
        srf.sprite = spQuad;
        srf.color = new Color(0.08f, 0.04f, 0.04f, 0.85f);
        srf.sortingOrder = 6700;

        GameObject preench = new GameObject("Preenchimento");
        preench.transform.SetParent(_barraVidaRaiz.transform, false);
        preench.transform.localScale = new Vector3(0.76f, 0.07f, 1f);
        SpriteRenderer srp = preench.AddComponent<SpriteRenderer>();
        srp.sprite = spQuad;
        srp.color = new Color(1f, 0.34f, 0.22f, 1f);
        srp.sortingOrder = 6701;
        _barraVidaPreenchimento = preench.transform;

        _barraVidaRaiz.SetActive(false);
    }

    private void AtualizarBarraVida()
    {
        if (_barraVidaRaiz == null || _barraVidaPreenchimento == null) return;
        _barraVidaRaiz.SetActive(_vidaAtual < _vidaMaxima && _vidaAtual > 0);
        float pct = Mathf.Clamp01((float)_vidaAtual / _vidaMaxima);
        _barraVidaPreenchimento.localScale = new Vector3(0.76f * pct, 0.07f, 1f);
        _barraVidaPreenchimento.localPosition = new Vector3(-0.38f * (1f - pct), 0f, 0f);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        TentarCausarDanoAoPlayer(collision.gameObject);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        TentarCausarDanoAoPlayer(collision.gameObject);
    }

    private void TentarCausarDanoAoPlayer(GameObject objeto)
    {
        if (Time.time < _proximoAtaquePermitido) return;

        PlayerVida playerVida = objeto.GetComponent<PlayerVida>();
        if (playerVida == null && objeto.CompareTag("Player"))
        {
            playerVida = PlayerVida.Instance;
        }

        if (playerVida != null && !playerVida.EstaMorto)
        {
            _proximoAtaquePermitido = Time.time + _tempoRecargaAtaque;
            playerVida.TomarDano(_dano);
        }
    }
}
