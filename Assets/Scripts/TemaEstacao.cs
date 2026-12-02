using UnityEngine;

public class TemaEstacao : MonoBehaviour
{
    public static TemaEstacao Instance { get; private set; }

    [Header("Identidade da Ilha")]
    [SerializeField] private string _nomeEstacao = "Ilha 1/5 • Primavera";

    [Header("Ingrediente Sazonal (Slot 6 / Tipo Raiz)")]
    [SerializeField] private bool _usaIngredienteSazonal = false;
    [SerializeField] private string _nomeIngredienteSazonal = "Raiz Ancestral";
    [SerializeField] private Sprite _iconeIngredienteSazonal;
    [SerializeField] private Color _corIngredienteSazonal = new Color(0.95f, 0.78f, 0.35f, 1f);

    public string NomeEstacao => _nomeEstacao;
    public bool UsaIngredienteSazonal => _usaIngredienteSazonal;
    public string NomeIngredienteSazonal => string.IsNullOrEmpty(_nomeIngredienteSazonal) ? "Raiz" : _nomeIngredienteSazonal;
    public Sprite IconeIngredienteSazonal => _iconeIngredienteSazonal;
    public Color CorIngredienteSazonal => _corIngredienteSazonal;

    public static bool MostrarSazonalNaHUD
    {
        get
        {
            if (Instance != null) return Instance._usaIngredienteSazonal;
            Caldeirao cald = Caldeirao.Instance;
            if (cald != null && cald.NomeEstacao.Contains("Primavera")) return false;
            return true;
        }
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }
        Instance = this;
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    public static string ObterNomeIngrediente(TipoIngrediente tipo)
    {
        if (tipo == TipoIngrediente.Raiz && Instance != null && !string.IsNullOrEmpty(Instance._nomeIngredienteSazonal))
        {
            return Instance._nomeIngredienteSazonal;
        }

        return tipo switch
        {
            TipoIngrediente.Fruta => "Fruta",
            TipoIngrediente.Cristal => "Cristal",
            TipoIngrediente.Raiz => "Raiz",
            TipoIngrediente.Madeira => "Madeira",
            TipoIngrediente.Pedra => "Pedra",
            TipoIngrediente.Essencia => "Essência",
            _ => "Item"
        };
    }

    public static Sprite ObterIconeSazonal(Sprite fallback = null)
    {
        if (Instance != null && Instance._iconeIngredienteSazonal != null)
        {
            return Instance._iconeIngredienteSazonal;
        }
        return fallback;
    }

    public static Color ObterCorIngrediente(TipoIngrediente tipo)
    {
        if (tipo == TipoIngrediente.Raiz && Instance != null)
        {
            return Instance._corIngredienteSazonal;
        }

        return tipo switch
        {
            TipoIngrediente.Fruta => new Color(1f, 0.42f, 0.56f, 1f),
            TipoIngrediente.Cristal => new Color(0.32f, 0.96f, 1f, 1f),
            TipoIngrediente.Raiz => new Color(0.95f, 0.78f, 0.35f, 1f),
            TipoIngrediente.Madeira => new Color(0.90f, 0.64f, 0.36f, 1f),
            TipoIngrediente.Pedra => new Color(0.84f, 0.88f, 0.94f, 1f),
            TipoIngrediente.Essencia => new Color(0.92f, 0.45f, 1f, 1f),
            _ => Color.white
        };
    }
}
