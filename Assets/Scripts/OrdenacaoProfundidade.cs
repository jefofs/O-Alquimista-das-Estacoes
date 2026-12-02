using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class OrdenacaoProfundidade : MonoBehaviour
{
    [SerializeField] private bool _objetoEstatico = false;
    [SerializeField] private float _offsetY = 0f;
    [SerializeField] private int _offsetOrdem = 0;

    private const int OrdemBase = 5000;
    private SpriteRenderer _spriteRenderer;

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        AtualizarOrdem();
    }

    private void Start()
    {
        AtualizarOrdem();
    }

    private void LateUpdate()
    {
        if (_objetoEstatico) return;
        AtualizarOrdem();
    }

    public void AtualizarOrdem()
    {
        if (_spriteRenderer == null) _spriteRenderer = GetComponent<SpriteRenderer>();
        if (_spriteRenderer == null) return;

        int ordem = OrdemBase + Mathf.RoundToInt(-(transform.position.y + _offsetY) * 100f) + _offsetOrdem;
        _spriteRenderer.sortingOrder = ordem;
    }
}
