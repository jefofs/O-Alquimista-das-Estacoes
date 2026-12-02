using System;
using UnityEngine;

public class InventarioAlquimista : MonoBehaviour
{
    public static InventarioAlquimista Instance { get; private set; }
    public static event Action OnInventarioAlterado;
    public static event Action OnFerramentaAlterada;

    [Header("Ingredientes e Materiais")]
    [SerializeField] private int _frutas;
    [SerializeField] private int _cristais;
    [SerializeField] private int _raizes;
    [SerializeField] private int _madeiras;
    [SerializeField] private int _pedras;
    [SerializeField] private int _essencias;

    [Header("Ferramentas e Poções")]
    [SerializeField] private bool _temPicareta;
    [SerializeField] private bool _temEspada;
    [SerializeField] private int _pocoesVida;
    [SerializeField] private int _pocoesVelocidade;

    [Header("Equipamento Inicial da Fase")]
    [SerializeField] private bool _iniciarComPicareta;
    [SerializeField] private bool _iniciarComEspada;

    public bool TemPicareta => _temPicareta;
    public bool TemEspada => _temEspada;
    public int PocoesVida => _pocoesVida;
    public int PocoesVelocidade => _pocoesVelocidade;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        if (_iniciarComPicareta || _iniciarComEspada)
        {
            AplicarEquipamentoInicialDaFase(_iniciarComPicareta, _iniciarComEspada);
        }
    }

    public void AplicarEquipamentoInicialDaFase(bool picareta, bool espada)
    {
        bool alterou = false;
        if (picareta && !_temPicareta)
        {
            _temPicareta = true;
            alterou = true;
        }
        if (espada && !_temEspada)
        {
            _temEspada = true;
            alterou = true;
        }

        if (alterou)
        {
            OnFerramentaAlterada?.Invoke();
            OnInventarioAlterado?.Invoke();
        }

        if ((picareta || espada) && HotbarAlquimista.Instance != null)
        {
            HotbarAlquimista.Instance.SelecionarSlot(0);
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    public void DesbloquearPicareta()
    {
        if (_temPicareta) return;

        _temPicareta = true;
        OnFerramentaAlterada?.Invoke();
        OnInventarioAlterado?.Invoke();
    }

    public void DesbloquearEspada()
    {
        if (_temEspada) return;

        _temEspada = true;
        OnFerramentaAlterada?.Invoke();
        OnInventarioAlterado?.Invoke();
    }

    public void AdicionarPocaoVida(int quantidade = 1)
    {
        if (quantidade <= 0) return;
        _pocoesVida += quantidade;
        OnInventarioAlterado?.Invoke();
    }

    public void AdicionarPocaoVelocidade(int quantidade = 1)
    {
        if (quantidade <= 0) return;
        _pocoesVelocidade += quantidade;
        OnInventarioAlterado?.Invoke();
    }

    public bool ConsumirPocaoVida()
    {
        if (_pocoesVida <= 0) return false;
        _pocoesVida--;
        OnInventarioAlterado?.Invoke();
        return true;
    }

    public bool ConsumirPocaoVelocidade()
    {
        if (_pocoesVelocidade <= 0) return false;
        _pocoesVelocidade--;
        OnInventarioAlterado?.Invoke();
        return true;
    }

    public bool TemRecursos(int madeira, int pedra, int cristal = 0, int fruta = 0, int essencia = 0)
    {
        return _madeiras >= madeira &&
               _pedras >= pedra &&
               _cristais >= cristal &&
               _frutas >= fruta &&
               _essencias >= essencia;
    }

    public bool TentarConsumir(TipoIngrediente tipo, int quantidade)
    {
        return ConsumirQuantidade(tipo, quantidade);
    }

    public bool ConsumirQuantidade(TipoIngrediente tipo, int quantidade)
    {
        if (quantidade <= 0) return true;

        int atual = ObterQuantidade(tipo);
        if (atual < quantidade) return false;

        DefinirQuantidade(tipo, atual - quantidade);
        OnInventarioAlterado?.Invoke();
        return true;
    }

    public void Adicionar(TipoIngrediente tipo, int quantidade = 1)
    {
        if (quantidade <= 0) return;

        DefinirQuantidade(tipo, ObterQuantidade(tipo) + quantidade);
        OnInventarioAlterado?.Invoke();
    }

    public int ObterQuantidade(TipoIngrediente tipo)
    {
        return tipo switch
        {
            TipoIngrediente.Fruta => _frutas,
            TipoIngrediente.Cristal => _cristais,
            TipoIngrediente.Raiz => _raizes,
            TipoIngrediente.Madeira => _madeiras,
            TipoIngrediente.Pedra => _pedras,
            TipoIngrediente.Essencia => _essencias,
            _ => 0
        };
    }

    public int ConsumirTudo(TipoIngrediente tipo)
    {
        int atual = ObterQuantidade(tipo);
        if (atual <= 0) return 0;

        DefinirQuantidade(tipo, 0);
        OnInventarioAlterado?.Invoke();
        return atual;
    }

    public int ConsumirAte(TipoIngrediente tipo, int limiteMaximo)
    {
        if (limiteMaximo <= 0) return 0;

        int total = ConsumirTudo(tipo);
        if (total > limiteMaximo)
        {
            int excedente = total - limiteMaximo;
            Adicionar(tipo, excedente);
            return limiteMaximo;
        }

        return total;
    }

    private void DefinirQuantidade(TipoIngrediente tipo, int valor)
    {
        int v = Mathf.Max(0, valor);
        switch (tipo)
        {
            case TipoIngrediente.Fruta:
                _frutas = v;
                break;
            case TipoIngrediente.Cristal:
                _cristais = v;
                break;
            case TipoIngrediente.Raiz:
                _raizes = v;
                break;
            case TipoIngrediente.Madeira:
                _madeiras = v;
                break;
            case TipoIngrediente.Pedra:
                _pedras = v;
                break;
            case TipoIngrediente.Essencia:
                _essencias = v;
                break;
        }
    }
}
