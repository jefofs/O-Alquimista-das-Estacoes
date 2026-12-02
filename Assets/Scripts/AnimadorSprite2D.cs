using UnityEngine;

public enum ModoAnimador2D
{
    Caminhada,
    PuloSlime,
    Levitacao
}

[RequireComponent(typeof(SpriteRenderer))]
public class AnimadorSprite2D : MonoBehaviour
{
    [Header("Configuração de Sprites")]
    [SerializeField] private ModoAnimador2D _modo = ModoAnimador2D.Caminhada;
    [SerializeField] private Sprite[] _framesIdle;
    [SerializeField] private Sprite[] _framesMovimento;
    [SerializeField] private Sprite _frameAcao;

    [Header("Ritmo e Movimento")]
    [SerializeField] private float _fpsIdle = 3.5f;
    [SerializeField] private float _fpsMovimentoBase = 7.5f;
    [SerializeField] private float _velocidadeReferencia = 3.5f;
    [SerializeField] private float _anguloBalanco = 4.5f;
    [SerializeField] private Transform _sombra;

    [Header("Partículas nos Pés")]
    [SerializeField] private bool _emitirParticulasPasso = true;
    [SerializeField] private Color _corParticulaPasso = new Color(0.84f, 0.78f, 0.66f, 0.75f);
    [SerializeField] private float _intervaloParticulaPasso = 0.28f;

    [Header("Levitação (Espectro)")]
    [SerializeField] private float _amplitudeLevitacao = 0.08f;
    [SerializeField] private float _velocidadeLevitacao = 3.2f;

    private SpriteRenderer _sr;
    private Rigidbody2D _rb;
    private float _cronometroFrame;
    private int _indiceFrame;
    private float _fimAcao;
    private float _proximoPassoParticula;
    private float _faseAleatoria;
    private Vector3 _sombraPosBase;
    private Vector3 _sombraEscalaBase = Vector3.one;
    private float _offsetLevitacaoAnterior;

    private void Awake()
    {
        _sr = GetComponent<SpriteRenderer>();
        _rb = GetComponent<Rigidbody2D>();
        _faseAleatoria = Random.Range(0f, Mathf.PI * 2f);

        if (_sombra == null)
        {
            _sombra = transform.Find("Sombra");
        }
        if (_sombra != null)
        {
            _sombraPosBase = _sombra.localPosition;
            _sombraEscalaBase = _sombra.localScale;
        }
    }

    public void AtivarFrameAcao(float duracao)
    {
        _fimAcao = Time.time + Mathf.Max(0.05f, duracao);
    }

    private void Update()
    {
        if (Time.timeScale <= 0f || _sr == null) return;

        float vel = _rb != null ? _rb.linearVelocity.magnitude : 0f;
        bool movendo = vel > 0.15f;

        // Frame especial de ação (ex: dash do Escorpião)
        if (_frameAcao != null && Time.time < _fimAcao)
        {
            _sr.sprite = _frameAcao;
            transform.localRotation = Quaternion.identity;
            return;
        }

        // Troca de frames por estado
        Sprite[] lista = movendo && _framesMovimento != null && _framesMovimento.Length > 0
            ? _framesMovimento
            : _framesIdle;

        if (lista != null && lista.Length > 0)
        {
            float fps = movendo
                ? _fpsMovimentoBase * Mathf.Clamp(vel / Mathf.Max(0.5f, _velocidadeReferencia), 0.7f, 1.85f)
                : _fpsIdle;
            float duracaoFrame = 1f / Mathf.Max(1f, fps);

            _cronometroFrame += Time.deltaTime;
            if (_cronometroFrame >= duracaoFrame)
            {
                _cronometroFrame -= duracaoFrame;
                _indiceFrame = (_indiceFrame + 1) % lista.Length;
            }

            int idx = _indiceFrame % lista.Length;
            if (lista[idx] != null) _sr.sprite = lista[idx];
        }

        AplicarComportamentoVisual(movendo, vel);
    }

    private void AplicarComportamentoVisual(bool movendo, float vel)
    {
        if (_modo == ModoAnimador2D.Caminhada)
        {
            if (movendo)
            {
                float onda = Mathf.Sin((Time.time * _fpsMovimentoBase) + _faseAleatoria);
                transform.localRotation = Quaternion.Euler(0f, 0f, onda * _anguloBalanco);
                TentarEmitirParticulaPe(vel, 2, 1.25f);
            }
            else
            {
                transform.localRotation = Quaternion.Lerp(transform.localRotation, Quaternion.identity, Time.deltaTime * 12f);
            }
            RestaurarSombra();
        }
        else if (_modo == ModoAnimador2D.PuloSlime)
        {
            transform.localRotation = Quaternion.identity;
            if (_sombra != null && movendo && _framesMovimento != null && _framesMovimento.Length >= 3)
            {
                int idx = _indiceFrame % _framesMovimento.Length;
                float escalaFator = (idx == 1) ? 0.72f : 1.0f;
                Vector3 alvo = _sombraEscalaBase * escalaFator;
                _sombra.localScale = Vector3.Lerp(_sombra.localScale, alvo, Time.deltaTime * 14f);
            }
            else
            {
                RestaurarSombra();
            }

            if (movendo) TentarEmitirParticulaPe(vel, 2, 1.1f);
        }
        else if (_modo == ModoAnimador2D.Levitacao)
        {
            transform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(Time.time * 2.1f + _faseAleatoria) * 2.5f);
            float novoOffset = Mathf.Sin((Time.time * _velocidadeLevitacao) + _faseAleatoria) * _amplitudeLevitacao;
            float delta = novoOffset - _offsetLevitacaoAnterior;
            _offsetLevitacaoAnterior = novoOffset;

            transform.position += new Vector3(0f, delta, 0f);
            if (_sombra != null)
            {
                _sombra.localPosition = _sombraPosBase - new Vector3(0f, novoOffset, 0f);
                float fator = 1f - (novoOffset * 1.4f);
                _sombra.localScale = _sombraEscalaBase * Mathf.Clamp(fator, 0.75f, 1.1f);
            }

            if (Time.time >= _proximoPassoParticula)
            {
                _proximoPassoParticula = Time.time + _intervaloParticulaPasso;
                if (_emitirParticulasPasso)
                {
                    Vector3 posPe = _sombra != null ? _sombra.position : transform.position;
                    EfeitosVisuais2D.CriarBurstParticulas(posPe, _corParticulaPasso, 1, 0.9f);
                }
            }
        }
    }

    private void TentarEmitirParticulaPe(float vel, int qtd, float velParticula)
    {
        if (!_emitirParticulasPasso || Time.time < _proximoPassoParticula) return;
        float intervaloAjustado = _intervaloParticulaPasso / Mathf.Clamp(vel / Mathf.Max(1f, _velocidadeReferencia), 0.8f, 1.8f);
        _proximoPassoParticula = Time.time + intervaloAjustado;

        Vector3 posPe = new Vector3(transform.position.x, _sr.bounds.min.y + 0.05f, 0f);
        EfeitosVisuais2D.CriarBurstParticulas(posPe, _corParticulaPasso, qtd, velParticula);
    }

    private void RestaurarSombra()
    {
        if (_sombra == null) return;
        _sombra.localScale = Vector3.Lerp(_sombra.localScale, _sombraEscalaBase, Time.deltaTime * 12f);
        _sombra.localPosition = _sombraPosBase;
    }
}
