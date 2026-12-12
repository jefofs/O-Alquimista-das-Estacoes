using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Collider2D), typeof(SpriteRenderer))]
public class FendaElemental : MonoBehaviour
{
    [Header("Atributos da Fenda")]
    [SerializeField] private int _vidaMaxima = 8;
    [SerializeField] private float _intervaloSpawn = 10f;
    [SerializeField] private int _maximoSlimesNaIlha = 4;
    [SerializeField] private float _distanciaMinPlayer = 3f;
    [SerializeField] private float _distanciaMaxPlayer = 14f;

    [Header("Animação do Vórtice (6 frames)")]
    [SerializeField] private Sprite[] _framesAnimacao;
    [SerializeField] private float _fpsBase = 9f;

    [Header("Prefabs")]
    [UnityEngine.Serialization.FormerlySerializedAs("_prefabSlime")]
    [SerializeField] private GameObject _prefabInimigo;
    [SerializeField] private GameObject _prefabDropEssencia;
    [SerializeField] private int _quantidadeDropEssencia = 2;

    [Header("Variante Sazonal dos Slimes")]
    [SerializeField] private Color _tintSlimeInvocado = Color.white;
    [SerializeField] private float _velocidadeSlimeInvocado = 0f;
    [SerializeField] private GameObject _overrideProjetilInimigo;

    private int _vidaAtual;
    private float _cronometroSpawn;
    private float _cronometroFrame;
    private int _frameAtual;
    private SpriteRenderer _spriteRenderer;
    private Color _corOriginal;
    private Vector3 _posicaoBase;
    private Transform _barraPreenchimento;
    private GameObject _barraRaiz;
    private Coroutine _rotinaFeedback;

    public int VidaAtual => _vidaAtual;

    private void Awake()
    {
        _vidaAtual = Mathf.Max(1, _vidaMaxima);
        _spriteRenderer = GetComponent<SpriteRenderer>();
        if (_spriteRenderer != null) _corOriginal = _spriteRenderer.color;
        _posicaoBase = transform.position;
        CriarBarraVida();
    }

    private void Start()
    {
        _posicaoBase = transform.position;
        _cronometroSpawn = _intervaloSpawn * 0.4f;
    }

    private void Update()
    {
        if (_vidaAtual <= 0) return;

        bool emFervura = Caldeirao.Instance != null && Caldeirao.Instance.EmFervuraFinal;
        float intervaloAtual = _intervaloSpawn * (emFervura ? 0.5f : 1f);

        // Animação contínua de 6 frames, acelerando antes do spawn ou na Fervura Final
        if (_framesAnimacao != null && _framesAnimacao.Length > 0 && _spriteRenderer != null)
        {
            bool prestesASpawnar = (intervaloAtual - _cronometroSpawn) <= 2.2f;
            float multiplicadorFps = (emFervura || prestesASpawnar) ? 1.65f : 1f;
            float duracaoFrame = 1f / Mathf.Max(1f, _fpsBase * multiplicadorFps);

            _cronometroFrame += Time.deltaTime;
            if (_cronometroFrame >= duracaoFrame)
            {
                _cronometroFrame -= duracaoFrame;
                _frameAtual = (_frameAtual + 1) % _framesAnimacao.Length;
                if (_framesAnimacao[_frameAtual] != null)
                {
                    _spriteRenderer.sprite = _framesAnimacao[_frameAtual];
                }
            }
        }

        if (_prefabInimigo == null) return;

        _cronometroSpawn += Time.deltaTime;
        if (_cronometroSpawn >= intervaloAtual)
        {
            _cronometroSpawn = 0f;
            TentarInvocarSlime();
        }
    }

    private void TentarInvocarSlime()
    {
        InimigoElemental[] slimesAtivos = FindObjectsByType<InimigoElemental>();
        if (slimesAtivos != null && slimesAtivos.Length >= _maximoSlimesNaIlha)
        {
            return;
        }

        Transform player = PlayerVida.Instance != null ? PlayerVida.Instance.transform : null;
        if (player != null)
        {
            float dist = Vector2.Distance(transform.position, player.position);
            if (dist < _distanciaMinPlayer || dist > _distanciaMaxPlayer)
            {
                return;
            }
        }

        Vector2 dir = Random.insideUnitCircle.normalized;
        if (dir.sqrMagnitude < 0.01f) dir = Vector2.down;
        Vector3 posSpawn = transform.position + (Vector3)(dir * 1.15f);

        GameObject slime = Instantiate(_prefabInimigo, posSpawn, Quaternion.identity);
        InimigoElemental inimigo = slime.GetComponent<InimigoElemental>();
        if (inimigo != null)
        {
            inimigo.ConfigurarVariante(_tintSlimeInvocado, _velocidadeSlimeInvocado);
            if (_overrideProjetilInimigo != null)
            {
                inimigo.ConfigurarProjetilOverride(_overrideProjetilInimigo);
            }
        }
        EfeitosVisuais2D.IniciarAnimacaoSurgimento(
            slime,
            0.1f,
            1.08f,
            0.5f,
            new Color(0.75f, 0.25f, 1f, 1f)
        );
    }

    public void ReceberGolpe(int dano, bool espadaEquipada, bool possuiEspada = false)
    {
        if (_vidaAtual <= 0) return;

        if (!espadaEquipada)
        {
            AcionarFeedback(false);
            EfeitosVisuais2D.CriarBurstParticulas(transform.position, new Color(0.68f, 0.35f, 0.95f, 1f), 6, 1.8f);
            string msg = possuiEspada
                ? "Equipe a Espada [2] para selar a Fenda!"
                : "Forje a Espada Alquímica na Bancada para selar a Fenda!";
            RecursoMineravel.EmitirAviso(msg);
            return;
        }

        int danoAplicado = Mathf.Max(1, dano);
        _vidaAtual = Mathf.Max(0, _vidaAtual - danoAplicado);
        SFXManager.Instance?.TocarInimigoHit();
        AtualizarBarraVida();

        EfeitosVisuais2D.CriarBurstParticulas(transform.position, new Color(0.85f, 0.35f, 1f, 1f), _vidaAtual <= 0 ? 24 : 10, _vidaAtual <= 0 ? 3.6f : 2.5f);
        EfeitosVisuais2D.CriarTextoFlutuante(transform.position, $"-{danoAplicado}", new Color(0.95f, 0.65f, 1f, 1f));

        if (_vidaAtual <= 0)
        {
            if (_prefabDropEssencia != null)
            {
                for (int i = 0; i < _quantidadeDropEssencia; i++)
                {
                    Vector2 off = Random.insideUnitCircle * 0.55f;
                    Instantiate(_prefabDropEssencia, _posicaoBase + new Vector3(off.x, off.y, 0f), Quaternion.identity);
                }
            }
            RecursoMineravel.EmitirAviso("Fenda Elemental selada!");
            Destroy(gameObject);
            return;
        }

        AcionarFeedback(true);
    }

    private void AcionarFeedback(bool piscar)
    {
        if (_rotinaFeedback != null)
        {
            StopCoroutine(_rotinaFeedback);
            transform.position = _posicaoBase;
            if (_spriteRenderer != null) _spriteRenderer.color = _corOriginal;
        }
        _rotinaFeedback = StartCoroutine(RotinaShake(piscar));
    }

    private IEnumerator RotinaShake(bool piscar)
    {
        if (piscar && _spriteRenderer != null) _spriteRenderer.color = Color.white;
        float t = 0f;
        while (t < 0.12f)
        {
            t += Time.deltaTime;
            Vector2 s = Random.insideUnitCircle * 0.09f;
            transform.position = _posicaoBase + new Vector3(s.x, s.y, 0f);
            yield return null;
        }
        transform.position = _posicaoBase;
        if (_spriteRenderer != null) _spriteRenderer.color = _corOriginal;
        _rotinaFeedback = null;
    }

    private void CriarBarraVida()
    {
        _barraRaiz = new GameObject("BarraVidaFenda");
        _barraRaiz.transform.SetParent(transform, false);
        _barraRaiz.transform.localPosition = new Vector3(0f, 0.72f, 0f);

        Sprite spQuad = Sprite.Create(Texture2D.whiteTexture, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f), 4f);

        GameObject fundo = new GameObject("Fundo");
        fundo.transform.SetParent(_barraRaiz.transform, false);
        fundo.transform.localScale = new Vector3(1.1f, 0.13f, 1f);
        SpriteRenderer srf = fundo.AddComponent<SpriteRenderer>();
        srf.sprite = spQuad;
        srf.color = new Color(0.1f, 0.05f, 0.15f, 0.85f);
        srf.sortingOrder = 6800;

        GameObject preench = new GameObject("Preenchimento");
        preench.transform.SetParent(_barraRaiz.transform, false);
        preench.transform.localScale = new Vector3(1.02f, 0.08f, 1f);
        SpriteRenderer srp = preench.AddComponent<SpriteRenderer>();
        srp.sprite = spQuad;
        srp.color = new Color(0.82f, 0.32f, 1f, 1f);
        srp.sortingOrder = 6801;
        _barraPreenchimento = preench.transform;

        _barraRaiz.SetActive(false);
    }

    private void AtualizarBarraVida()
    {
        if (_barraRaiz == null || _barraPreenchimento == null) return;
        _barraRaiz.SetActive(_vidaAtual < _vidaMaxima && _vidaAtual > 0);
        float pct = Mathf.Clamp01((float)_vidaAtual / _vidaMaxima);
        _barraPreenchimento.localScale = new Vector3(1.02f * pct, 0.08f, 1f);
        _barraPreenchimento.localPosition = new Vector3(-0.51f * (1f - pct), 0f, 0f);
    }
}
