using System;
using UnityEngine;
using UnityEngine.InputSystem;

public enum TipoSlotHotbar
{
    Picareta = 0,
    Espada = 1,
    Fruta = 2,
    PocaoVida = 3,
    ElixirVelocidade = 4
}

public class HotbarAlquimista : MonoBehaviour
{
    public static HotbarAlquimista Instance { get; private set; }
    public static event Action<int> OnSlotAlterado;

    public const int TotalSlots = 5;

    [SerializeField] private int _slotAtual = 0;

    public int SlotAtual => _slotAtual;
    public TipoSlotHotbar TipoSlotAtual => (TipoSlotHotbar)_slotAtual;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }
        Instance = this;
        _slotAtual = Mathf.Clamp(_slotAtual, 0, TotalSlots - 1);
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
        OnSlotAlterado?.Invoke(_slotAtual);
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    private void Update()
    {
        if (Time.timeScale <= 0f) return;

        Keyboard teclado = Keyboard.current;
        if (teclado != null)
        {
            if (teclado.digit1Key.wasPressedThisFrame) SelecionarSlot(0);
            else if (teclado.digit2Key.wasPressedThisFrame) SelecionarSlot(1);
            else if (teclado.digit3Key.wasPressedThisFrame) SelecionarSlot(2);
            else if (teclado.digit4Key.wasPressedThisFrame) SelecionarSlot(3);
            else if (teclado.digit5Key.wasPressedThisFrame) SelecionarSlot(4);
        }

        Mouse mouse = Mouse.current;
        if (mouse != null && !BancadaCraft.PainelAberto)
        {
            float scrollY = mouse.scroll.ReadValue().y;
            if (scrollY > 0.1f)
            {
                SelecionarSlot((_slotAtual - 1 + TotalSlots) % TotalSlots);
            }
            else if (scrollY < -0.1f)
            {
                SelecionarSlot((_slotAtual + 1) % TotalSlots);
            }
        }
    }

    public void SelecionarSlot(int indice)
    {
        int novo = Mathf.Clamp(indice, 0, TotalSlots - 1);
        if (novo == _slotAtual)
        {
            OnSlotAlterado?.Invoke(_slotAtual);
            return;
        }
        _slotAtual = novo;
        OnSlotAlterado?.Invoke(_slotAtual);
    }

    public string ObterNomeSlotAtual()
    {
        InventarioAlquimista inv = InventarioAlquimista.Instance;
        return TipoSlotAtual switch
        {
            TipoSlotHotbar.Picareta => (inv != null && inv.TemPicareta) ? "Picareta" : "Mãos (Forje Picareta)",
            TipoSlotHotbar.Espada => (inv != null && inv.TemEspada) ? "Espada Alquímica" : "Mãos (Forje Espada)",
            TipoSlotHotbar.Fruta => "Fruta Silvestre (+1 Vida)",
            TipoSlotHotbar.PocaoVida => "Poção de Vida (+2 Vida)",
            TipoSlotHotbar.ElixirVelocidade => "Elixir de Velocidade (10s)",
            _ => "Mãos"
        };
    }

    private void AoDesbloquearFerramenta()
    {
        InventarioAlquimista inv = InventarioAlquimista.Instance;
        if (inv == null) return;

        if (inv.TemEspada && _slotAtual != 1)
        {
            SelecionarSlot(1);
        }
        else if (inv.TemPicareta && _slotAtual == 0)
        {
            OnSlotAlterado?.Invoke(_slotAtual);
        }
    }
}
