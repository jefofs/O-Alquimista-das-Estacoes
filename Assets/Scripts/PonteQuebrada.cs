using UnityEngine;
using UnityEngine.Tilemaps;

public class PonteQuebrada : MonoBehaviour, IInteragivel
{
    [Header("Custo de Reparo")]
    [SerializeField] private int _custoMadeira = 3;
    [SerializeField] private int _custoPedra = 2;

    [Header("Visuais")]
    [SerializeField] private Sprite _spriteQuebrada;
    [SerializeField] private Sprite _spriteConsertada;
    [SerializeField] private SpriteRenderer[] _renderizadoresVisual;

    [Header("Colisores")]
    [SerializeField] private BoxCollider2D _bloqueadorFisico;
    [SerializeField] private BoxCollider2D _triggerInteracao;

    [Header("Tilemap Opcional")]
    [SerializeField] private Tilemap _tilemapChao;
    [SerializeField] private TileBase _tileConsertada;

    private bool _reparada;

    public bool EstaReparada => _reparada;

    private void Awake()
    {
        if (_renderizadoresVisual == null || _renderizadoresVisual.Length == 0)
        {
            _renderizadoresVisual = GetComponentsInChildren<SpriteRenderer>();
        }

        if (_bloqueadorFisico == null || _triggerInteracao == null)
        {
            BoxCollider2D[] boxes = GetComponents<BoxCollider2D>();
            for (int i = 0; i < boxes.Length; i++)
            {
                if (boxes[i].isTrigger && _triggerInteracao == null) _triggerInteracao = boxes[i];
                else if (!boxes[i].isTrigger && _bloqueadorFisico == null) _bloqueadorFisico = boxes[i];
            }
        }

        AtualizarSprites(_reparada ? _spriteConsertada : _spriteQuebrada);
    }

    public string ObterPromptInteracao()
    {
        if (_reparada) return string.Empty;
        return $"[E] Reparar Ponte ({_custoMadeira} Madeiras, {_custoPedra} Pedras)";
    }

    public void Interagir(PlayerAcoes player)
    {
        if (_reparada) return;

        InventarioAlquimista inv = InventarioAlquimista.Instance;
        if (inv == null) return;

        int madAtual = inv.ObterQuantidade(TipoIngrediente.Madeira);
        int pedAtual = inv.ObterQuantidade(TipoIngrediente.Pedra);
        int faltaMad = Mathf.Max(0, _custoMadeira - madAtual);
        int faltaPed = Mathf.Max(0, _custoPedra - pedAtual);

        if (faltaMad > 0 || faltaPed > 0)
        {
            string aviso = "Recursos insuficientes! Falta: ";
            if (faltaMad > 0 && faltaPed > 0) aviso += $"{faltaMad} Madeira(s) e {faltaPed} Pedra(s).";
            else if (faltaMad > 0) aviso += $"{faltaMad} Madeira(s).";
            else aviso += $"{faltaPed} Pedra(s).";

            EfeitosVisuais2D.CriarTextoFlutuante(transform.position + Vector3.up * 0.4f, "Faltam recursos!", new Color(1f, 0.55f, 0.35f, 1f));
            RecursoMineravel.EmitirAviso(aviso);
            return;
        }

        inv.ConsumirQuantidade(TipoIngrediente.Madeira, _custoMadeira);
        inv.ConsumirQuantidade(TipoIngrediente.Pedra, _custoPedra);

        _reparada = true;
        if (_bloqueadorFisico != null) _bloqueadorFisico.enabled = false;
        if (_triggerInteracao != null) _triggerInteracao.enabled = false;

        AtualizarSprites(_spriteConsertada);
        AtualizarTilesSeConfigurado();

        EfeitosVisuais2D.CriarBurstParticulas(transform.position, new Color(0.76f, 0.54f, 0.28f, 1f), 16, 2.8f);
        EfeitosVisuais2D.CriarBurstParticulas(transform.position, new Color(0.82f, 0.82f, 0.85f, 1f), 10, 2.3f);
        EfeitosVisuais2D.CriarTextoFlutuante(transform.position + Vector3.up * 0.45f, "Ponte Reparada!", new Color(0.55f, 1f, 0.65f, 1f));
        RecursoMineravel.EmitirAviso("Ponte reparada! Nova área liberada!");
    }

    private void AtualizarSprites(Sprite sprite)
    {
        if (sprite == null || _renderizadoresVisual == null) return;
        for (int i = 0; i < _renderizadoresVisual.Length; i++)
        {
            if (_renderizadoresVisual[i] != null)
            {
                _renderizadoresVisual[i].sprite = sprite;
            }
        }
    }

    private void AtualizarTilesSeConfigurado()
    {
        if (_tilemapChao == null || _tileConsertada == null || _renderizadoresVisual == null) return;
        for (int i = 0; i < _renderizadoresVisual.Length; i++)
        {
            if (_renderizadoresVisual[i] == null) continue;
            Vector3Int cel = _tilemapChao.WorldToCell(_renderizadoresVisual[i].transform.position);
            if (_tilemapChao.HasTile(cel))
            {
                _tilemapChao.SetTile(cel, _tileConsertada);
            }
        }
    }
}
