using UnityEngine;

[RequireComponent(typeof(CircleCollider2D), typeof(SpriteRenderer))]
public class ArbustoFrutas : MonoBehaviour, IInteragivel
{
    [SerializeField] private GameObject _prefabFruta;
    [SerializeField] private Sprite _spriteComFrutas;
    [SerializeField] private Sprite _spriteVazio;
    [SerializeField] private Transform _indicadorFrutas;
    [SerializeField] private float _tempoRegeneracao = 42f;
    [SerializeField] private int _minFrutas = 1;
    [SerializeField] private int _maxFrutas = 2;

    private SpriteRenderer _spriteRenderer;
    private bool _comFrutas = true;
    private float _cronometroRegeneracao;

    public bool ComFrutas => _comFrutas;

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        if (_indicadorFrutas == null)
        {
            Transform filho = transform.Find("IndicadorFrutas");
            if (filho != null) _indicadorFrutas = filho;
        }
        AtualizarVisual();
    }

    private void Update()
    {
        if (!_comFrutas)
        {
            _cronometroRegeneracao += Time.deltaTime;
            if (_cronometroRegeneracao >= _tempoRegeneracao)
            {
                _comFrutas = true;
                _cronometroRegeneracao = 0f;
                AtualizarVisual();
            }
        }
    }

    public void Interagir(PlayerAcoes player)
    {
        if (!_comFrutas)
        {
            RecursoMineravel.EmitirAviso("Este arbusto ainda está regenerando frutas...");
            return;
        }

        _comFrutas = false;
        _cronometroRegeneracao = 0f;
        AtualizarVisual();

        EfeitosVisuais2D.CriarBurstParticulas(transform.position, new Color(0.95f, 0.25f, 0.42f, 1f), 8, 2.2f);
        EfeitosVisuais2D.CriarBurstParticulas(transform.position, new Color(0.32f, 0.78f, 0.34f, 1f), 6, 1.9f);

        int quantidade = Random.Range(_minFrutas, _maxFrutas + 1);
        if (_prefabFruta != null)
        {
            for (int i = 0; i < quantidade; i++)
            {
                Vector2 direcaoDrop = Random.insideUnitCircle.normalized;
                if (direcaoDrop.sqrMagnitude < 0.01f) direcaoDrop = Vector2.down;
                Vector3 posDrop = transform.position + (Vector3)(direcaoDrop * Random.Range(0.75f, 1.15f));
                Instantiate(_prefabFruta, posDrop, Quaternion.identity);
            }
        }
        else if (InventarioAlquimista.Instance != null)
        {
            InventarioAlquimista.Instance.Adicionar(TipoIngrediente.Fruta, quantidade);
            EfeitosVisuais2D.CriarTextoFlutuante(transform.position, $"+{quantidade} Fruta", new Color(1f, 0.45f, 0.58f, 1f));
        }
    }

    public string ObterPromptInteracao()
    {
        return _comFrutas ? "[E] Colher Arbusto" : "Arbusto regenerando frutas...";
    }

    private void AtualizarVisual()
    {
        if (_spriteRenderer != null)
        {
            if (_comFrutas && _spriteComFrutas != null)
            {
                _spriteRenderer.sprite = _spriteComFrutas;
            }
            else if (!_comFrutas && _spriteVazio != null)
            {
                _spriteRenderer.sprite = _spriteVazio;
            }
        }

        if (_indicadorFrutas != null)
        {
            bool usarIndicadorLegado = _spriteComFrutas == null || _spriteVazio == null;
            _indicadorFrutas.gameObject.SetActive(usarIndicadorLegado && _comFrutas);
        }
    }
}
