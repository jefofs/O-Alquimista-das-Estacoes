using System;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public enum FerramentaEquipada
{
    Maos,
    Picareta,
    Espada
}

[RequireComponent(typeof(PlayerMovement))]
public class PlayerAcoes : MonoBehaviour
{
    public static PlayerAcoes Instance { get; private set; }
    public static event Action<string> OnPromptInteracaoAlterado;
    public static event Action<FerramentaEquipada> OnFerramentaSelecionadaAlterada;

    [Header("Interação (Tecla E)")]
    [SerializeField] private float _raioInteracao = 1.75f;

    [Header("Ataque / Mineração (Espaço ou Clique Esquerdo)")]
    [SerializeField] private float _cooldownAtaque = 0.34f;
    [SerializeField] private float _distanciaAtaque = 1.0f;
    [SerializeField] private float _raioAtaque = 0.90f;
    [SerializeField] private int _danoMaos = 1;
    [SerializeField] private int _danoPicareta = 2;
    [SerializeField] private int _danoEspada = 3;

    [Header("Feedback Visual de Ferramentas e Corte")]
    [SerializeField] private Transform _visualFerramenta;
    [SerializeField] private Sprite _spritePicareta;
    [SerializeField] private Sprite _spriteEspada;
    [SerializeField] private Sprite _spriteCorte;
    [SerializeField] private float _duracaoSwing = 0.16f;

    private PlayerMovement _playerMovement;
    private PlayerVida _playerVida;
    private SpriteRenderer _srPlayer;
    private SpriteRenderer _srFerramenta;
    private FerramentaEquipada _ferramentaAtual = FerramentaEquipada.Maos;
    private float _proximoAtaquePermitido;
    private bool _emSwing;
    private string _ultimoPrompt = string.Empty;

    public FerramentaEquipada FerramentaAtual => _ferramentaAtual;

    private void Awake()
    {
        Instance = this;
        _playerMovement = GetComponent<PlayerMovement>();
        _playerVida = GetComponent<PlayerVida>();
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
        InventarioAlquimista.OnFerramentaAlterada += AoDesbloquearFerramenta;
    }

    private void OnDisable()
    {
        InventarioAlquimista.OnFerramentaAlterada -= AoDesbloquearFerramenta;
    }

    private void Start()
    {
        AtualizarFerramentaPadrao();
        AtualizarVisualFerramenta();
    }

    private void Update()
    {
        if (Time.timeScale <= 0f) return;
        if (_playerVida != null && _playerVida.EstaMorto) return;

        AtualizarPromptProximidade();
        AtualizarPosicaoFerramentaIdle();

        if (_srFerramenta != null && _srPlayer != null)
        {
            _srFerramenta.sortingOrder = _srPlayer.sortingOrder + 2;
        }

        Keyboard teclado = Keyboard.current;
        Mouse mouse = Mouse.current;

        if (teclado != null)
        {
            if (teclado.digit1Key.wasPressedThisFrame) SelecionarFerramenta(FerramentaEquipada.Picareta, true);
            if (teclado.digit2Key.wasPressedThisFrame) SelecionarFerramenta(FerramentaEquipada.Espada, true);

            if (teclado.eKey.wasPressedThisFrame)
            {
                TentarInteragir();
            }

            if (teclado.fKey.wasPressedThisFrame)
            {
                TentarCurar();
            }

            if (teclado.qKey.wasPressedThisFrame)
            {
                TentarUsarPocaoVelocidade();
            }
        }

        if (BancadaCraft.PainelAberto) return;

        bool cliqueSobreUI = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
        bool pediuAtacar =
            (teclado != null && teclado.spaceKey.wasPressedThisFrame) ||
            (!cliqueSobreUI && mouse != null && mouse.leftButton.wasPressedThisFrame);

        if (pediuAtacar && Time.time >= _proximoAtaquePermitido)
        {
            _proximoAtaquePermitido = Time.time + _cooldownAtaque;
            ExecutarAtaque();
        }
    }

    public void SelecionarFerramenta(FerramentaEquipada ferramenta, bool mostrarAvisoSeBloqueada = false)
    {
        InventarioAlquimista inv = InventarioAlquimista.Instance;
        if (ferramenta == FerramentaEquipada.Picareta && (inv == null || !inv.TemPicareta))
        {
            if (mostrarAvisoSeBloqueada) RecursoMineravel.EmitirAviso("Você ainda não forjou a Picareta na Bancada!");
            return;
        }
        if (ferramenta == FerramentaEquipada.Espada && (inv == null || !inv.TemEspada))
        {
            if (mostrarAvisoSeBloqueada) RecursoMineravel.EmitirAviso("Você ainda não forjou a Espada Alquímica na Bancada!");
            return;
        }

        if (_ferramentaAtual != ferramenta)
        {
            _ferramentaAtual = ferramenta;
            AtualizarVisualFerramenta();
            OnFerramentaSelecionadaAlterada?.Invoke(_ferramentaAtual);
        }
    }

    private void AoDesbloquearFerramenta()
    {
        InventarioAlquimista inv = InventarioAlquimista.Instance;
        if (inv != null)
        {
            if (inv.TemEspada && _ferramentaAtual != FerramentaEquipada.Espada)
            {
                _ferramentaAtual = FerramentaEquipada.Espada;
            }
            else if (inv.TemPicareta && _ferramentaAtual == FerramentaEquipada.Maos)
            {
                _ferramentaAtual = FerramentaEquipada.Picareta;
            }
        }
        AtualizarVisualFerramenta();
        OnFerramentaSelecionadaAlterada?.Invoke(_ferramentaAtual);
    }

    private void AtualizarFerramentaPadrao()
    {
        InventarioAlquimista inv = InventarioAlquimista.Instance;
        if (inv == null)
        {
            _ferramentaAtual = FerramentaEquipada.Maos;
            return;
        }
        if (inv.TemPicareta) _ferramentaAtual = FerramentaEquipada.Picareta;
        else if (inv.TemEspada) _ferramentaAtual = FerramentaEquipada.Espada;
        else _ferramentaAtual = FerramentaEquipada.Maos;
    }

    private void TentarCurar()
    {
        if (_playerVida == null) _playerVida = GetComponent<PlayerVida>();
        if (_playerVida == null || _playerVida.EstaMorto) return;

        if (_playerVida.EstaVidaCheia)
        {
            RecursoMineravel.EmitirAviso("Sua vida já está cheia!");
            return;
        }

        InventarioAlquimista inventario = InventarioAlquimista.Instance;
        if (inventario == null) return;

        // Prioriza Poção de Vida (+2 HP), fallback para Fruta (+1 HP)
        if (inventario.ConsumirPocaoVida())
        {
            _playerVida.RecuperarVida(2);
            EfeitosVisuais2D.CriarBurstParticulas(transform.position, new Color(1f, 0.35f, 0.55f, 1f), 12, 2.5f);
            EfeitosVisuais2D.CriarTextoFlutuante(transform.position, "+2 Vida", new Color(0.45f, 1f, 0.55f, 1f));
            RecursoMineravel.EmitirAviso("Poção de Vida usada (+2 HP)!");
        }
        else if (inventario.TentarConsumir(TipoIngrediente.Fruta, 1))
        {
            _playerVida.RecuperarVida(1);
            EfeitosVisuais2D.CriarBurstParticulas(transform.position, new Color(0.55f, 1f, 0.55f, 1f), 8, 2.0f);
            EfeitosVisuais2D.CriarTextoFlutuante(transform.position, "+1 Vida", new Color(0.55f, 1f, 0.55f, 1f));
            RecursoMineravel.EmitirAviso("Você comeu 1 Fruta (+1 HP)!");
        }
        else
        {
            RecursoMineravel.EmitirAviso("Sem Poções de Vida ou Frutas na mochila!");
        }
    }

    private void TentarUsarPocaoVelocidade()
    {
        InventarioAlquimista inventario = InventarioAlquimista.Instance;
        if (inventario == null || _playerMovement == null) return;

        if (inventario.ConsumirPocaoVelocidade())
        {
            _playerMovement.AtivarVelocidadeExtra(1.5f, 10f);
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

    private void ExecutarAtaque()
    {
        Vector2 direcao = _playerMovement != null && _playerMovement.UltimaDirecao.sqrMagnitude > 0.001f
            ? _playerMovement.UltimaDirecao.normalized
            : Vector2.down;

        Vector2 centroGolpe = (Vector2)transform.position + (direcao * _distanciaAtaque);

        InventarioAlquimista inv = InventarioAlquimista.Instance;
        bool temPicareta = inv != null && inv.TemPicareta;
        bool temEspada = inv != null && inv.TemEspada;

        Collider2D[] atingidos = Physics2D.OverlapCircleAll(centroGolpe, _raioAtaque);

        bool acertouCombate = false;
        bool acertouRecurso = false;

        for (int i = 0; i < atingidos.Length; i++)
        {
            if (atingidos[i].GetComponent<InimigoElemental>() != null || atingidos[i].GetComponent<FendaElemental>() != null)
            {
                acertouCombate = true;
            }
            if (atingidos[i].GetComponent<RecursoMineravel>() != null)
            {
                acertouRecurso = true;
            }
        }

        // Troca automática inteligente de ferramenta conforme o alvo atingido
        if (acertouCombate && temEspada)
        {
            SelecionarFerramenta(FerramentaEquipada.Espada);
        }
        else if (acertouRecurso && temPicareta)
        {
            SelecionarFerramenta(FerramentaEquipada.Picareta);
        }

        int danoMinerar = temPicareta ? _danoPicareta : _danoMaos;
        int danoCombate = temEspada ? _danoEspada : (temPicareta ? _danoPicareta : _danoMaos);
        float multKnockback = temEspada ? 1.55f : 1.0f;

        for (int i = 0; i < atingidos.Length; i++)
        {
            RecursoMineravel recurso = atingidos[i].GetComponent<RecursoMineravel>();
            if (recurso != null)
            {
                recurso.ReceberGolpe(danoMinerar, temPicareta);
            }

            InimigoElemental inimigo = atingidos[i].GetComponent<InimigoElemental>();
            if (inimigo != null)
            {
                Vector2 dirEmpurrao = ((Vector2)inimigo.transform.position - (Vector2)transform.position);
                if (dirEmpurrao.sqrMagnitude < 0.001f) dirEmpurrao = direcao;
                inimigo.ReceberDano(danoCombate, dirEmpurrao.normalized, multKnockback);
            }

            FendaElemental fenda = atingidos[i].GetComponent<FendaElemental>();
            if (fenda != null)
            {
                fenda.ReceberGolpe(danoCombate, temEspada);
            }
        }

        SpawnarEfeitoCorte(centroGolpe, direcao, _ferramentaAtual == FerramentaEquipada.Espada);

        if (_visualFerramenta != null)
        {
            StopAllCoroutines();
            StartCoroutine(RotinaSwingGolpe(direcao));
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

    private void AtualizarVisualFerramenta()
    {
        if (_visualFerramenta == null) return;

        bool mostrar = _ferramentaAtual != FerramentaEquipada.Maos;
        if (!_emSwing)
        {
            _visualFerramenta.gameObject.SetActive(mostrar);
        }

        if (_srFerramenta != null)
        {
            if (_ferramentaAtual == FerramentaEquipada.Espada && _spriteEspada != null)
            {
                _srFerramenta.sprite = _spriteEspada;
                _srFerramenta.color = Color.white;
            }
            else if (_ferramentaAtual == FerramentaEquipada.Picareta && _spritePicareta != null)
            {
                _srFerramenta.sprite = _spritePicareta;
                _srFerramenta.color = Color.white;
            }
            else
            {
                _srFerramenta.color = new Color(1f, 1f, 1f, 0.75f);
            }
        }
    }

    private void AtualizarPosicaoFerramentaIdle()
    {
        if (_visualFerramenta == null || _emSwing) return;
        if (_ferramentaAtual == FerramentaEquipada.Maos) return;

        bool viradoEsquerda = _srPlayer != null && _srPlayer.flipX;
        float ladoX = viradoEsquerda ? -0.46f : 0.46f;
        _visualFerramenta.localPosition = new Vector3(ladoX, -0.06f, 0f);
        _visualFerramenta.localRotation = Quaternion.Euler(0f, 0f, viradoEsquerda ? 25f : -25f);
        if (_srFerramenta != null)
        {
            _srFerramenta.flipX = viradoEsquerda;
        }
    }

    private IEnumerator RotinaSwingGolpe(Vector2 direcao)
    {
        _emSwing = true;
        bool temVisual = _ferramentaAtual != FerramentaEquipada.Maos;
        _visualFerramenta.gameObject.SetActive(temVisual);

        if (temVisual)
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
        AtualizarVisualFerramenta();
        AtualizarPosicaoFerramentaIdle();
    }
}
