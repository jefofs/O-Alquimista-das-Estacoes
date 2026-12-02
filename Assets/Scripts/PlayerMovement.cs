using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D), typeof(SpriteRenderer))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float _velocidade = 5f;

    [Header("Sprites de Caminhada")]
    [SerializeField] private Sprite _spriteIdle;
    [SerializeField] private Sprite _spriteWalk1;
    [SerializeField] private Sprite _spriteWalk2;
    [SerializeField] private float _fpsCaminhada = 7f;

    private Rigidbody2D _rb;
    private SpriteRenderer _spriteRenderer;
    private Vector2 _direcaoInput;
    private float _multiplicadorVelocidade = 1f;
    private float _tempoFimBuffVelocidade;
    private float _proximoRastroVelocidade;
    private float _cronometroWalk;
    private bool _usandoFrame1;

    public Vector2 UltimaDirecao { get; private set; } = Vector2.down;
    public bool BuffVelocidadeAtivo => Time.time < _tempoFimBuffVelocidade;
    public float TempoRestanteBuffVelocidade => Mathf.Max(0f, _tempoFimBuffVelocidade - Time.time);

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
        if (_spriteIdle == null && _spriteRenderer != null)
        {
            _spriteIdle = _spriteRenderer.sprite;
        }
    }

    private void Update()
    {
        if (Time.time >= _tempoFimBuffVelocidade)
        {
            _multiplicadorVelocidade = 1f;
        }
        else if (_direcaoInput.sqrMagnitude > 0.05f && Time.time >= _proximoRastroVelocidade)
        {
            _proximoRastroVelocidade = Time.time + 0.12f;
            EfeitosVisuais2D.CriarBurstParticulas(
                transform.position + new Vector3(0f, -0.38f, 0f),
                new Color(0.32f, 0.96f, 1f, 0.9f),
                3,
                1.2f
            );
        }

        LerInput();
        AtualizarOrientacaoVisual();
        AtualizarAnimacaoFrames();
    }

    private void FixedUpdate()
    {
        _rb.linearVelocity = _direcaoInput * (_velocidade * _multiplicadorVelocidade);
    }

    public void AtivarVelocidadeExtra(float multiplicador, float duracao)
    {
        _multiplicadorVelocidade = Mathf.Max(1f, multiplicador);
        _tempoFimBuffVelocidade = Time.time + Mathf.Max(1f, duracao);
        EfeitosVisuais2D.CriarBurstParticulas(transform.position, new Color(0.28f, 0.96f, 1f, 1f), 14, 2.8f);
    }

    private void LerInput()
    {
        Keyboard teclado = Keyboard.current;
        if (teclado == null)
        {
            _direcaoInput = Vector2.zero;
            return;
        }

        float x = 0f;
        float y = 0f;

        if (teclado.aKey.isPressed || teclado.leftArrowKey.isPressed) x -= 1f;
        if (teclado.dKey.isPressed || teclado.rightArrowKey.isPressed) x += 1f;
        if (teclado.sKey.isPressed || teclado.downArrowKey.isPressed) y -= 1f;
        if (teclado.wKey.isPressed || teclado.upArrowKey.isPressed) y += 1f;

        Vector2 bruto = new Vector2(x, y);
        _direcaoInput = bruto.sqrMagnitude > 1f ? bruto.normalized : bruto;

        if (_direcaoInput.sqrMagnitude > 0.0001f)
        {
            UltimaDirecao = _direcaoInput.normalized;
        }
    }

    private void AtualizarOrientacaoVisual()
    {
        if (_spriteRenderer == null) return;

        if (_direcaoInput.x < -0.01f) _spriteRenderer.flipX = true;
        else if (_direcaoInput.x > 0.01f) _spriteRenderer.flipX = false;
    }

    private void AtualizarAnimacaoFrames()
    {
        if (_spriteRenderer == null || _spriteIdle == null) return;

        bool andando = _direcaoInput.sqrMagnitude > 0.01f;
        if (andando && _spriteWalk1 != null && _spriteWalk2 != null)
        {
            float intervalo = 1f / Mathf.Max(1f, _fpsCaminhada * _multiplicadorVelocidade);
            _cronometroWalk += Time.deltaTime;
            if (_cronometroWalk >= intervalo)
            {
                _cronometroWalk = 0f;
                _usandoFrame1 = !_usandoFrame1;
            }
            _spriteRenderer.sprite = _usandoFrame1 ? _spriteWalk1 : _spriteWalk2;
        }
        else
        {
            _cronometroWalk = 0f;
            _spriteRenderer.sprite = _spriteIdle;
        }
    }
}
