
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class TelaFinalController : MonoBehaviour
{
    [Header("Componentes de Texto da Interface")]
    public TextMeshProUGUI txtPerfil;
    public TextMeshProUGUI txtSaldoFinal;
    public TextMeshProUGUI txtMedidoresFinais;
    public TextMeshProUGUI txtMensagemEducativa;
    public TextMeshProUGUI txtCodigoParticipante;

    [Header("Estatísticas da Simulação")]
    public TextMeshProUGUI txtGanhoTotal;
    public TextMeshProUGUI txtRodadas;

    void Start()
    {
        // Garante que o mouse vai aparecer e funcionar na tela de menu
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // Recupera os dados salvos no GameManager
        string perfil = PlayerPrefs.GetString("PerfilUsado", "JOVEM");
        float saldo = PlayerPrefs.GetFloat("SaldoFinal", 0f);
        float ganho = PlayerPrefs.GetFloat("GanhoTotalFinal", 0f);
        int rodadas = PlayerPrefs.GetInt("TotalRodadasFinal", 0);

        float dopa = PlayerPrefs.GetFloat("DopaminaFinal", 50f);
        float sani = PlayerPrefs.GetFloat("SanidadeFinal", 70f);
        float cont = PlayerPrefs.GetFloat("ControleFinal", 50f);
        float fiss = PlayerPrefs.GetFloat("FissuraFinal", 30f);
        float perc = PlayerPrefs.GetFloat("PercepcaoFinal", 80f);
        float aten = PlayerPrefs.GetFloat("AtencaoFinal", 100f);

        // Recupera o código anônimo do participante
        string codigo = PlayerPrefs.GetString("CodigoParticipante", "Não disponível");

        // Atualiza os textos principais
        if (txtPerfil != null)
            txtPerfil.text = "PERFIL ANALISADO:\n" + perfil.ToUpper();

        if (txtSaldoFinal != null)
            txtSaldoFinal.text = "R$ " + saldo.ToString("F2");

        if (txtGanhoTotal != null)
            txtGanhoTotal.text = "R$ " + ganho.ToString("F2");

        if (txtRodadas != null)
            txtRodadas.text = rodadas.ToString();

        if (txtCodigoParticipante != null)
            txtCodigoParticipante.text = "SEU CÓDIGO DE PARTICIPANTE:\n" + codigo;

        // Monta a lista dos indicadores finais
        if (txtMedidoresFinais != null)
        {
            txtMedidoresFinais.text = "ESTADO BIOLÓGICO FINAL:\n" +
                                     "• Dopamina: " + dopa.ToString("F0") + "%\n" +
                                     "• Sanidade: " + sani.ToString("F0") + "%\n" +
                                     "• Controle de Impulso: " + cont.ToString("F0") + "%\n" +
                                     "• Fissura por Jogo: " + fiss.ToString("F0") + "%\n" +
                                     "• Percepção da Realidade: " + perc.ToString("F0") + "%\n" +
                                     "• Atenção Externa: " + aten.ToString("F0") + "%";
        }

        // Gera o diagnóstico educativo
        if (txtMensagemEducativa != null)
        {
            if (saldo <= 0)
            {
                txtMensagemEducativa.text = "DIAGNÓSTICO: O ALGORITMO VENCEU.\n\nA busca compulsiva por recuperar o dinheiro liberou picos artificiais de dopamina, destruindo o controle de impulso do indivíduo. Na vida real, as apostas alteram a química do cérebro de forma idêntica a dependências químicas graves.";
            }
            else
            {
                txtMensagemEducativa.text = "DIAGNÓSTICO: CICLO DE DEPENDÊNCIA ATIVO.\n\nMesmo restando saldo, os níveis hormonais indicam alta vulnerabilidade. O cérebro reage a 'quase vitórias' da mesma forma que a ganhos reais, estimulando a insistência e preparando o terreno para a perda total subsequente.";
            }
        }
    }

    // Botão NOVA SIMULAÇÃO
    public void ReiniciarSimulacao()
    {
        SceneManager.LoadScene("Scene_Jogo");
    }

    // Botão SAIR
    public void SairDoJogo()
    {
        SceneManager.LoadScene("Scene_Inicial");
    }

    // Botão RESPONDER PESQUISA
    public void AbrirFormularioPesquisa()
    {
        Application.OpenURL("https://docs.google.com/forms/d/e/1FAIpQLSex4gOau7d0mIEw25oahWvglrF_axy46ZNnVoDh8G8fAagFFQ/viewform?usp=sharing&ouid=111376835027073871030");
    }
}
