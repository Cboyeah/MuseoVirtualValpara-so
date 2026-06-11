using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    public GameObject panelUI;

    public TMP_Text txtNombre;
    public TMP_Text txtDescripcion;
    public TMP_Text txtDatos;

    public ChatManager chatManager;
    public QuizManager quizManager;

    public bool PanelAbierto
    {
        get { return panelUI.activeSelf; }
    }

    void Start()
    {
        panelUI.SetActive(false);
    }

    public void MostrarLugar(LugarData datos)
    {
        panelUI.SetActive(true);

        txtNombre.text = datos.nombreLugar;
        txtDescripcion.text = datos.descripcion;
        txtDatos.text = datos.datosHistoricos;

        if (chatManager != null)
        {
            chatManager.IniciarConversacion(datos);
        }

        PlayerController player = FindObjectOfType<PlayerController>();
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
        panelUI.SetActive(false);

        PlayerController player = FindObjectOfType<PlayerController>();
        if (player != null)
        {
            player.SetCursorLocked(true);
        }

            
        
    }


}