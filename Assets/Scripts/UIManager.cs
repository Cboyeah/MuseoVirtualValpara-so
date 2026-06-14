using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    [Header("Paneles")]
    public GameObject panelUI;
    public GameObject panelInfo;
    public GameObject panelChat;
    public GameObject panelQuiz;

    [Header("Textos")]
    public TMP_Text txtNombre;
    public TMP_Text txtDescripcion;
    public TMP_Text txtDatos;

    [Header("Managers")]
    public ChatManager chatManager;
    public QuizManager quizManager;

    public bool PanelAbierto
    {
        get { return panelUI != null && panelUI.activeSelf; }
    }

    void Awake()
    {
        ResolverReferencias();
    }

    void Start()
    {
        PrepararEstadoInicial();
    }

    public void MostrarLugar(LugarData datos)
    {
        if (datos == null)
        {
            Debug.LogWarning("UIManager.MostrarLugar fue llamado sin LugarData.");
            return;
        }

        ResolverReferencias();

        if (panelUI == null)
        {
            Debug.LogError("PanelUI no esta asignado ni existe en la escena.");
            return;
        }

        panelUI.SetActive(true);
        RestaurarPanelesPrincipales();

        if (txtNombre != null)
        {
            txtNombre.text = datos.nombreLugar;
        }

        if (txtDescripcion != null)
        {
            txtDescripcion.text = datos.descripcion;
        }

        if (txtDatos != null)
        {
            txtDatos.text = datos.datosHistoricos;
        }

        if (chatManager != null)
        {
            chatManager.IniciarConversacion(datos);
        }

        PlayerController player = BuscarComponenteEscena<PlayerController>();
        if (player != null)
        {
            player.SetCursorLocked(false);
        }
    }

    public void MostrarQuizCultural()
    {
        ResolverReferencias();

        if (panelUI == null)
        {
            Debug.LogError("PanelUI no esta asignado ni existe en la escena.");
            return;
        }

        panelUI.SetActive(true);

        if (panelInfo != null)
        {
            panelInfo.SetActive(false);
        }

        if (panelChat != null)
        {
            panelChat.SetActive(false);
        }

        if (quizManager != null)
        {
            quizManager.AbrirQuizIndependiente();
        }

        PlayerController player = BuscarComponenteEscena<PlayerController>();
        if (player != null)
        {
            player.SetCursorLocked(false);
        }
    }

    public void CerrarPanel()
    {
        if (quizManager != null)
        {
            quizManager.CerrarQuizSinRestaurarPaneles();
        }

        if (panelUI != null)
        {
            panelUI.SetActive(false);
        }

        PlayerController player = BuscarComponenteEscena<PlayerController>();
        if (player != null)
        {
            player.SetCursorLocked(true);
        }
    }

    private void PrepararEstadoInicial()
    {
        ResolverReferencias();

        if (panelInfo != null)
        {
            panelInfo.SetActive(true);
        }

        if (panelChat != null)
        {
            panelChat.SetActive(true);
        }

        if (panelQuiz != null)
        {
            panelQuiz.SetActive(false);
        }

        if (panelUI != null)
        {
            panelUI.SetActive(false);
        }

        OcultarBotonQuizEnPanelNormal();
    }

    private void RestaurarPanelesPrincipales()
    {
        if (quizManager != null)
        {
            quizManager.CerrarQuizSinRestaurarPaneles();
        }

        if (panelQuiz != null)
        {
            panelQuiz.SetActive(false);
        }

        if (panelInfo != null)
        {
            panelInfo.SetActive(true);
        }

        if (panelChat != null)
        {
            panelChat.SetActive(true);
        }

        OcultarBotonQuizEnPanelNormal();
    }

    private void OcultarBotonQuizEnPanelNormal()
    {
        GameObject btnQuiz = BuscarObjetoEscena("BtnQuiz");
        if (btnQuiz != null)
        {
            btnQuiz.SetActive(false);
        }
    }

    private void ResolverReferencias()
    {
        if (panelUI == null)
        {
            panelUI = BuscarObjetoEscena("PanelUI");
        }

        if (quizManager == null)
        {
            quizManager = BuscarComponenteEscena<QuizManager>();
        }

        if (chatManager == null)
        {
            chatManager = BuscarComponenteEscena<ChatManager>();
        }

        if (panelInfo == null && quizManager != null)
        {
            panelInfo = quizManager.panelInfo;
        }

        if (panelChat == null && quizManager != null)
        {
            panelChat = quizManager.panelChat;
        }

        if (panelQuiz == null && quizManager != null)
        {
            panelQuiz = quizManager.panelQuiz;
        }

        if (panelInfo == null)
        {
            panelInfo = BuscarObjetoEscena("PanelInfo");
        }

        if (panelChat == null)
        {
            panelChat = BuscarObjetoEscena("PanelChat");
        }

        if (panelQuiz == null)
        {
            panelQuiz = BuscarObjetoEscena("PanelQuiz");
        }
    }

    private static GameObject BuscarObjetoEscena(string nombre)
    {
        foreach (GameObject obj in Resources.FindObjectsOfTypeAll<GameObject>())
        {
            if (obj.scene.IsValid() && obj.name == nombre)
            {
                return obj;
            }
        }

        return null;
    }

    private static T BuscarComponenteEscena<T>() where T : Component
    {
        foreach (T component in Resources.FindObjectsOfTypeAll<T>())
        {
            if (component.gameObject.scene.IsValid())
            {
                return component;
            }
        }

        return null;
    }

}
