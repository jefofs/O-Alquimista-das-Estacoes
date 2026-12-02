using UnityEngine;
using UnityEngine.UI;

public class HUDReceita : MonoBehaviour
{
    [Header("Painel Superior Esquerdo")]
    [SerializeField] private Text _textoVida;
    [SerializeField] private Text _textoMochila;
    [SerializeField] private Text _textoFerramenta;
    [SerializeField] private Text _textoCaldeirao;

    [Header("Aviso / Prompt Inferior")]
    [SerializeField] private GameObject _painelAviso;
    [SerializeField] private Text _textoAviso;
    [SerializeField] private float _duracaoAviso = 3.2f;

    private string _promptInteracaoAtual = string.Empty;
    private string _avisoTemporarioAtual = string.Empty;
    private float _tempoFimAviso;

    private void OnEnable()
    {
        PlayerVida.OnVidaAlterada += AoAlterarVida;
        InventarioAlquimista.OnInventarioAlterado += AtualizarHUD;
        InventarioAlquimista.OnFerramentaAlterada += AtualizarHUD;
        PlayerAcoes.OnFerramentaSelecionadaAlterada += AoAlterarFerramentaSelecionada;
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
        PlayerAcoes.OnFerramentaSelecionadaAlterada -= AoAlterarFerramentaSelecionada;
        Caldeirao.OnReceitaAlterada -= AtualizarHUD;
        Caldeirao.OnReceitaCompleta -= AoCompletarReceita;
        RecursoMineravel.OnAvisoJogador -= ExibirAvisoTemporario;
        PlayerAcoes.OnPromptInteracaoAlterado -= AoAlterarPromptInteracao;
    }

    private void Start()
    {
        AtualizarHUD();
        AtualizarTextoAvisoInferior();
    }

    private void Update()
    {
        if (!string.IsNullOrEmpty(_avisoTemporarioAtual) && Time.unscaledTime >= _tempoFimAviso)
        {
            _avisoTemporarioAtual = string.Empty;
            AtualizarTextoAvisoInferior();
        }

        // Atualizar contagem regressiva da Fervura Final e do Buff de Velocidade
        if (Caldeirao.Instance != null && Caldeirao.Instance.EmFervuraFinal)
        {
            AtualizarTextoCaldeirao();
        }

        PlayerMovement pm = FindAnyObjectByType<PlayerMovement>();
        if (pm != null && pm.BuffVelocidadeAtivo)
        {
            AtualizarTextoFerramenta();
        }
    }

    private void AoAlterarFerramentaSelecionada(FerramentaEquipada _)
    {
        AtualizarTextoFerramenta();
    }

    public void AtualizarHUD()
    {
        if (PlayerVida.Instance != null)
        {
            AoAlterarVida(PlayerVida.Instance.VidaAtual, PlayerVida.Instance.VidaMaxima);
        }
        else if (_textoVida != null)
        {
            _textoVida.text = "Vida: 5/5";
        }

        AtualizarTextoMochila();
        AtualizarTextoFerramenta();
        AtualizarTextoCaldeirao();
    }

    private void AoAlterarVida(int vidaAtual, int vidaMaxima)
    {
        if (_textoVida == null) return;

        _textoVida.text = $"Vida: {vidaAtual}/{vidaMaxima}";
        if (vidaAtual <= 1)
        {
            _textoVida.color = new Color(1f, 0.35f, 0.35f, 1f);
        }
        else if (vidaAtual <= 2)
        {
            _textoVida.color = new Color(1f, 0.72f, 0.25f, 1f);
        }
        else
        {
            _textoVida.color = new Color(0.45f, 1f, 0.55f, 1f);
        }
    }

    private void AtualizarTextoMochila()
    {
        if (_textoMochila == null) return;

        int madeira = 0;
        int pedra = 0;
        int frutas = 0;
        int cristais = 0;
        int essencia = 0;

        if (InventarioAlquimista.Instance != null)
        {
            madeira = InventarioAlquimista.Instance.ObterQuantidade(TipoIngrediente.Madeira);
            pedra = InventarioAlquimista.Instance.ObterQuantidade(TipoIngrediente.Pedra);
            frutas = InventarioAlquimista.Instance.ObterQuantidade(TipoIngrediente.Fruta);
            cristais = InventarioAlquimista.Instance.ObterQuantidade(TipoIngrediente.Cristal);
            essencia = InventarioAlquimista.Instance.ObterQuantidade(TipoIngrediente.Essencia);
        }

        _textoMochila.text = $"Mochila -> Madeira: {madeira} | Pedra: {pedra} | Frutas: {frutas} | Cristais: {cristais} | Essência: {essencia}";
    }

    private void AtualizarTextoFerramenta()
    {
        if (_textoFerramenta == null) return;

        string nomeFerramenta = "Mãos";
        Color cor = new Color(0.88f, 0.88f, 0.88f, 1f);

        if (PlayerAcoes.Instance != null)
        {
            if (PlayerAcoes.Instance.FerramentaAtual == FerramentaEquipada.Espada)
            {
                nomeFerramenta = "Espada Alquímica [2]";
                cor = new Color(0.50f, 0.96f, 1f, 1f);
            }
            else if (PlayerAcoes.Instance.FerramentaAtual == FerramentaEquipada.Picareta)
            {
                nomeFerramenta = "Picareta [1]";
                cor = new Color(0.74f, 0.88f, 1f, 1f);
            }
        }

        int pocVida = InventarioAlquimista.Instance != null ? InventarioAlquimista.Instance.PocoesVida : 0;
        int pocVel = InventarioAlquimista.Instance != null ? InventarioAlquimista.Instance.PocoesVelocidade : 0;

        string sufixoBuff = string.Empty;
        PlayerMovement pm = FindAnyObjectByType<PlayerMovement>();
        if (pm != null && pm.BuffVelocidadeAtivo)
        {
            sufixoBuff = $" [Vel. {Mathf.CeilToInt(pm.TempoRestanteBuffVelocidade)}s]";
        }

        _textoFerramenta.text = $"Equipado: {nomeFerramenta} | Poções [F]: {pocVida} | Velocidade [Q]: {pocVel}{sufixoBuff}";
        _textoFerramenta.color = cor;
    }

    private void AtualizarTextoCaldeirao()
    {
        if (_textoCaldeirao == null) return;

        Caldeirao caldeirao = Caldeirao.Instance != null
            ? Caldeirao.Instance
            : FindAnyObjectByType<Caldeirao>();

        if (caldeirao == null)
        {
            _textoCaldeirao.text = "Etapa 1/3 — Base Herbal: Frutas 0/4 | Madeira 0/4";
            return;
        }

        _textoCaldeirao.text = caldeirao.ObterTextoEtapaHUD();
        _textoCaldeirao.color = caldeirao.EmFervuraFinal
            ? new Color(1f, 0.86f, 0.28f, 1f)
            : new Color(1f, 0.92f, 0.52f, 1f);
    }

    private void AoCompletarReceita()
    {
        if (_textoCaldeirao != null)
        {
            _textoCaldeirao.text = "Receita Completa! Ilha Purificada!";
        }
        ExibirAvisoTemporario("RECEITA COMPLETA! Ilha da Primavera purificada!");
    }

    private void ExibirAvisoTemporario(string mensagem)
    {
        _avisoTemporarioAtual = mensagem;
        _tempoFimAviso = Time.unscaledTime + _duracaoAviso;
        AtualizarTextoAvisoInferior();
    }

    private void AoAlterarPromptInteracao(string prompt)
    {
        _promptInteracaoAtual = prompt;
        AtualizarTextoAvisoInferior();
    }

    private void AtualizarTextoAvisoInferior()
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
            ? new Color(1f, 0.88f, 0.35f, 1f)
            : Color.white;
    }
}
