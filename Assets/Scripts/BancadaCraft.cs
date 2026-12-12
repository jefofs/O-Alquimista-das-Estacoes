using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Collider2D))]
public class BancadaCraft : MonoBehaviour, IInteragivel
{
    public static BancadaCraft InstanciaAberta { get; private set; }
    public static bool PainelAberto => InstanciaAberta != null && InstanciaAberta._painelBancada != null && InstanciaAberta._painelBancada.activeSelf;

    [Header("Distância Máxima para Manter Aberto")]
    [SerializeField] private float _distanciaFecharAutomatico = 2.8f;

    [Header("Referências da UI (resolvidas automaticamente pelo Canvas)")]
    [SerializeField] private GameObject _painelBancada;
    [SerializeField] private Text _txtStatusPicareta;
    [SerializeField] private Text _txtStatusEspada;
    [SerializeField] private Text _txtStatusPocaoVida;
    [SerializeField] private Text _txtStatusPocaoVel;
    [SerializeField] private Text _txtRecursosBancada;

    private Transform _playerTransform;

    private void Awake()
    {
        ResolverReferenciasUI();
    }

    private void OnEnable()
    {
        InventarioAlquimista.OnInventarioAlterado += AtualizarUI;
        InventarioAlquimista.OnFerramentaAlterada += AtualizarUI;
    }

    private void OnDisable()
    {
        InventarioAlquimista.OnInventarioAlterado -= AtualizarUI;
        InventarioAlquimista.OnFerramentaAlterada -= AtualizarUI;
        if (InstanciaAberta == this) InstanciaAberta = null;
    }

    private void Start()
    {
        ResolverReferenciasUI();
        if (_painelBancada != null) _painelBancada.SetActive(false);
    }

    private void Update()
    {
        if (!PainelAberto || InstanciaAberta != this) return;

        if (_playerTransform == null && PlayerVida.Instance != null)
        {
            _playerTransform = PlayerVida.Instance.transform;
        }

        if (_playerTransform != null && Vector2.Distance(transform.position, _playerTransform.position) > _distanciaFecharAutomatico)
        {
            FecharPainel();
        }
    }

    public void Interagir(PlayerAcoes player)
    {
        _playerTransform = player != null ? player.transform : null;
        ResolverReferenciasUI();

        if (_painelBancada == null)
        {
            CraftarPicareta();
            return;
        }

        if (_painelBancada.activeSelf)
        {
            FecharPainel();
        }
        else
        {
            AbrirPainel();
        }
    }

    public void AbrirPainel()
    {
        ResolverReferenciasUI();
        if (_painelBancada == null) return;

        InstanciaAberta = this;
        _painelBancada.SetActive(true);
        AtualizarUI();
    }

    public void FecharPainel()
    {
        if (_painelBancada != null) _painelBancada.SetActive(false);
        if (InstanciaAberta == this) InstanciaAberta = null;
    }

    public static void FecharPainelAtivo()
    {
        if (InstanciaAberta != null)
        {
            InstanciaAberta.FecharPainel();
        }
    }

    public string ObterPromptInteracao()
    {
        return PainelAberto ? "[E / ESC] Fechar Bancada" : "[E] Abrir Bancada Alquímica";
    }

    public void CraftarPicareta()
    {
        InventarioAlquimista inv = InventarioAlquimista.Instance;
        if (inv == null) return;

        if (inv.TemPicareta)
        {
            RecursoMineravel.EmitirAviso("Você já possui a Picareta!");
            return;
        }

        if (inv.TemRecursos(3, 2))
        {
            inv.ConsumirQuantidade(TipoIngrediente.Madeira, 3);
            inv.ConsumirQuantidade(TipoIngrediente.Pedra, 2);
            inv.DesbloquearPicareta();
            SFXManager.Instance?.TocarCraft();
            EfeitosVisuais2D.CriarBurstParticulas(transform.position, new Color(0.55f, 0.85f, 1f, 1f), 14, 2.6f);
            RecursoMineravel.EmitirAviso("Picareta forjada! Agora você pode minerar Cristais!");
            AtualizarUI();
        }
        else
        {
            RecursoMineravel.EmitirAviso("Faltam recursos: 3 Madeiras e 2 Pedras.");
        }
    }

    public void CraftarEspada()
    {
        InventarioAlquimista inv = InventarioAlquimista.Instance;
        if (inv == null) return;

        if (inv.TemEspada)
        {
            RecursoMineravel.EmitirAviso("Você já possui a Espada Alquímica!");
            return;
        }

        if (inv.TemRecursos(3, 3, 2))
        {
            inv.ConsumirQuantidade(TipoIngrediente.Madeira, 3);
            inv.ConsumirQuantidade(TipoIngrediente.Pedra, 3);
            inv.ConsumirQuantidade(TipoIngrediente.Cristal, 2);
            inv.DesbloquearEspada();
            SFXManager.Instance?.TocarCraft();
            EfeitosVisuais2D.CriarBurstParticulas(transform.position, new Color(0.32f, 0.96f, 1f, 1f), 18, 3.0f);
            RecursoMineravel.EmitirAviso("Espada Alquímica forjada! Agora você pode selar Fendas Elementais!");
            AtualizarUI();
        }
        else
        {
            RecursoMineravel.EmitirAviso("Faltam recursos: 3 Madeiras, 3 Pedras e 2 Cristais.");
        }
    }

    public void CraftarPocaoVida()
    {
        InventarioAlquimista inv = InventarioAlquimista.Instance;
        if (inv == null) return;

        if (inv.TemRecursos(0, 0, 0, 2, 1))
        {
            inv.ConsumirQuantidade(TipoIngrediente.Fruta, 2);
            inv.ConsumirQuantidade(TipoIngrediente.Essencia, 1);
            inv.AdicionarPocaoVida(1);
            SFXManager.Instance?.TocarCraft();
            EfeitosVisuais2D.CriarBurstParticulas(transform.position, new Color(1f, 0.35f, 0.58f, 1f), 12, 2.4f);
            RecursoMineravel.EmitirAviso("Poção de Vida criada! Aperte [F] para curar +2 HP.");
            AtualizarUI();
        }
        else
        {
            RecursoMineravel.EmitirAviso("Faltam recursos: 2 Frutas e 1 Essência Elemental.");
        }
    }

    public void CraftarPocaoVelocidade()
    {
        InventarioAlquimista inv = InventarioAlquimista.Instance;
        if (inv == null) return;

        if (inv.TemRecursos(0, 0, 1, 2, 0))
        {
            inv.ConsumirQuantidade(TipoIngrediente.Fruta, 2);
            inv.ConsumirQuantidade(TipoIngrediente.Cristal, 1);
            inv.AdicionarPocaoVelocidade(1);
            SFXManager.Instance?.TocarCraft();
            EfeitosVisuais2D.CriarBurstParticulas(transform.position, new Color(0.35f, 0.95f, 1f, 1f), 12, 2.4f);
            RecursoMineravel.EmitirAviso("Elixir de Velocidade criado! Aperte [Q] para +50% velocidade.");
            AtualizarUI();
        }
        else
        {
            RecursoMineravel.EmitirAviso("Faltam recursos: 2 Frutas e 1 Cristal.");
        }
    }

    public void AtualizarUI()
    {
        if (_painelBancada == null || !_painelBancada.activeSelf) return;

        InventarioAlquimista inv = InventarioAlquimista.Instance;
        if (inv == null) return;

        if (_txtRecursosBancada != null)
        {
            _txtRecursosBancada.text =
                $"Seus Recursos -> Madeira: {inv.ObterQuantidade(TipoIngrediente.Madeira)} | " +
                $"Pedra: {inv.ObterQuantidade(TipoIngrediente.Pedra)} | " +
                $"Frutas: {inv.ObterQuantidade(TipoIngrediente.Fruta)} | " +
                $"Cristais: {inv.ObterQuantidade(TipoIngrediente.Cristal)} | " +
                $"Essência: {inv.ObterQuantidade(TipoIngrediente.Essencia)}";
        }

        if (_txtStatusPicareta != null)
        {
            _txtStatusPicareta.text = inv.TemPicareta
                ? "Picareta — CRIADO! (Minera Cristais)"
                : "Picareta — Custo: 3 Madeiras, 2 Pedras";
            _txtStatusPicareta.color = inv.TemPicareta ? new Color(0.55f, 1f, 0.65f, 1f) : Color.white;
        }

        if (_txtStatusEspada != null)
        {
            _txtStatusEspada.text = inv.TemEspada
                ? "Espada Alquímica — CRIADO! (Dano 3 + Sela Fendas)"
                : "Espada Alquímica — Custo: 3 Madeiras, 3 Pedras, 2 Cristais";
            _txtStatusEspada.color = inv.TemEspada ? new Color(0.55f, 1f, 0.65f, 1f) : Color.white;
        }

        if (_txtStatusPocaoVida != null)
        {
            _txtStatusPocaoVida.text = $"Poção de Vida (+2 HP) [Possui: {inv.PocoesVida}] — Custo: 2 Frutas, 1 Essência";
        }

        if (_txtStatusPocaoVel != null)
        {
            _txtStatusPocaoVel.text = $"Elixir de Velocidade (10s) [Possui: {inv.PocoesVelocidade}] — Custo: 2 Frutas, 1 Cristal";
        }
    }

    private void ResolverReferenciasUI()
    {
        if (_painelBancada != null) return;

        Canvas canvas = FindAnyObjectByType<Canvas>();
        if (canvas == null) return;

        Transform painel = canvas.transform.Find("PainelBancada");
        if (painel == null) return;

        _painelBancada = painel.gameObject;
        _txtRecursosBancada = painel.Find("TextoRecursosBancada")?.GetComponent<Text>();

        VincularReceita(painel, "BotaoCraftPicareta", out _txtStatusPicareta, CraftarPicareta);
        VincularReceita(painel, "BotaoCraftEspada", out _txtStatusEspada, CraftarEspada);
        VincularReceita(painel, "BotaoCraftPocaoVida", out _txtStatusPocaoVida, CraftarPocaoVida);
        VincularReceita(painel, "BotaoCraftPocaoVel", out _txtStatusPocaoVel, CraftarPocaoVelocidade);

        Transform btnFechar = painel.Find("BotaoFecharBancada");
        if (btnFechar != null)
        {
            Button b = btnFechar.GetComponent<Button>();
            if (b != null)
            {
                b.onClick.RemoveAllListeners();
                b.onClick.AddListener(() =>
                {
                    SFXManager.Instance?.TocarBotao();
                    FecharPainel();
                });
            }
        }
    }

    private void VincularReceita(Transform painel, string nomeBotao, out Text labelStatus, UnityEngine.Events.UnityAction acao)
    {
        labelStatus = null;
        Transform t = painel.Find(nomeBotao);
        if (t == null) return;

        labelStatus = t.Find("TextoBotao")?.GetComponent<Text>();
        Button btn = t.GetComponent<Button>();
        if (btn != null)
        {
            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(acao);
        }
    }
}
