
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.Networking;
using System.Collections;
using System.Text;
using System;

public class OnboardingManager : MonoBehaviour
{
    [System.Serializable]
    public struct PerguntaData
    {
        [TextArea] public string tituloPergunta;
        [Multiline] public string[] opcoesTexto;
    }

    [Header("Paineis da UI")]
    public GameObject panelCapa;
    public GameObject cardOQueSaoBets;
    public GameObject painelQuestionario;

    [Header("Elementos do Questionario")]
    public TMP_Text textoPasso;
    public TMP_Text textoPorcentagem;
    public Image progressBarFill;
    public TMP_Text textoPergunta;
    public OpcaoQuestionario[] opcoesUI;

    [Header("Botoes de Navegacao")]
    public Button botaoVoltar;
    public Button botaoProxima;
    public TMP_Text textoBotaoProxima;
    public Image imagemBotaoProxima;

    [Header("Cores")]
    public Color corBotaoAtivo = new Color32(255, 45, 85, 255);
    public Color corBotaoInativo = new Color32(32, 34, 48, 255);

    [Header("Lista de Perguntas da Pesquisa")]
    public PerguntaData[] perguntas;

    private int indiceAtual = 0;
    private int[] respostasUsuario;
    private int opcaoSelecionadaAtual = -1;
    private bool enviandoRespostas = false;

    private const string URL_PLANILHA =
        "https://script.google.com/macros/s/AKfycbwi7DcCOfanwhVl6er9aOm0Zsxc0eYZvNALMB2At0yTIQBvS7q36STeG9lY0FX836rY/exec";

    private const string CHAVE_CODIGO = "CodigoParticipante";

    [System.Serializable]
    private class DadosPesquisa
    {
        public string codigo;
        public string etapa;
        public string perfil;
        public string[] respostas;
    }

    private void Start()
    {
        if (perguntas != null && perguntas.Length > 0)
        {
            respostasUsuario = new int[perguntas.Length];

            for (int i = 0; i < respostasUsuario.Length; i++)
                respostasUsuario[i] = -1;
        }

        if (!PlayerPrefs.HasKey(CHAVE_CODIGO))
        {
            PlayerPrefs.SetString(
                CHAVE_CODIGO,
                Guid.NewGuid().ToString("N")
            );
            PlayerPrefs.Save();
        }

        DesativarBotaoProxima();
        AtualizarInterfacePergunta();
    }

    public void AbrirCardInfo()
    {
        if (cardOQueSaoBets != null)
            cardOQueSaoBets.SetActive(true);
    }

    public void FecharCardInfo()
    {
        if (cardOQueSaoBets != null)
            cardOQueSaoBets.SetActive(false);
    }

    public void AvancarParaQuestionario()
    {
        if (cardOQueSaoBets != null)
            cardOQueSaoBets.SetActive(false);

        if (panelCapa != null)
            panelCapa.SetActive(false);

        if (painelQuestionario != null)
            painelQuestionario.SetActive(true);

        AtualizarInterfacePergunta();
    }

    public void SelecionarOpcao(int indiceOpcao)
    {
        if (enviandoRespostas) return;

        if (indiceAtual < 0 || indiceAtual >= respostasUsuario.Length)
            return;

        opcaoSelecionadaAtual = indiceOpcao;
        respostasUsuario[indiceAtual] = indiceOpcao;

        for (int i = 0; i < opcoesUI.Length; i++)
        {
            if (opcoesUI[i] != null)
                opcoesUI[i].DefinirSelecionada(i == indiceOpcao);
        }

        AtivarBotaoProxima();
    }

    public void BotaoProximaClicado()
    {
        if (enviandoRespostas) return;
        if (opcaoSelecionadaAtual == -1) return;

        if (indiceAtual >= perguntas.Length - 1)
        {
            StartCoroutine(SalvarRespostasEIniciarJogo());
            return;
        }

        indiceAtual++;
        AtualizarInterfacePergunta();
    }

    public void BotaoVoltarClicado()
    {
        if (enviandoRespostas) return;

        if (indiceAtual > 0)
        {
            indiceAtual--;
            AtualizarInterfacePergunta();
        }
        else
        {
            if (painelQuestionario != null)
                painelQuestionario.SetActive(false);

            if (panelCapa != null)
                panelCapa.SetActive(true);
        }
    }

    private void AtualizarInterfacePergunta()
    {
        if (perguntas == null || perguntas.Length == 0)
            return;

        PerguntaData pAtual = perguntas[indiceAtual];

        if (textoPergunta != null)
            textoPergunta.text = pAtual.tituloPergunta;

        for (int i = 0; i < opcoesUI.Length; i++)
        {
            if (opcoesUI[i] == null) continue;

            if (i < pAtual.opcoesTexto.Length)
            {
                opcoesUI[i].gameObject.SetActive(true);
                opcoesUI[i].AtualizarTexto(pAtual.opcoesTexto[i]);
            }
            else
            {
                opcoesUI[i].gameObject.SetActive(false);
            }
        }

        opcaoSelecionadaAtual = respostasUsuario[indiceAtual];

        for (int i = 0; i < opcoesUI.Length; i++)
        {
            if (opcoesUI[i] != null)
                opcoesUI[i].DefinirSelecionada(i == opcaoSelecionadaAtual);
        }

        if (opcaoSelecionadaAtual != -1)
            AtivarBotaoProxima();
        else
            DesativarBotaoProxima();

        int passoAtual = indiceAtual + 1;
        int totalPassos = perguntas.Length;

        if (textoPasso != null)
            textoPasso.text = passoAtual.ToString("00") +
                " / " + totalPassos.ToString("00");

        float porcentagem = ((float)passoAtual / totalPassos) * 100f;

        if (textoPorcentagem != null)
            textoPorcentagem.text = Mathf.RoundToInt(porcentagem) + "%";

        if (progressBarFill != null)
            progressBarFill.fillAmount = (float)passoAtual / totalPassos;

        if (textoBotaoProxima != null)
        {
            textoBotaoProxima.text =
                indiceAtual == totalPassos - 1
                ? "FINALIZAR >"
                : "PRÓXIMA >";
        }
    }

    private void AtivarBotaoProxima()
    {
        if (botaoProxima != null)
            botaoProxima.interactable = true;

        if (imagemBotaoProxima != null)
            imagemBotaoProxima.color = corBotaoAtivo;
    }

    private void DesativarBotaoProxima()
    {
        if (botaoProxima != null)
            botaoProxima.interactable = false;

        if (imagemBotaoProxima != null)
            imagemBotaoProxima.color = corBotaoInativo;
    }

    private IEnumerator SalvarRespostasEIniciarJogo()
    {
        enviandoRespostas = true;

        if (botaoProxima != null)
            botaoProxima.interactable = false;

        string perfilStr = "Não informado";

        if (respostasUsuario.Length > 0 && respostasUsuario[0] != -1)
        {
            if (respostasUsuario[0] == 0)
                perfilStr = "Adolescente (12-17)";
            else if (respostasUsuario[0] == 1)
                perfilStr = "Jovem Adulto (18-24)";
            else if (respostasUsuario[0] == 2)
                perfilStr = "Adulto (25-39)";
            else
                perfilStr = "Adulto (+40)";
        }

        PlayerPrefs.SetString("PerfilUsuario", perfilStr);

        string[] respostasTexto = new string[perguntas.Length];

        for (int i = 0; i < perguntas.Length; i++)
        {
            int escolha = respostasUsuario[i];

            string resposta = escolha >= 0 &&
                escolha < perguntas[i].opcoesTexto.Length
                ? perguntas[i].opcoesTexto[escolha]
                : "Sem resposta";

            respostasTexto[i] =
                perguntas[i].tituloPergunta + ": " + resposta;
        }

        DadosPesquisa dados = new DadosPesquisa
        {
            codigo = PlayerPrefs.GetString(CHAVE_CODIGO),
            etapa = "Inicial",
            perfil = perfilStr,
            respostas = respostasTexto
        };

        string json = JsonUtility.ToJson(dados);

        byte[] corpo = Encoding.UTF8.GetBytes(json);

        using (UnityWebRequest requisicao =
            new UnityWebRequest(URL_PLANILHA, "POST"))
        {
            requisicao.uploadHandler = new UploadHandlerRaw(corpo);
            requisicao.downloadHandler = new DownloadHandlerBuffer();

            requisicao.SetRequestHeader(
                "Content-Type",
                "text/plain;charset=utf-8"
            );

            yield return requisicao.SendWebRequest();

            if (requisicao.result == UnityWebRequest.Result.Success)
            {
                Debug.Log("Respostas iniciais enviadas com sucesso!");

                PlayerPrefs.Save();

                SceneManager.LoadScene("Scene_Jogo");
            }
            else
            {
                Debug.LogError(
                    "Erro ao enviar respostas: " +
                    requisicao.error +
                    " | Resposta: " +
                    requisicao.downloadHandler.text
                );

                enviandoRespostas = false;

                if (botaoProxima != null)
                    botaoProxima.interactable = true;
            }
        }
    }
}
