using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class HUDReceita : MonoBehaviour
{
    [Header("Corações de Vida (5 slots)")]
    [SerializeField] private Image[] _coracoes;
    [SerializeField] private Sprite _spriteCoracaoCheio;
    [SerializeField] private Sprite _spriteCoracaoVazio;

    [Header("Contadores de Recursos (Ícone + Número)")]
    [SerializeField] private Text _txtQtdMadeira;
    [SerializeField] private Text _txtQtdPedra;
    [SerializeField] private Text _txtQtdCristal;
    [SerializeField] private Text _txtQtdEssencia;
    [SerializeField] private Text _txtQtdFruta;
    [SerializeField] private Text _txtQtdRaiz;

    [Header("Cartão de Missão Alquímica (Caldeirão)")]
    [SerializeField] private Text _txtTituloEstacao;
    [SerializeField] private Text _txtSubtituloEtapa;
    [SerializeField] private GameObject _grupoReqA;
    [SerializeField] private Image _iconeReqA;
    [SerializeField] private Text _txtReqA;
    [SerializeField] private GameObject _grupoReqB;
    [SerializeField] private Image _iconeReqB;
    [SerializeField] private Text _txtReqB;
    [SerializeField] private Image _imgBarraProgresso;
    [SerializeField] private RectTransform _rtBarraProgresso;

    [Header("Hotbar de 5 Slots")]
    [SerializeField] private Image[] _fundosSlots;
    [SerializeField] private Image[] _iconesSlots;
    [SerializeField] private Text[] _quantidadesSlots;
    [SerializeField] private Button[] _botoesSlots;
    [SerializeField] private Text _txtItemSelecionado;
    [SerializeField] private Sprite _spriteSlotNormal;
    [SerializeField] private Sprite _spriteSlotSelecionado;

    [Header("Sprites de Ícones")]
    [SerializeField] private Sprite _iconePicareta;
    [SerializeField] private Sprite _iconeEspada;
    [SerializeField] private Sprite _iconeFruta;
    [SerializeField] private Sprite _iconePocaoVida;
    [SerializeField] private Sprite _iconeElixirVel;
    [SerializeField] private Sprite _iconeCadeado;
    [SerializeField] private Sprite _iconeMadeira;
    [SerializeField] private Sprite _iconePedra;
    [SerializeField] private Sprite _iconeCristal;
    [SerializeField] private Sprite _iconeEssencia;
    [SerializeField] private Sprite _iconeRaiz;

    [Header("Aviso / Prompt Acima da Hotbar")]
    [SerializeField] private GameObject _painelAviso;
    [SerializeField] private Text _textoAviso;
    [SerializeField] private float _duracaoAviso = 3.2f;

    private string _promptInteracaoAtual = string.Empty;
    private string _avisoTemporarioAtual = string.Empty;
    private float _tempoFimAviso;
    private int _ultimaVidaExibida = -1;
    private Coroutine _rotinaPulsoCoracoes;

    private void Awake()
    {
        VincularCliquesHotbar();
    }

    private void OnEnable()
    {
        PlayerVida.OnVidaAlterada += AoAlterarVida;
        InventarioAlquimista.OnInventarioAlterado += AtualizarHUD;
        InventarioAlquimista.OnFerramentaAlterada += AtualizarHUD;
        HotbarAlquimista.OnSlotAlterado += AoAlterarSlotHotbar;
        Caldeirao.OnReceitaAlterada += AtualizarHUD;
        Caldeirao.OnReceitaCompleta += AoCompletarReceita;
        RecursoMineravel.OnAvisoJogador += ExibirAvisoTemporario;
        PlayerAcoes.OnPromptInteracaoAlterado += AoAlterarPromptInteracao;
    }

    private void OnDisable()
    {
        PlayerVida.OnVidaAlterada -= AoAlterarVida;
        InventarioAlquimista.OnInventarioAlterado -= AtualizarHUD;
        InventarioAlquimista.OnFerramentaAlterada -= AtualizarHUD;
        HotbarAlquimista.OnSlotAlterado -= AoAlterarSlotHotbar;
        Caldeirao.OnReceitaAlterada -= AtualizarHUD;
        Caldeirao.OnReceitaCompleta -= AoCompletarReceita;
        RecursoMineravel.OnAvisoJogador -= ExibirAvisoTemporario;
        PlayerAcoes.OnPromptInteracaoAlterado -= AoAlterarPromptInteracao;
    }

    private void Start()
    {
        AtualizarHUD();
        AtualizarTextoAviso();
    }

    private void Update()
    {
        if (!string.IsNullOrEmpty(_avisoTemporarioAtual) && Time.unscaledTime >= _tempoFimAviso)
        {
            _avisoTemporarioAtual = string.Empty;
            AtualizarTextoAviso();
        }

        if (Caldeirao.Instance != null && Caldeirao.Instance.EmFervuraFinal)
        {
            AtualizarMissaoCaldeirao();
        }

        PlayerMovement pm = FindAnyObjectByType<PlayerMovement>();
        if (pm != null && pm.BuffVelocidadeAtivo)
        {
            AtualizarRotuloHotbar();
        }
    }

    private void VincularCliquesHotbar()
    {
        if (_botoesSlots == null) return;
        for (int i = 0; i < _botoesSlots.Length; i++)
        {
            int indice = i;
            if (_botoesSlots[i] == null) continue;
            _botoesSlots[i].onClick.RemoveAllListeners();
            _botoesSlots[i].onClick.AddListener(() =>
            {
                SFXManager.Instance?.TocarBotao();
                if (HotbarAlquimista.Instance != null)
                {
                    HotbarAlquimista.Instance.SelecionarSlot(indice);
                }
            });
        }
    }

    private void AoAlterarSlotHotbar(int _)
    {
        AtualizarHotbar();
    }

    public void AtualizarHUD()
    {
        if (PlayerVida.Instance != null)
        {
            AtualizarCoracoes(PlayerVida.Instance.VidaAtual, PlayerVida.Instance.VidaMaxima, false);
        }
        else
        {
            AtualizarCoracoes(5, 5, false);
        }

        AtualizarContadoresRecursos();
        AtualizarMissaoCaldeirao();
        AtualizarHotbar();
    }

    private void AoAlterarVida(int vidaAtual, int vidaMaxima)
    {
        bool animar = _ultimaVidaExibida >= 0 && _ultimaVidaExibida != vidaAtual;
        _ultimaVidaExibida = vidaAtual;
        AtualizarCoracoes(vidaAtual, vidaMaxima, animar);
    }

    private void AtualizarCoracoes(int vidaAtual, int vidaMaxima, bool animarPulso)
    {
        if (_coracoes == null || _coracoes.Length == 0) return;

        for (int i = 0; i < _coracoes.Length; i++)
        {
            if (_coracoes[i] == null) continue;
            bool ativo = i < vidaMaxima;
            _coracoes[i].gameObject.SetActive(ativo);
            if (!ativo) continue;

            bool cheio = i < vidaAtual;
            _coracoes[i].sprite = cheio ? _spriteCoracaoCheio : _spriteCoracaoVazio;
            _coracoes[i].color = Color.white;
        }

        if (animarPulso && isActiveAndEnabled)
        {
            if (_rotinaPulsoCoracoes != null) StopCoroutine(_rotinaPulsoCoracoes);
            _rotinaPulsoCoracoes = StartCoroutine(RotinaPulsoCoracoes());
        }
    }

    private IEnumerator RotinaPulsoCoracoes()
    {
        float duracao = 0.22f;
        float t = 0f;
        while (t < duracao)
        {
            t += Time.unscaledDeltaTime;
            float s = 1f + Mathf.Sin((t / duracao) * Mathf.PI) * 0.22f;
            for (int i = 0; i < _coracoes.Length; i++)
            {
                if (_coracoes[i] != null) _coracoes[i].transform.localScale = Vector3.one * s;
            }
            yield return null;
        }
        for (int i = 0; i < _coracoes.Length; i++)
        {
            if (_coracoes[i] != null) _coracoes[i].transform.localScale = Vector3.one;
        }
        _rotinaPulsoCoracoes = null;
    }

    private void AtualizarContadoresRecursos()
    {
        InventarioAlquimista inv = InventarioAlquimista.Instance;
        if (_txtQtdMadeira != null) _txtQtdMadeira.text = (inv != null ? inv.ObterQuantidade(TipoIngrediente.Madeira) : 0).ToString();
        if (_txtQtdPedra != null) _txtQtdPedra.text = (inv != null ? inv.ObterQuantidade(TipoIngrediente.Pedra) : 0).ToString();
        if (_txtQtdCristal != null) _txtQtdCristal.text = (inv != null ? inv.ObterQuantidade(TipoIngrediente.Cristal) : 0).ToString();
        if (_txtQtdEssencia != null) _txtQtdEssencia.text = (inv != null ? inv.ObterQuantidade(TipoIngrediente.Essencia) : 0).ToString();
        if (_txtQtdFruta != null) _txtQtdFruta.text = (inv != null ? inv.ObterQuantidade(TipoIngrediente.Fruta) : 0).ToString();

        bool mostrarSazonal = TemaEstacao.MostrarSazonalNaHUD;
        Transform painelRec = transform.Find("PainelRecursos");
        if (painelRec != null)
        {
            RectTransform rtPainel = painelRec.GetComponent<RectTransform>();
            if (rtPainel != null) rtPainel.sizeDelta = new Vector2(mostrarSazonal ? 474f : 404f, 48f);

            Transform trIconeSazonal = painelRec.Find("Icone_Raiz");
            if (trIconeSazonal != null)
            {
                trIconeSazonal.gameObject.SetActive(mostrarSazonal);
                Image imgSaz = trIconeSazonal.GetComponent<Image>();
                Sprite spSaz = TemaEstacao.ObterIconeSazonal(_iconeRaiz);
                if (imgSaz != null && spSaz != null) imgSaz.sprite = spSaz;
            }
            Transform trQtdSazonal = painelRec.Find("Qtd_Raiz");
            if (trQtdSazonal != null) trQtdSazonal.gameObject.SetActive(mostrarSazonal);
        }

        if (_txtQtdRaiz != null)
        {
            _txtQtdRaiz.gameObject.SetActive(mostrarSazonal);
            _txtQtdRaiz.text = (inv != null ? inv.ObterQuantidade(TipoIngrediente.Raiz) : 0).ToString();
        }
    }

    private void AtualizarMissaoCaldeirao()
    {
        Caldeirao cald = Caldeirao.Instance != null ? Caldeirao.Instance : FindAnyObjectByType<Caldeirao>();

        if (_txtTituloEstacao != null)
        {
            string nomeTema = TemaEstacao.Instance != null ? TemaEstacao.Instance.NomeEstacao : string.Empty;
            _txtTituloEstacao.text = !string.IsNullOrEmpty(nomeTema)
                ? nomeTema
                : (cald != null ? cald.NomeEstacao : "Ilha 1/5 • Primavera");
        }
        if (_txtSubtituloEtapa != null)
        {
            _txtSubtituloEtapa.text = cald != null ? cald.ObterTituloEtapa() : "Etapa 1/3 — Base Herbal";
        }

        if (cald == null) return;

        bool mostrarReqs = !cald.EmFervuraFinal && !cald.ReceitaConcluida;
        cald.ObterRequisitosEtapa(out TipoIngrediente tipoA, out int atualA, out int metaA, out bool temB, out TipoIngrediente tipoB, out int atualB, out int metaB);

        if (_grupoReqA != null) _grupoReqA.SetActive(mostrarReqs);
        if (mostrarReqs)
        {
            if (_iconeReqA != null) _iconeReqA.sprite = ObterIconeIngrediente(tipoA);
            if (_txtReqA != null)
            {
                _txtReqA.text = $"{atualA}/{metaA}";
                _txtReqA.color = atualA >= metaA ? new Color(0.55f, 1f, 0.62f, 1f) : Color.white;
            }
        }

        if (_grupoReqB != null) _grupoReqB.SetActive(mostrarReqs && temB);
        if (mostrarReqs && temB)
        {
            if (_iconeReqB != null) _iconeReqB.sprite = ObterIconeIngrediente(tipoB);
            if (_txtReqB != null)
            {
                _txtReqB.text = $"{atualB}/{metaB}";
                _txtReqB.color = atualB >= metaB ? new Color(0.55f, 1f, 0.62f, 1f) : Color.white;
            }
        }

        float progresso = cald.ObterProgressoEtapa01();
        if (_rtBarraProgresso != null)
        {
            _rtBarraProgresso.localScale = new Vector3(Mathf.Clamp01(progresso), 1f, 1f);
        }

        if (_imgBarraProgresso != null)
        {
            if (cald.EmFervuraFinal)
            {
                float pulso = 0.82f + Mathf.Sin(Time.time * 10f) * 0.18f;
                _imgBarraProgresso.color = new Color(1f, 0.86f * pulso, 0.22f, 1f);
            }
            else if (cald.ReceitaConcluida)
            {
                _imgBarraProgresso.color = new Color(1f, 0.88f, 0.25f, 1f);
            }
            else if (cald.EtapaAtual == 1)
            {
                _imgBarraProgresso.color = new Color(0.35f, 0.88f, 0.45f, 1f);
            }
            else if (cald.EtapaAtual == 2)
            {
                _imgBarraProgresso.color = new Color(0.28f, 0.86f, 0.98f, 1f);
            }
            else
            {
                _imgBarraProgresso.color = new Color(0.84f, 0.42f, 1f, 1f);
            }
        }
    }

    private void AtualizarHotbar()
    {
        InventarioAlquimista inv = InventarioAlquimista.Instance;
        int slotSelecionado = HotbarAlquimista.Instance != null ? HotbarAlquimista.Instance.SlotAtual : 0;

        if (_fundosSlots != null)
        {
            for (int i = 0; i < _fundosSlots.Length; i++)
            {
                if (_fundosSlots[i] == null) continue;
                bool ativo = (i == slotSelecionado);
                _fundosSlots[i].sprite = ativo ? _spriteSlotSelecionado : _spriteSlotNormal;
                _fundosSlots[i].transform.localScale = ativo ? Vector3.one * 1.07f : Vector3.one;
            }
        }

        if (_iconesSlots != null && _iconesSlots.Length >= 5)
        {
            bool temPic = inv != null && inv.TemPicareta;
            bool temEsp = inv != null && inv.TemEspada;
            int frutas = inv != null ? inv.ObterQuantidade(TipoIngrediente.Fruta) : 0;
            int pocVida = inv != null ? inv.PocoesVida : 0;
            int pocVel = inv != null ? inv.PocoesVelocidade : 0;

            DefinirSlotVisual(0, temPic ? _iconePicareta : _iconeCadeado, temPic ? Color.white : new Color(0.7f, 0.7f, 0.7f, 0.75f), "");
            DefinirSlotVisual(1, temEsp ? _iconeEspada : _iconeCadeado, temEsp ? Color.white : new Color(0.7f, 0.7f, 0.7f, 0.75f), "");
            DefinirSlotVisual(2, _iconeFruta, frutas > 0 ? Color.white : new Color(1f, 1f, 1f, 0.35f), frutas.ToString());
            DefinirSlotVisual(3, _iconePocaoVida, pocVida > 0 ? Color.white : new Color(1f, 1f, 1f, 0.35f), pocVida.ToString());
            DefinirSlotVisual(4, _iconeElixirVel, pocVel > 0 ? Color.white : new Color(1f, 1f, 1f, 0.35f), pocVel.ToString());
        }

        AtualizarRotuloHotbar();
    }

    private void DefinirSlotVisual(int idx, Sprite sp, Color corIcone, string qtd)
    {
        if (_iconesSlots != null && idx < _iconesSlots.Length && _iconesSlots[idx] != null)
        {
            _iconesSlots[idx].sprite = sp;
            _iconesSlots[idx].color = corIcone;
        }
        if (_quantidadesSlots != null && idx < _quantidadesSlots.Length && _quantidadesSlots[idx] != null)
        {
            _quantidadesSlots[idx].text = qtd;
        }
    }

    private void AtualizarRotuloHotbar()
    {
        if (_txtItemSelecionado == null) return;

        string nome = HotbarAlquimista.Instance != null
            ? HotbarAlquimista.Instance.ObterNomeSlotAtual()
            : "Mãos";

        PlayerMovement pm = FindAnyObjectByType<PlayerMovement>();
        if (pm != null && pm.BuffVelocidadeAtivo)
        {
            nome += $"  |  Velocidade +50% ({Mathf.CeilToInt(pm.TempoRestanteBuffVelocidade)}s)";
        }

        _txtItemSelecionado.text = nome;
    }

    private Sprite ObterIconeIngrediente(TipoIngrediente tipo)
    {
        return tipo switch
        {
            TipoIngrediente.Fruta => _iconeFruta,
            TipoIngrediente.Madeira => _iconeMadeira,
            TipoIngrediente.Pedra => _iconePedra,
            TipoIngrediente.Cristal => _iconeCristal,
            TipoIngrediente.Essencia => _iconeEssencia,
            TipoIngrediente.Raiz => TemaEstacao.ObterIconeSazonal(_iconeRaiz),
            _ => _iconeFruta
        };
    }

    private void AoCompletarReceita()
    {
        AtualizarMissaoCaldeirao();
        string estacao = TemaEstacao.Instance != null && !string.IsNullOrEmpty(TemaEstacao.Instance.NomeEstacao)
            ? TemaEstacao.Instance.NomeEstacao
            : (Caldeirao.Instance != null ? Caldeirao.Instance.NomeEstacao : "Ilha");
        ExibirAvisoTemporario($"RECEITA COMPLETA! {estacao} purificada!");
    }

    private void ExibirAvisoTemporario(string mensagem)
    {
        _avisoTemporarioAtual = mensagem;
        _tempoFimAviso = Time.unscaledTime + _duracaoAviso;
        AtualizarTextoAviso();
    }

    private void AoAlterarPromptInteracao(string prompt)
    {
        _promptInteracaoAtual = prompt;
        AtualizarTextoAviso();
    }

    private void AtualizarTextoAviso()
    {
        if (_textoAviso == null) return;

        string mensagemAtiva = !string.IsNullOrEmpty(_avisoTemporarioAtual)
            ? _avisoTemporarioAtual
            : _promptInteracaoAtual;

        bool mostrar = !string.IsNullOrEmpty(mensagemAtiva);
        if (_painelAviso != null)
        {
            _painelAviso.SetActive(mostrar);
        }

        _textoAviso.text = mensagemAtiva;
        _textoAviso.color = !string.IsNullOrEmpty(_avisoTemporarioAtual)
            ? new Color(1f, 0.90f, 0.38f, 1f)
            : Color.white;
    }
}
