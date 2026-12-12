using System;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerMovement))]
public class PlayerAcoes : MonoBehaviour
{
    public static PlayerAcoes Instance { get; private set; }
    public static event Action<string> OnPromptInteracaoAlterado;

    [Header("Interação (Tecla E)")]
    [SerializeField] private float _raioInteracao = 1.75f;

    [Header("Ataque / Mineração (Espaço ou Clique Esquerdo)")]
    [SerializeField] private float _cooldownAtaque = 0.34f;
    [SerializeField] private float _distanciaAtaque = 1.0f;
    [SerializeField] private float _raioAtaque = 0.90f;
    [SerializeField] private int _danoMaos = 1;
    [SerializeField] private int _danoPicareta = 2;
    [SerializeField] private int _danoEspada = 3;

    [Header("Feedback Visual na Mão e Corte")]
    [SerializeField] private Transform _visualFerramenta;
    [SerializeField] private Sprite _spritePicareta;
    [SerializeField] private Sprite _spriteEspada;
    [SerializeField] private Sprite _spriteFruta;
    [SerializeField] private Sprite _spritePocaoVida;
    [SerializeField] private Sprite _spriteElixirVel;
    [SerializeField] private Sprite _spriteCorte;
    [SerializeField] private float _duracaoSwing = 0.16f;

    private PlayerMovement _playerMovement;
    private PlayerVida _playerVida;
    private PlayerAudio _playerAudio;
    private SpriteRenderer _srPlayer;
    private SpriteRenderer _srFerramenta;
    private float _proximoAtaquePermitido;
    private bool _emSwing;
    private string _ultimoPrompt = string.Empty;

    private void Awake()
    {
        Instance = this;
        _playerMovement = GetComponent<PlayerMovement>();
        _playerVida = GetComponent<PlayerVida>();
        _playerAudio = PlayerAudio.ObterOuAdicionar(gameObject);
        _srPlayer = GetComponent<SpriteRenderer>();

        if (_visualFerramenta == null)
        {
            Transform filho = transform.Find("VisualFerramenta");
            if (filho != null) _visualFerramenta = filho;
        }
        if (_visualFerramenta != null)
        {
            _srFerramenta = _visualFerramenta.GetComponent<SpriteRenderer>();
        }
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    private void OnEnable()
    {
        InventarioAlquimista.OnFerramentaAlterada += AtualizarVisualMao;
        InventarioAlquimista.OnInventarioAlterado += AtualizarVisualMao;
        HotbarAlquimista.OnSlotAlterado += AoAlterarSlot;
    }

    private void OnDisable()
    {
        InventarioAlquimista.OnFerramentaAlterada -= AtualizarVisualMao;
        InventarioAlquimista.OnInventarioAlterado -= AtualizarVisualMao;
        HotbarAlquimista.OnSlotAlterado -= AoAlterarSlot;
    }

    private void Start()
    {
        AtualizarVisualMao();
    }

    private void AoAlterarSlot(int _)
    {
        AtualizarVisualMao();
    }

    private void Update()
    {
        if (Time.timeScale <= 0f) return;
        if (_playerVida != null && _playerVida.EstaMorto) return;

        AtualizarPromptProximidade();
        AtualizarPosicaoMaoIdle();

        if (_srFerramenta != null && _srPlayer != null)
        {
            _srFerramenta.sortingOrder = _srPlayer.sortingOrder + 2;
        }

        Keyboard teclado = Keyboard.current;
        Mouse mouse = Mouse.current;

        if (teclado != null)
        {
            if (teclado.eKey.wasPressedThisFrame) TentarInteragir();
            if (teclado.fKey.wasPressedThisFrame) TentarCurarAtalhoF();
            if (teclado.qKey.wasPressedThisFrame) TentarUsarElixirVelocidade();
        }

        if (BancadaCraft.PainelAberto) return;

        bool cliqueSobreUI = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
        bool pediuAcao =
            (teclado != null && teclado.spaceKey.wasPressedThisFrame) ||
            (!cliqueSobreUI && mouse != null && mouse.leftButton.wasPressedThisFrame);

        if (pediuAcao && Time.time >= _proximoAtaquePermitido)
        {
            _proximoAtaquePermitido = Time.time + _cooldownAtaque;
            ExecutarAcaoSlotAtual();
        }
    }

    private void ExecutarAcaoSlotAtual()
    {
        TipoSlotHotbar slot = HotbarAlquimista.Instance != null
            ? HotbarAlquimista.Instance.TipoSlotAtual
            : TipoSlotHotbar.Picareta;

        if (slot == TipoSlotHotbar.Fruta)
        {
            TentarComerFruta();
            return;
        }
        if (slot == TipoSlotHotbar.PocaoVida)
        {
            TentarUsarPocaoVida();
            return;
        }
        if (slot == TipoSlotHotbar.ElixirVelocidade)
        {
            TentarUsarElixirVelocidade();
            return;
        }

        ExecutarGolpe(slot);
    }

    private void ExecutarGolpe(TipoSlotHotbar slotEquipado)
    {
        Vector2 direcao = _playerMovement != null && _playerMovement.UltimaDirecao.sqrMagnitude > 0.001f
            ? _playerMovement.UltimaDirecao.normalized
            : Vector2.down;

        Vector2 centroGolpe = (Vector2)transform.position + (direcao * _distanciaAtaque);

        InventarioAlquimista inv = InventarioAlquimista.Instance;
        bool possuiPicareta = inv != null && inv.TemPicareta;
        bool possuiEspada = inv != null && inv.TemEspada;

        bool picaretaEquipada = slotEquipado == TipoSlotHotbar.Picareta && possuiPicareta;
        bool espadaEquipada = slotEquipado == TipoSlotHotbar.Espada && possuiEspada;

        int dano = espadaEquipada ? _danoEspada : (picaretaEquipada ? _danoPicareta : _danoMaos);
        float multKnockback = espadaEquipada ? 1.55f : 1.0f;

        Collider2D[] atingidos = Physics2D.OverlapCircleAll(centroGolpe, _raioAtaque);
        for (int i = 0; i < atingidos.Length; i++)
        {
            RecursoMineravel recurso = atingidos[i].GetComponent<RecursoMineravel>();
            if (recurso != null)
            {
                recurso.ReceberGolpe(dano, picaretaEquipada, possuiPicareta);
            }

            InimigoElemental inimigo = atingidos[i].GetComponent<InimigoElemental>();
            if (inimigo != null)
            {
                Vector2 dirEmpurrao = ((Vector2)inimigo.transform.position - (Vector2)transform.position);
                if (dirEmpurrao.sqrMagnitude < 0.001f) dirEmpurrao = direcao;
                inimigo.ReceberDano(dano, dirEmpurrao.normalized, multKnockback);
            }

            FendaElemental fenda = atingidos[i].GetComponent<FendaElemental>();
            if (fenda != null)
            {
                fenda.ReceberGolpe(dano, espadaEquipada, possuiEspada);
            }
        }

        SpawnarEfeitoCorte(centroGolpe, direcao, espadaEquipada);
        (_playerAudio ??= PlayerAudio.ObterOuAdicionar(gameObject))?.PlayAttackSound();

        if (_visualFerramenta != null)
        {
            StopAllCoroutines();
            StartCoroutine(RotinaSwingGolpe(direcao, picaretaEquipada || espadaEquipada));
        }
    }

    private void TentarCurarAtalhoF()
    {
        if (_playerVida == null) _playerVida = GetComponent<PlayerVida>();
        if (_playerVida == null || _playerVida.EstaMorto) return;

        if (_playerVida.EstaVidaCheia)
        {
            RecursoMineravel.EmitirAviso("Vida já está cheia!");
            return;
        }

        InventarioAlquimista inv = InventarioAlquimista.Instance;
        if (inv == null) return;

        if (inv.PocoesVida > 0) TentarUsarPocaoVida();
        else TentarComerFruta();
    }

    private void TentarComerFruta()
    {
        if (_playerVida == null) _playerVida = GetComponent<PlayerVida>();
        if (_playerVida == null || _playerVida.EstaMorto) return;

        if (_playerVida.EstaVidaCheia)
        {
            RecursoMineravel.EmitirAviso("Vida já está cheia!");
            return;
        }

        InventarioAlquimista inv = InventarioAlquimista.Instance;
        if (inv != null && inv.TentarConsumir(TipoIngrediente.Fruta, 1))
        {
            _playerVida.RecuperarVida(1);
            SFXManager.Instance?.TocarCura();
            EfeitosVisuais2D.CriarBurstParticulas(transform.position, new Color(0.42f, 0.96f, 0.48f, 1f), 10, 2.2f);
            EfeitosVisuais2D.CriarTextoFlutuante(transform.position, "+1 Vida!", new Color(0.45f, 1f, 0.55f, 1f));
            RecursoMineravel.EmitirAviso("Você comeu 1 Fruta (+1 Vida)!");
        }
        else
        {
            RecursoMineravel.EmitirAviso("Sem Frutas na mochila! Colha nos arbustos da ilha.");
        }
    }

    private void TentarUsarPocaoVida()
    {
        if (_playerVida == null) _playerVida = GetComponent<PlayerVida>();
        if (_playerVida == null || _playerVida.EstaMorto) return;

        if (_playerVida.EstaVidaCheia)
        {
            RecursoMineravel.EmitirAviso("Vida já está cheia!");
            return;
        }

        InventarioAlquimista inv = InventarioAlquimista.Instance;
        if (inv != null && inv.ConsumirPocaoVida())
        {
            _playerVida.RecuperarVida(2);
            SFXManager.Instance?.TocarCura();
            EfeitosVisuais2D.CriarBurstParticulas(transform.position, new Color(1f, 0.35f, 0.55f, 1f), 14, 2.5f);
            EfeitosVisuais2D.CriarTextoFlutuante(transform.position, "+2 Vida!", new Color(0.45f, 1f, 0.55f, 1f));
            RecursoMineravel.EmitirAviso("Poção de Vida usada (+2 Vida)!");
        }
        else
        {
            RecursoMineravel.EmitirAviso("Sem Poções de Vida! Crie na Bancada (2 Frutas, 1 Essência).");
        }
    }

    private void TentarUsarElixirVelocidade()
    {
        InventarioAlquimista inv = InventarioAlquimista.Instance;
        if (inv == null || _playerMovement == null) return;

        if (inv.ConsumirPocaoVelocidade())
        {
            _playerMovement.AtivarVelocidadeExtra(1.5f, 10f);
            SFXManager.Instance?.TocarCura();
            EfeitosVisuais2D.CriarTextoFlutuante(transform.position, "Velocidade +50%!", new Color(0.35f, 0.96f, 1f, 1f));
            RecursoMineravel.EmitirAviso("Elixir de Velocidade ativado (+50% por 10s)!");
        }
        else
        {
            RecursoMineravel.EmitirAviso("Sem Elixir de Velocidade! Crie na Bancada (2 Frutas, 1 Cristal).");
        }
    }

    private void TentarInteragir()
    {
        IInteragivel maisProximo = BuscarInteragivelMaisProximo();
        if (maisProximo != null)
        {
            maisProximo.Interagir(this);
            AtualizarPromptProximidade(true);
        }
    }

    private IInteragivel BuscarInteragivelMaisProximo()
    {
        Collider2D[] colisores = Physics2D.OverlapCircleAll(transform.position, _raioInteracao);
        IInteragivel melhor = null;
        float menorDistancia = float.MaxValue;

        for (int i = 0; i < colisores.Length; i++)
        {
            IInteragivel interagivel = colisores[i].GetComponent<IInteragivel>();
            if (interagivel == null) continue;

            float dist = Vector2.Distance(transform.position, colisores[i].transform.position);
            if (dist < menorDistancia)
            {
                menorDistancia = dist;
                melhor = interagivel;
            }
        }

        return melhor;
    }

    private void AtualizarPromptProximidade(bool forcarNotificacao = false)
    {
        IInteragivel proximo = BuscarInteragivelMaisProximo();
        string novoPrompt = proximo != null ? proximo.ObterPromptInteracao() : string.Empty;

        if (forcarNotificacao || novoPrompt != _ultimoPrompt)
        {
            _ultimoPrompt = novoPrompt;
            OnPromptInteracaoAlterado?.Invoke(_ultimoPrompt);
        }
    }

    private void SpawnarEfeitoCorte(Vector2 posicao, Vector2 direcao, bool golpeEspada)
    {
        if (_spriteCorte == null) return;

        GameObject go = new GameObject("EfeitoCorte2D");
        go.transform.position = new Vector3(posicao.x, posicao.y, 0f);
        float angulo = Mathf.Atan2(direcao.y, direcao.x) * Mathf.Rad2Deg;
        go.transform.rotation = Quaternion.Euler(0f, 0f, angulo);
        go.transform.localScale = golpeEspada ? new Vector3(1.35f, 1.35f, 1f) : new Vector3(1.0f, 1.0f, 1f);

        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = _spriteCorte;
        sr.color = golpeEspada
            ? new Color(0.55f, 0.96f, 1f, 0.92f)
            : new Color(1f, 1f, 1f, 0.72f);
        sr.sortingOrder = _srPlayer != null ? _srPlayer.sortingOrder + 5 : 5500;

        Destroy(go, 0.14f);
    }

    private Sprite ObterSpriteNaMao(out bool ehConsumivel)
    {
        ehConsumivel = false;
        InventarioAlquimista inv = InventarioAlquimista.Instance;
        TipoSlotHotbar slot = HotbarAlquimista.Instance != null
            ? HotbarAlquimista.Instance.TipoSlotAtual
            : TipoSlotHotbar.Picareta;

        if (inv == null) return null;

        switch (slot)
        {
            case TipoSlotHotbar.Picareta:
                return inv.TemPicareta ? _spritePicareta : null;
            case TipoSlotHotbar.Espada:
                return inv.TemEspada ? _spriteEspada : null;
            case TipoSlotHotbar.Fruta:
                ehConsumivel = true;
                return inv.ObterQuantidade(TipoIngrediente.Fruta) > 0 ? _spriteFruta : null;
            case TipoSlotHotbar.PocaoVida:
                ehConsumivel = true;
                return inv.PocoesVida > 0 ? _spritePocaoVida : null;
            case TipoSlotHotbar.ElixirVelocidade:
                ehConsumivel = true;
                return inv.PocoesVelocidade > 0 ? _spriteElixirVel : null;
            default:
                return null;
        }
    }

    private void AtualizarVisualMao()
    {
        if (_visualFerramenta == null || _srFerramenta == null) return;

        Sprite sp = ObterSpriteNaMao(out bool consumivel);
        bool mostrar = sp != null;

        if (!_emSwing)
        {
            _visualFerramenta.gameObject.SetActive(mostrar);
        }

        if (mostrar)
        {
            _srFerramenta.sprite = sp;
            _srFerramenta.color = Color.white;
            _visualFerramenta.localScale = consumivel ? new Vector3(0.52f, 0.52f, 1f) : new Vector3(0.88f, 0.88f, 1f);
        }
    }

    private void AtualizarPosicaoMaoIdle()
    {
        if (_visualFerramenta == null || _emSwing || !_visualFerramenta.gameObject.activeSelf) return;

        bool viradoEsquerda = _srPlayer != null && _srPlayer.flipX;
        float ladoX = viradoEsquerda ? -0.44f : 0.44f;
        _visualFerramenta.localPosition = new Vector3(ladoX, -0.10f, 0f);
        _visualFerramenta.localRotation = Quaternion.Euler(0f, 0f, viradoEsquerda ? 18f : -18f);
        if (_srFerramenta != null)
        {
            _srFerramenta.flipX = viradoEsquerda;
        }
    }

    private IEnumerator RotinaSwingGolpe(Vector2 direcao, bool temFerramentaNaMao)
    {
        _emSwing = true;
        _visualFerramenta.gameObject.SetActive(temFerramentaNaMao);

        if (temFerramentaNaMao)
        {
            if (_srFerramenta != null) _srFerramenta.flipX = false;
            float anguloBase = Mathf.Atan2(direcao.y, direcao.x) * Mathf.Rad2Deg;
            float anguloInicio = anguloBase + 65f;
            float anguloFim = anguloBase - 65f;

            float t = 0f;
            while (t < _duracaoSwing)
            {
                t += Time.deltaTime;
                float p = Mathf.Clamp01(t / _duracaoSwing);
                float anguloAtual = Mathf.Lerp(anguloInicio, anguloFim, p);
                float rad = anguloAtual * Mathf.Deg2Rad;
                Vector3 offset = new Vector3(Mathf.Cos(rad), Mathf.Sin(rad), 0f) * (_distanciaAtaque * 0.72f);

                _visualFerramenta.localPosition = offset;
                _visualFerramenta.localRotation = Quaternion.Euler(0f, 0f, anguloAtual - 45f);
                yield return null;
            }
        }
        else
        {
            yield return new WaitForSeconds(_duracaoSwing);
        }

        _emSwing = false;
        AtualizarVisualMao();
        AtualizarPosicaoMaoIdle();
    }
}
