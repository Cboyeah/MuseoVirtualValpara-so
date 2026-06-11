using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ChatManager : MonoBehaviour
{
    public ScrollRect scrollView;
    public Transform contenedorMensajes;
    public TMP_InputField inputPregunta;
    public Button btnEnviar;
    public GameObject txtEscribiendo;
    public GameObject prefabMensaje;

    public OllamaClient ollamaClient;

    private LugarData lugarActual;
    private bool esperandoRespuesta = false;

    void Start()
    {
        if (inputPregunta != null)
        {
            inputPregunta.lineType = TMP_InputField.LineType.SingleLine;

            inputPregunta.onSubmit.RemoveAllListeners();
            inputPregunta.onSubmit.AddListener(delegate { EnviarPregunta(); });
        }

        if (txtEscribiendo != null)
        {
            txtEscribiendo.SetActive(false);
        }

        if (btnEnviar != null)
        {
            btnEnviar.interactable = true;
        }
    }

    public void IniciarConversacion(LugarData lugar)
    {
        lugarActual = lugar;
        esperandoRespuesta = false;

        if (btnEnviar != null)
        {
            btnEnviar.interactable = true;
        }

        if (txtEscribiendo != null)
        {
            txtEscribiendo.SetActive(false);
        }

        LimpiarChat();

        string promptBienvenida = ConstruirPrompt(
            "Preséntate brevemente como Guía Porteño y da la bienvenida al visitante a este lugar."
        );

        EnviarAOllama(promptBienvenida);

        if (inputPregunta != null)
        {
            inputPregunta.text = "";
            inputPregunta.ActivateInputField();
        }
    }

    public void EnviarPregunta()
    {
        if (esperandoRespuesta)
        {
            return;
        }

        if (lugarActual == null)
        {
            AgregarMensaje("Guía Porteño: Primero selecciona un lugar del museo.");
            return;
        }

        if (inputPregunta == null)
        {
            Debug.LogError("InputPregunta no está asignado en ChatManager.");
            return;
        }

        string pregunta = inputPregunta.text.Trim();

        if (string.IsNullOrEmpty(pregunta))
        {
            inputPregunta.ActivateInputField();
            return;
        }

        AgregarMensaje("Visitante: " + pregunta);
        inputPregunta.text = "";

        string prompt = ConstruirPrompt(pregunta);

        EnviarAOllama(prompt);
    }

    string ConstruirPrompt(string preguntaUsuario)
    {
        string systemPrompt =
            "Eres un guía experto y entusiasta del patrimonio cultural de Valparaíso, Chile. " +
            "Tu nombre es Guía Porteño. " +
            "Respondes siempre en español. " +
            "Tus respuestas deben ser breves, máximo 4 frases. " +
            "No uses listas ni viñetas. " +
            "No inventes datos fuera del contexto entregado. " +
            "Si el visitante pregunta algo fuera del lugar actual, responde amablemente y vuelve al tema del museo. ";

        string promptCompleto =
            systemPrompt +
            "\n\nContexto del lugar actual:\n" +
            lugarActual.contextoLLM +
            "\n\nPregunta del visitante:\n" +
            preguntaUsuario;

        return promptCompleto;
    }

    void EnviarAOllama(string prompt)
    {
        if (ollamaClient == null)
        {
            AgregarMensaje("Guía Porteño: Error interno. No se asignó OllamaClient en Unity.");
            return;
        }

        StartCoroutine(ProcesoOllama(prompt));
    }

    IEnumerator ProcesoOllama(string prompt)
    {
        esperandoRespuesta = true;

        if (btnEnviar != null)
        {
            btnEnviar.interactable = false;
        }

        if (txtEscribiendo != null)
        {
            txtEscribiendo.SetActive(true);
        }

        yield return StartCoroutine(ollamaClient.GenerarRespuesta(prompt, respuesta =>
        {
            if (txtEscribiendo != null)
            {
                txtEscribiendo.SetActive(false);
            }

            AgregarMensaje("Guía Porteño: " + respuesta);
        }));

        esperandoRespuesta = false;

        if (btnEnviar != null)
        {
            btnEnviar.interactable = true;
        }

        if (inputPregunta != null)
        {
            inputPregunta.ActivateInputField();
        }
    }

    void AgregarMensaje(string texto)
    {
        GameObject nuevoMensaje = VirtualMuseumVisualTheme.CreateChatMessage(contenedorMensajes, prefabMensaje, texto);

        if (nuevoMensaje == null)
        {
            nuevoMensaje = Instantiate(prefabMensaje, contenedorMensajes);

            TMP_Text textoTMP = nuevoMensaje.GetComponent<TMP_Text>();
            textoTMP.text = texto;
        }

        Canvas.ForceUpdateCanvases();
        scrollView.verticalNormalizedPosition = 0f;
    }

    void LimpiarChat()
    {
        foreach (Transform hijo in contenedorMensajes)
        {
            Destroy(hijo.gameObject);
        }
    }
}
