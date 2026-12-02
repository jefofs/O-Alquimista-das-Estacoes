using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class SpawnerIngredientes : MonoBehaviour
{
    [Header("Prefabs de Nós Mineráveis")]
    [SerializeField] private GameObject _prefabArvore;
    [SerializeField] private GameObject _prefabRocha;
    [SerializeField] private GameObject _prefabVeioCristal;

    [Header("Configuração de Respawn")]
    [SerializeField] private float _intervaloSpawn = 4.5f;
    [SerializeField] private int _minimoNaCena = 7;
    [SerializeField] private int _maximoNaCena = 9;
    [SerializeField] private Tilemap _tilemapChao;
    [SerializeField] private Vector2 _centroSeguro = new Vector2(0f, 1.0f);
    [SerializeField] private float _raioCentroSeguro = 4.2f;
    [SerializeField] private float _raioEspacoLivre = 1.45f;
    [SerializeField] private Transform _containerRecursos;

    private readonly List<Vector3> _celulasValidas = new List<Vector3>();
    private float _cronometro;

    private void Start()
    {
        if (_tilemapChao == null)
        {
            GameObject goChao = GameObject.Find("Tilemap_Chao");
            if (goChao != null) _tilemapChao = goChao.GetComponent<Tilemap>();
        }
        MapearCelulasDaIlha();
    }

    private void MapearCelulasDaIlha()
    {
        _celulasValidas.Clear();
        if (_tilemapChao == null) return;

        BoundsInt bounds = _tilemapChao.cellBounds;
        for (int x = bounds.xMin + 1; x < bounds.xMax - 1; x++)
        {
            for (int y = bounds.yMin + 1; y < bounds.yMax - 1; y++)
            {
                Vector3Int pos = new Vector3Int(x, y, 0);
                if (!_tilemapChao.HasTile(pos)) continue;

                // Garantir margem interna de 1 tile longe da água
                if (!_tilemapChao.HasTile(new Vector3Int(x + 1, y, 0)) ||
                    !_tilemapChao.HasTile(new Vector3Int(x - 1, y, 0)) ||
                    !_tilemapChao.HasTile(new Vector3Int(x, y + 1, 0)) ||
                    !_tilemapChao.HasTile(new Vector3Int(x, y - 1, 0)))
                {
                    continue;
                }

                Vector3 worldCenter = _tilemapChao.GetCellCenterWorld(pos);
                worldCenter.z = 0f;

                if (Vector2.Distance(worldCenter, _centroSeguro) < _raioCentroSeguro)
                {
                    continue;
                }

                _celulasValidas.Add(worldCenter);
            }
        }
    }

    private void Update()
    {
        _cronometro += Time.deltaTime;
        if (_cronometro >= _intervaloSpawn)
        {
            _cronometro = 0f;
            TentarRespawnarRecurso();
        }
    }

    private void TentarRespawnarRecurso()
    {
        RecursoMineravel[] ativos = FindObjectsByType<RecursoMineravel>();
        int totalAtivos = ativos != null ? ativos.Length : 0;

        if (totalAtivos >= _minimoNaCena || totalAtivos >= _maximoNaCena)
        {
            return;
        }

        GameObject prefabEscolhido = EscolherRecursoEmFalta(ativos);
        if (prefabEscolhido == null) return;

        if (TentarGerarPosicaoLivre(out Vector3 posicao))
        {
            GameObject novo = Instantiate(prefabEscolhido, posicao, Quaternion.identity);
            if (_containerRecursos != null)
            {
                novo.transform.SetParent(_containerRecursos, true);
            }
        }
    }

    private GameObject EscolherRecursoEmFalta(RecursoMineravel[] ativos)
    {
        int arvores = 0;
        int rochas = 0;
        int cristais = 0;

        if (ativos != null)
        {
            for (int i = 0; i < ativos.Length; i++)
            {
                string nome = ativos[i].NomeRecurso;
                if (nome == "Arvore") arvores++;
                else if (nome == "Rocha") rochas++;
                else if (nome == "Cristal") cristais++;
            }
        }

        if (arvores < 2 && _prefabArvore != null) return _prefabArvore;
        if (rochas < 2 && _prefabRocha != null) return _prefabRocha;
        if (cristais < 2 && _prefabVeioCristal != null) return _prefabVeioCristal;

        float sorteio = Random.value;
        if (sorteio < 0.4f && _prefabArvore != null) return _prefabArvore;
        if (sorteio < 0.75f && _prefabRocha != null) return _prefabRocha;
        return _prefabVeioCristal != null ? _prefabVeioCristal : _prefabArvore;
    }

    private bool TentarGerarPosicaoLivre(out Vector3 posicaoEscolhida)
    {
        if (_celulasValidas.Count == 0 && _tilemapChao != null)
        {
            MapearCelulasDaIlha();
        }

        for (int tentativa = 0; tentativa < 30; tentativa++)
        {
            Vector3 candidata;
            if (_celulasValidas.Count > 0)
            {
                candidata = _celulasValidas[Random.Range(0, _celulasValidas.Count)];
            }
            else
            {
                candidata = new Vector3(Random.Range(-7.5f, 7.5f), Random.Range(-4.8f, 4.8f), 0f);
                if (Vector2.Distance(candidata, _centroSeguro) < _raioCentroSeguro) continue;
            }

            Collider2D ocupado = Physics2D.OverlapCircle(candidata, _raioEspacoLivre);
            if (ocupado == null)
            {
                posicaoEscolhida = candidata;
                return true;
            }
        }

        posicaoEscolhida = Vector3.zero;
        return false;
    }
}
