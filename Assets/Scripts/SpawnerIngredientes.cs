using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class SpawnerIngredientes : MonoBehaviour
{
    [Header("Prefabs de Nós Mineráveis")]
    [SerializeField] private GameObject _prefabArvore;
    [SerializeField] private GameObject _prefabRocha;
    [SerializeField] private GameObject _prefabVeioCristal;
    [SerializeField] private GameObject _prefabRaiz;

    [Header("Limites por Tipo na Ilha")]
    [SerializeField] private float _intervaloSpawn = 5.5f;
    [SerializeField] private int _maxArvores = 5;
    [SerializeField] private int _maxRochas = 5;
    [SerializeField] private int _maxCristais = 6;
    [SerializeField] private int _maxRaizes = 0;

    [Header("Overrides Visuais por Bioma")]
    [SerializeField] private Sprite _spriteArvore;
    [SerializeField] private Sprite _spriteRocha;
    [SerializeField] private Sprite _spriteCristal;
    [SerializeField] private Sprite _spriteRaizSazonal;
    [SerializeField] private float _escalaArvore;
    [SerializeField] private float _escalaRocha;
    [SerializeField] private float _escalaCristal;
    [SerializeField] private float _escalaRaizSazonal;

    [Header("Validação Espacial")]
    [SerializeField] private Tilemap _tilemapChao;
    [SerializeField] private Vector2 _centroSeguro = new Vector2(-1f, 0.5f);
    [SerializeField] private float _raioCentroSeguro = 4.6f;
    [SerializeField] private float _distanciaMinPlayer = 4.0f;
    [SerializeField] private float _raioEspacoLivre = 1.9f;
    [SerializeField] private Transform _containerRecursos;

    private readonly List<Vector3> _celulasBosque = new List<Vector3>();
    private readonly List<Vector3> _celulasPedreira = new List<Vector3>();
    private readonly List<Vector3> _celulasCristais = new List<Vector3>();
    private readonly List<Vector3> _celulasRaizes = new List<Vector3>();
    private readonly List<Vector3> _celulasGerais = new List<Vector3>();
    private float _cronometro;

    private void Start()
    {
        if (_tilemapChao == null)
        {
            GameObject goChao = GameObject.Find("Tilemap_Chao");
            if (goChao != null) _tilemapChao = goChao.GetComponent<Tilemap>();
        }
        MapearZonasDaIlha();
    }

    private void MapearZonasDaIlha()
    {
        _celulasBosque.Clear();
        _celulasPedreira.Clear();
        _celulasCristais.Clear();
        _celulasRaizes.Clear();
        _celulasGerais.Clear();
        if (_tilemapChao == null) return;

        GeiserLava[] geiseres = FindObjectsByType<GeiserLava>();
        PonteQuebrada[] pontesQuebradas = FindObjectsByType<PonteQuebrada>();
        var posicoesPontes = new List<Vector3>();
        for (int p = 0; p < pontesQuebradas.Length; p++)
        {
            if (pontesQuebradas[p] != null) posicoesPontes.Add(pontesQuebradas[p].transform.position);
        }

        BoundsInt bounds = _tilemapChao.cellBounds;
        for (int x = bounds.xMin + 1; x < bounds.xMax - 1; x++)
        {
            for (int y = bounds.yMin + 1; y < bounds.yMax - 1; y++)
            {
                Vector3Int pos = new Vector3Int(x, y, 0);
                TileBase tile = _tilemapChao.GetTile(pos);
                if (tile != null && tile.name.Contains("Ponte"))
                {
                    posicoesPontes.Add(_tilemapChao.GetCellCenterWorld(pos));
                }
            }
        }

        for (int x = bounds.xMin + 1; x < bounds.xMax - 1; x++)
        {
            for (int y = bounds.yMin + 1; y < bounds.yMax - 1; y++)
            {
                Vector3Int pos = new Vector3Int(x, y, 0);
                TileBase tile = _tilemapChao.GetTile(pos);
                if (tile == null) continue;
                if (tile.name.Contains("Ponte") || tile.name.Contains("GeloEscorregadio")) continue;

                // Exigir 8 vizinhos válidos no Tilemap para afastar da borda de água/lava
                bool bordaAgua = false;
                for (int dx = -1; dx <= 1 && !bordaAgua; dx++)
                {
                    for (int dy = -1; dy <= 1; dy++)
                    {
                        if (dx == 0 && dy == 0) continue;
                        if (!_tilemapChao.HasTile(new Vector3Int(x + dx, y + dy, 0)))
                        {
                            bordaAgua = true;
                            break;
                        }
                    }
                }
                if (bordaAgua) continue;

                Vector3 world = _tilemapChao.GetCellCenterWorld(pos);
                world.z = 0f;

                if (Vector2.Distance(world, _centroSeguro) < _raioCentroSeguro) continue;

                bool pertoPonte = false;
                for (int p = 0; p < posicoesPontes.Count; p++)
                {
                    if (Vector2.Distance(world, posicoesPontes[p]) < 2.5f)
                    {
                        pertoPonte = true;
                        break;
                    }
                }
                if (pertoPonte) continue;

                bool pertoDeGeiser = false;
                for (int g = 0; g < geiseres.Length; g++)
                {
                    if (geiseres[g] != null && Vector2.Distance(world, geiseres[g].transform.position) < 2.0f)
                    {
                        pertoDeGeiser = true;
                        break;
                    }
                }
                if (pertoDeGeiser) continue;

                _celulasGerais.Add(world);

                // Classificar por zona geográfica da ilha
                if (world.x >= 7.5f || world.y <= -4.5f)
                {
                    _celulasCristais.Add(world);
                }
                else if (world.y >= 3.2f && world.x >= -3.5f && world.x <= 6.0f)
                {
                    _celulasPedreira.Add(world);
                }
                else if (world.x <= -3.5f)
                {
                    _celulasBosque.Add(world);
                }
                else
                {
                    _celulasRaizes.Add(world);
                }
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
        int arvores = 0;
        int rochas = 0;
        int cristais = 0;
        int raizes = 0;

        if (ativos != null)
        {
            for (int i = 0; i < ativos.Length; i++)
            {
                string nome = ativos[i].NomeRecurso;
                if (nome == "Arvore") arvores++;
                else if (nome == "Rocha") rochas++;
                else if (nome == "Cristal") cristais++;
                else if (nome == "Raiz") raizes++;
            }
        }

        if (arvores < _maxArvores && _prefabArvore != null)
        {
            SpawnarNaZona(_prefabArvore, _celulasBosque.Count > 0 ? _celulasBosque : _celulasGerais, new Color(0.38f, 0.78f, 0.34f, 1f), _spriteArvore, _escalaArvore);
            return;
        }
        if (rochas < _maxRochas && _prefabRocha != null)
        {
            SpawnarNaZona(_prefabRocha, _celulasPedreira.Count > 0 ? _celulasPedreira : _celulasGerais, new Color(0.68f, 0.72f, 0.78f, 1f), _spriteRocha, _escalaRocha);
            return;
        }
        if (cristais < _maxCristais && _prefabVeioCristal != null)
        {
            SpawnarNaZona(_prefabVeioCristal, _celulasCristais.Count > 0 ? _celulasCristais : _celulasGerais, new Color(0.24f, 0.92f, 1f, 1f), _spriteCristal, _escalaCristal);
            return;
        }
        if (raizes < _maxRaizes && _prefabRaiz != null)
        {
            Color corRaiz = TemaEstacao.ObterCorIngrediente(TipoIngrediente.Raiz);
            SpawnarNaZona(_prefabRaiz, _celulasRaizes.Count > 0 ? _celulasRaizes : _celulasGerais, corRaiz, _spriteRaizSazonal, _escalaRaizSazonal);
        }
    }

    private void SpawnarNaZona(GameObject prefab, List<Vector3> zona, Color corParticula, Sprite spriteOverride = null, float escalaOverride = 0f)
    {
        if (zona.Count == 0) MapearZonasDaIlha();
        if (zona.Count == 0) return;

        Transform player = PlayerVida.Instance != null ? PlayerVida.Instance.transform : null;

        for (int tentativa = 0; tentativa < 25; tentativa++)
        {
            Vector3 candidata = zona[Random.Range(0, zona.Count)];
            if (player != null && Vector2.Distance(candidata, player.position) < _distanciaMinPlayer)
            {
                continue;
            }

            Collider2D ocupado = Physics2D.OverlapCircle(candidata, _raioEspacoLivre);
            if (ocupado == null)
            {
                GameObject novo = Instantiate(prefab, candidata, Quaternion.identity);
                SpriteRenderer sr = novo.GetComponent<SpriteRenderer>();
                if (spriteOverride != null && sr != null)
                {
                    sr.sprite = spriteOverride;
                    sr.color = Color.white;
                }
                if (escalaOverride > 0f)
                {
                    novo.transform.localScale = new Vector3(escalaOverride, escalaOverride, 1f);
                }

                Transform sombra = novo.transform.Find("Sombra");
                if (sombra != null && sr != null && sr.sprite != null)
                {
                    Bounds sb = sr.sprite.bounds;
                    SpriteRenderer ssr = sombra.GetComponent<SpriteRenderer>();
                    float sombraW = (ssr != null && ssr.sprite != null && ssr.sprite.bounds.size.x > 0.01f) ? ssr.sprite.bounds.size.x : 1f;
                    float larguraAlvo = Mathf.Max(0.38f, sb.size.x * 0.78f);
                    sombra.localPosition = new Vector3(0f, sb.min.y + sb.size.y * 0.04f, 0f);
                    sombra.localScale = new Vector3(larguraAlvo / sombraW, (larguraAlvo * 0.52f) / sombraW, 1f);
                }

                if (_containerRecursos != null)
                {
                    novo.transform.SetParent(_containerRecursos, true);
                }
                novo.GetComponent<OrdenacaoProfundidade>()?.AtualizarOrdem();
                EfeitosVisuais2D.IniciarAnimacaoSurgimento(novo, 0.05f, 1.15f, 0.45f, corParticula);
                return;
            }
        }
    }
}
