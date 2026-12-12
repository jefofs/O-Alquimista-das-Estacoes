using System.Collections;
using UnityEngine;

public enum ComportamentoInimigo
{
    CorpoACorpo,
    InvestidaDash,
    ArqueiroProjetil,
    EspectroGelo,
    ChefeMagma
}

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D), typeof(SpriteRenderer))]
public class InimigoElemental : MonoBehaviour
{
    private enum EstadoEspecial
    {
        Nenhum,
        Telegrafando,
        Executando
    }

    [Header("Atributos do Inimigo")]
    [SerializeField] private int _vidaMaxima = 3;
    [SerializeField] private float _velocidade = 2.2f;
    [SerializeField] private int _dano = 1;
    [SerializeField] private float _raioDeteccao = 6f;
    [SerializeField] private float _tempoRecargaAtaque = 1.2f;
    [SerializeField] private float _forcaKnockback = 4.2f;
    [SerializeField] private GameObject _prefabDrop;
    [SerializeField] private int _quantidadeDrop = 1;

    [Header("Comportamento Sazonal")]
    [SerializeField] private ComportamentoInimigo _comportamento = ComportamentoInimigo.CorpoACorpo;
    [SerializeField] private GameObject _prefabProjetil;
    [SerializeField] private float _distanciaAtaqueEspecial = 5.2f;
    [SerializeField] private float _cooldownEspecial = 2.2f;
    [SerializeField] private float _velocidadeDash = 9.5f;
    [SerializeField] private float _duracaoTelegraph = 0.5f;
    [SerializeField] private float _duracaoDash = 0.35f;
    [SerializeField] private float _multiplicadorLentidao = 0.6f;
    [SerializeField] private float _duracaoLentidao = 2.5f;
    [SerializeField] private int _quantidadeProjeteisRadial = 6;

    private int _vidaAtual;
    private Rigidbody2D _rb;
    private SpriteRenderer _spriteRenderer;
    private AnimadorSprite2D _animador;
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

    private EstadoEspecial _estadoEspecial = EstadoEspecial.Nenhum;
    private float _fimEstadoEspecial;
    private float _proximoEspecial;
    private Vector2 _direcaoEspecial;

    private void Awake()
    {
        _vidaAtual = Mathf.Max(1, _vidaMaxima);
        _rb = GetComponent<Rigidbody2D>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _animador = GetComponent<AnimadorSprite2D>();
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
        _proximoEspecial = Time.time + Random.Range(0.8f, 1.5f);
        EscolherNovoPontoPatrulha();
        LocalizarPlayer();
    }

    private void FixedUpdate()
    {
        if (Time.time < _tempoFimKnockback && _estadoEspecial != EstadoEspecial.Executando)
        {
            _rb.linearVelocity = Vector2.Lerp(_rb.linearVelocity, Vector2.zero, 10f * Time.fixedDeltaTime);
            return;
        }

        if (_alvoPlayer == null)
        {
            LocalizarPlayer();
        }

        if (_estadoEspecial != EstadoEspecial.Nenhum)
        {
            AtualizarEstadoEspecial();
            return;
        }

        if (_alvoPlayer != null)
        {
            float distancia = Vector2.Distance(transform.position, _alvoPlayer.position);
            if (distancia <= _raioDeteccao)
            {
                Vector2 direcao = ((Vector2)_alvoPlayer.position - (Vector2)transform.position).normalized;
                ProcessarComportamentoPerseguicao(direcao, distancia);
                return;
            }
        }

        ExecutarPatrulhaSimples();
    }

    private void ProcessarComportamentoPerseguicao(Vector2 direcao, float distancia)
    {
        switch (_comportamento)
        {
            case ComportamentoInimigo.InvestidaDash:
                if (distancia <= _distanciaAtaqueEspecial && Time.time >= _proximoEspecial)
                {
                    IniciarTelegraph(direcao, _duracaoTelegraph);
                    return;
                }
                _rb.linearVelocity = direcao * _velocidade;
                AtualizarFlip(direcao.x);
                break;

            case ComportamentoInimigo.ArqueiroProjetil:
                if (distancia <= _distanciaAtaqueEspecial && Time.time >= _proximoEspecial && _prefabProjetil != null)
                {
                    IniciarTelegraph(direcao, Mathf.Min(0.35f, _duracaoTelegraph));
                    return;
                }
                if (distancia > _distanciaAtaqueEspecial)
                {
                    _rb.linearVelocity = direcao * _velocidade;
                }
                else if (distancia < 2.8f)
                {
                    _rb.linearVelocity = -direcao * (_velocidade * 0.55f);
                }
                else
                {
                    _rb.linearVelocity = Vector2.zero;
                }
                AtualizarFlip(direcao.x);
                break;

            case ComportamentoInimigo.ChefeMagma:
                if (distancia <= _distanciaAtaqueEspecial && Time.time >= _proximoEspecial && _prefabProjetil != null)
                {
                    IniciarTelegraph(direcao, _duracaoTelegraph);
                    return;
                }
                _rb.linearVelocity = direcao * _velocidade;
                AtualizarFlip(direcao.x);
                break;

            case ComportamentoInimigo.EspectroGelo:
            case ComportamentoInimigo.CorpoACorpo:
            default:
                _rb.linearVelocity = direcao * _velocidade;
                AtualizarFlip(direcao.x);
                break;
        }
    }

    private void IniciarTelegraph(Vector2 direcao, float duracao)
    {
        _estadoEspecial = EstadoEspecial.Telegrafando;
        _fimEstadoEspecial = Time.time + Mathf.Max(0.15f, duracao);
        _direcaoEspecial = direcao.sqrMagnitude > 0.001f ? direcao.normalized : Vector2.down;
        _rb.linearVelocity = Vector2.zero;
        AtualizarFlip(_direcaoEspecial.x);
        if (_animador != null && _comportamento == ComportamentoInimigo.InvestidaDash)
        {
            _animador.AtivarFrameAcao(Mathf.Max(0.15f, duracao) + _duracaoDash);
        }
    }

    private void AtualizarEstadoEspecial()
    {
        if (_estadoEspecial == EstadoEspecial.Telegrafando)
        {
            _rb.linearVelocity = Vector2.zero;
            if (_spriteRenderer != null && _rotinaPisca == null)
            {
                Color corTele = _comportamento == ComportamentoInimigo.ChefeMagma
                    ? new Color(1f, 0.58f, 0.14f, 1f)
                    : new Color(1f, 0.94f, 0.30f, 1f);
                _spriteRenderer.color = Mathf.PingPong(Time.time * 14f, 1f) > 0.5f ? corTele : _corOriginal;
            }

            if (Time.time >= _fimEstadoEspecial)
            {
                ExecutarAcaoEspecial();
            }
            return;
        }

        if (_estadoEspecial == EstadoEspecial.Executando)
        {
            _rb.linearVelocity = _direcaoEspecial * _velocidadeDash;
            if (Time.time >= _fimEstadoEspecial)
            {
                _estadoEspecial = EstadoEspecial.Nenhum;
                _proximoEspecial = Time.time + _cooldownEspecial;
                _rb.linearVelocity = Vector2.zero;
            }
        }
    }

    private void ExecutarAcaoEspecial()
    {
        if (_spriteRenderer != null && _rotinaPisca == null)
        {
            _spriteRenderer.color = _corOriginal;
        }

        if (_comportamento == ComportamentoInimigo.InvestidaDash)
        {
            if (_alvoPlayer != null)
            {
                Vector2 dirAtual = (Vector2)_alvoPlayer.position - (Vector2)transform.position;
                if (dirAtual.sqrMagnitude > 0.01f) _direcaoEspecial = dirAtual.normalized;
            }
            _estadoEspecial = EstadoEspecial.Executando;
            _fimEstadoEspecial = Time.time + _duracaoDash;
            EfeitosVisuais2D.CriarBurstParticulas(transform.position, new Color(1f, 0.80f, 0.24f, 1f), 8, 2.4f);
            return;
        }

        if (_comportamento == ComportamentoInimigo.ArqueiroProjetil)
        {
            Vector2 dirTiro = _alvoPlayer != null
                ? ((Vector2)_alvoPlayer.position - (Vector2)transform.position).normalized
                : _direcaoEspecial;
            AtualizarFlip(dirTiro.x);
            DispararProjetil(dirTiro);
            _estadoEspecial = EstadoEspecial.Nenhum;
            _proximoEspecial = Time.time + _cooldownEspecial;
            return;
        }

        if (_comportamento == ComportamentoInimigo.ChefeMagma)
        {
            int qtd = Mathf.Max(4, _quantidadeProjeteisRadial);
            float passo = 360f / qtd;
            for (int i = 0; i < qtd; i++)
            {
                float rad = (i * passo) * Mathf.Deg2Rad;
                DispararProjetil(new Vector2(Mathf.Cos(rad), Mathf.Sin(rad)));
            }
            EfeitosVisuais2D.CriarBurstParticulas(transform.position, new Color(1f, 0.45f, 0.12f, 1f), 18, 3.6f);
            _estadoEspecial = EstadoEspecial.Nenhum;
            _proximoEspecial = Time.time + _cooldownEspecial;
            return;
        }

        _estadoEspecial = EstadoEspecial.Nenhum;
    }

    private void DispararProjetil(Vector2 direcao)
    {
        if (_prefabProjetil == null) return;
        Vector3 posSpawn = transform.position + (Vector3)(direcao.normalized * 0.45f);
        GameObject go = Instantiate(_prefabProjetil, posSpawn, Quaternion.identity);
        ProjetilInimigo proj = go.GetComponent<ProjetilInimigo>();
        if (proj != null)
        {
            proj.Inicializar(direcao, _dano);
        }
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

    public void ConfigurarProjetilOverride(GameObject prefabProjetil)
    {
        if (prefabProjetil != null) _prefabProjetil = prefabProjetil;
    }

    public void ReceberDano(int dano, Vector2 direcaoEmpurrao, float multiplicadorKnockback = 1f)
    {
        if (_vidaAtual <= 0) return;

        int danoAplicado = Mathf.Max(1, dano);
        _vidaAtual = Mathf.Max(0, _vidaAtual - danoAplicado);
        SFXManager.Instance?.TocarInimigoHit();
        AtualizarBarraVida();

        Vector2 dirKnock = direcaoEmpurrao.sqrMagnitude > 0.001f
            ? direcaoEmpurrao.normalized
            : Vector2.up;

        if (_estadoEspecial != EstadoEspecial.Executando)
        {
            _rb.linearVelocity = dirKnock * (_forcaKnockback * Mathf.Max(0.5f, multiplicadorKnockback));
            _tempoFimKnockback = Time.time + 0.20f;
        }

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
        _barraVidaRaiz.transform.localPosition = new Vector3(0f, 0.72f, 0f);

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

            if (_comportamento == ComportamentoInimigo.EspectroGelo)
            {
                PlayerMovement pm = objeto.GetComponent<PlayerMovement>() ?? _alvoPlayer?.GetComponent<PlayerMovement>();
                if (pm != null)
                {
                    pm.AplicarLentidao(_multiplicadorLentidao, _duracaoLentidao);
                    EfeitosVisuais2D.CriarTextoFlutuante(objeto.transform.position + Vector3.up * 0.45f, "Congelado!", new Color(0.45f, 0.92f, 1f, 1f));
                    RecursoMineravel.EmitirAviso("Congelado!");
                }
            }
        }
    }
}
