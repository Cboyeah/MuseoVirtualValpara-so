using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

[System.Serializable]
public class PreguntaQuizGeneral
{
    public string pregunta;
    public string opcionA;
    public string opcionB;
    public string opcionC;
    public int respuestaCorrecta;
    public string explicacion;

    public PreguntaQuizGeneral(string pregunta, string opcionA, string opcionB, string opcionC, int respuestaCorrecta, string explicacion)
    {
        this.pregunta = pregunta;
        this.opcionA = opcionA;
        this.opcionB = opcionB;
        this.opcionC = opcionC;
        this.respuestaCorrecta = respuestaCorrecta;
        this.explicacion = explicacion;
    }
}

public class QuizManager : MonoBehaviour
{
    private static readonly Color QuizBlue = new Color(0.20f, 0.12f, 0.07f);
    private static readonly Color QuizRed = new Color(0.55f, 0.12f, 0.08f);
    private static readonly Color QuizGreen = new Color(0.20f, 0.42f, 0.20f);
    private static readonly Color QuizWhite = new Color(1f, 0.90f, 0.68f);
    private static readonly Color QuizText = new Color(0.23f, 0.16f, 0.10f);

    [Header("Paneles")]
    public GameObject panelInfo;
    public GameObject panelChat;
    public GameObject panelQuiz;

    [Header("Textos")]
    public TMP_Text txtTituloQuiz;
    public TMP_Text txtProgresoQuiz;
    public TMP_Text txtPreguntaQuiz;
    public TMP_Text txtFeedbackQuiz;

    [Header("Botones")]
    public Button btnOpcionA;
    public Button btnOpcionB;
    public Button btnOpcionC;
    public Button btnSiguienteQuiz;

    private List<PreguntaQuizGeneral> bancoPreguntas = new List<PreguntaQuizGeneral>();
    private List<PreguntaQuizGeneral> preguntasSeleccionadas = new List<PreguntaQuizGeneral>();

    private int indiceActual = 0;
    private int puntaje = 0;
    private bool respondido = false;
    private bool restaurarPanelesAlCerrar = true;

    void Awake()
    {
        CargarBancoPreguntas();
    }

    void Start()
    {
        if (panelQuiz != null)
        {
            panelQuiz.SetActive(false);
        }

        if (btnSiguienteQuiz != null)
        {
            btnSiguienteQuiz.gameObject.SetActive(true);
            btnSiguienteQuiz.interactable = false;
        }
    }

    public void AbrirQuiz()
    {
        AbrirQuiz(true);
    }

    public void AbrirQuizIndependiente()
    {
        AbrirQuiz(false);
    }

    private void AbrirQuiz(bool restaurarPanelesAlCerrar)
    {
        this.restaurarPanelesAlCerrar = restaurarPanelesAlCerrar;

        if (panelInfo != null)
        {
            panelInfo.SetActive(false);
        }

        if (panelChat != null)
        {
            panelChat.SetActive(false);
        }

        if (panelQuiz != null)
        {
            panelQuiz.SetActive(true);
        }

        indiceActual = 0;
        puntaje = 0;

        SeleccionarPreguntasAleatorias();
        RestaurarBotonesOpciones();
        MostrarPregunta();
    }

    void SeleccionarPreguntasAleatorias()
    {
        preguntasSeleccionadas.Clear();

        List<PreguntaQuizGeneral> copia = new List<PreguntaQuizGeneral>(bancoPreguntas);

        for (int i = 0; i < copia.Count; i++)
        {
            int randomIndex = Random.Range(i, copia.Count);
            PreguntaQuizGeneral temp = copia[i];
            copia[i] = copia[randomIndex];
            copia[randomIndex] = temp;
        }

        int cantidad = Mathf.Min(10, copia.Count);

        for (int i = 0; i < cantidad; i++)
        {
            preguntasSeleccionadas.Add(copia[i]);
        }
    }

    void MostrarPregunta()
    {
        if (indiceActual >= preguntasSeleccionadas.Count)
        {
            MostrarResultadoFinal();
            return;
        }

        respondido = false;

        PreguntaQuizGeneral preguntaActual = preguntasSeleccionadas[indiceActual];

        txtTituloQuiz.text = "Quiz Cultural de Valpara\u00EDso";
        txtProgresoQuiz.text = "Pregunta " + (indiceActual + 1) + " de " + preguntasSeleccionadas.Count;
        txtPreguntaQuiz.text = preguntaActual.pregunta;
        txtFeedbackQuiz.text = "";
        txtFeedbackQuiz.color = QuizText;

        SetTextoBoton(btnOpcionA, preguntaActual.opcionA);
        SetTextoBoton(btnOpcionB, preguntaActual.opcionB);
        SetTextoBoton(btnOpcionC, preguntaActual.opcionC);
        RestaurarEstiloBotonesOpciones();

        btnOpcionA.interactable = true;
        btnOpcionB.interactable = true;
        btnOpcionC.interactable = true;

        btnSiguienteQuiz.gameObject.SetActive(true);
        btnSiguienteQuiz.interactable = false;
    }

    void SetTextoBoton(Button boton, string texto)
    {
        TMP_Text textoBoton = boton.GetComponentInChildren<TMP_Text>();

        if (textoBoton != null)
        {
            textoBoton.text = texto;
            textoBoton.enableAutoSizing = true;
            textoBoton.fontSizeMin = 13f;
            textoBoton.fontSizeMax = 17f;
            textoBoton.textWrappingMode = TextWrappingModes.Normal;
            textoBoton.overflowMode = TextOverflowModes.Ellipsis;
            textoBoton.alignment = TextAlignmentOptions.Center;
            textoBoton.margin = new Vector4(18f, 8f, 18f, 8f);
            textoBoton.lineSpacing = -4f;
        }
    }

    public void Responder(int opcionSeleccionada)
    {
        if (respondido)
        {
            return;
        }

        respondido = true;

        PreguntaQuizGeneral preguntaActual = preguntasSeleccionadas[indiceActual];

        bool correcta = opcionSeleccionada == preguntaActual.respuestaCorrecta;

        if (correcta)
        {
            puntaje++;
            txtFeedbackQuiz.text = "Correcto. " + preguntaActual.explicacion;
            txtFeedbackQuiz.color = QuizGreen;
        }
        else
        {
            txtFeedbackQuiz.text = "Incorrecto. " + preguntaActual.explicacion;
            txtFeedbackQuiz.color = QuizRed;
        }

        PintarRespuesta(btnOpcionA, opcionSeleccionada, preguntaActual.respuestaCorrecta, 0);
        PintarRespuesta(btnOpcionB, opcionSeleccionada, preguntaActual.respuestaCorrecta, 1);
        PintarRespuesta(btnOpcionC, opcionSeleccionada, preguntaActual.respuestaCorrecta, 2);

        btnOpcionA.interactable = false;
        btnOpcionB.interactable = false;
        btnOpcionC.interactable = false;

        btnSiguienteQuiz.gameObject.SetActive(true);
        btnSiguienteQuiz.interactable = true;

        TMP_Text textoSiguiente = btnSiguienteQuiz.GetComponentInChildren<TMP_Text>();

        if (textoSiguiente != null)
        {
            if (indiceActual == preguntasSeleccionadas.Count - 1)
            {
                textoSiguiente.text = "Ver resultado";
            }
            else
            {
                textoSiguiente.text = "Siguiente";
            }
        }
    }

    public void SiguientePregunta()
    {
        indiceActual++;
        MostrarPregunta();
    }

    void MostrarResultadoFinal()
    {
        txtTituloQuiz.text = "Resultado del quiz";
        txtProgresoQuiz.text = "Finalizado";
        txtPreguntaQuiz.text = "Obtuviste " + puntaje + " de " + preguntasSeleccionadas.Count + " respuestas correctas.";
        txtFeedbackQuiz.text = "Gracias por participar en el quiz cultural del Museo Virtual de Valparaíso.";

        btnOpcionA.gameObject.SetActive(false);
        btnOpcionB.gameObject.SetActive(false);
        btnOpcionC.gameObject.SetActive(false);
        btnSiguienteQuiz.gameObject.SetActive(true);
        btnSiguienteQuiz.interactable = false;
    }

    public void CerrarQuiz()
    {
        if (panelQuiz != null)
        {
            panelQuiz.SetActive(false);
        }

        if (!restaurarPanelesAlCerrar)
        {
            RestaurarBotonesOpciones();
            CerrarContenedorQuizIndependiente();
            restaurarPanelesAlCerrar = true;
            return;
        }

        if (panelInfo != null)
        {
            panelInfo.SetActive(true);
        }

        if (panelChat != null)
        {
            panelChat.SetActive(true);
        }

        RestaurarBotonesOpciones();
    }

    public void CerrarQuizSinRestaurarPaneles()
    {
        if (panelQuiz != null)
        {
            panelQuiz.SetActive(false);
        }

        RestaurarBotonesOpciones();
        restaurarPanelesAlCerrar = true;
    }

    private void CerrarContenedorQuizIndependiente()
    {
        GameObject panelUI = BuscarObjetoEscena("PanelUI");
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

    void RestaurarBotonesOpciones()
    {
        btnOpcionA.gameObject.SetActive(true);
        btnOpcionB.gameObject.SetActive(true);
        btnOpcionC.gameObject.SetActive(true);

        btnOpcionA.interactable = true;
        btnOpcionB.interactable = true;
        btnOpcionC.interactable = true;
        RestaurarEstiloBotonesOpciones();

        if (btnSiguienteQuiz != null)
        {
            btnSiguienteQuiz.gameObject.SetActive(true);
            btnSiguienteQuiz.interactable = false;
        }
    }

    void PintarRespuesta(Button boton, int seleccionada, int correcta, int indice)
    {
        if (boton == null)
        {
            return;
        }

        Image fondo = boton.GetComponent<Image>();
        TMP_Text texto = boton.GetComponentInChildren<TMP_Text>();

        if (indice == correcta)
        {
            if (fondo != null) fondo.color = new Color(0.86f, 0.96f, 0.90f);
            if (texto != null) texto.color = QuizGreen;
        }
        else if (indice == seleccionada)
        {
            if (fondo != null) fondo.color = new Color(1f, 0.90f, 0.90f);
            if (texto != null) texto.color = QuizRed;
        }
    }

    void RestaurarEstiloBotonesOpciones()
    {
        RestaurarEstiloBoton(btnOpcionA);
        RestaurarEstiloBoton(btnOpcionB);
        RestaurarEstiloBoton(btnOpcionC);
    }

    void RestaurarEstiloBoton(Button boton)
    {
        if (boton == null)
        {
            return;
        }

        Image fondo = boton.GetComponent<Image>();
        TMP_Text texto = boton.GetComponentInChildren<TMP_Text>();

        if (fondo != null)
        {
            fondo.color = QuizWhite;
        }

        if (texto != null)
        {
            texto.color = QuizBlue;
        }
    }

    void CargarBancoPreguntas()
    {
        bancoPreguntas.Clear();

        bancoPreguntas.Add(new PreguntaQuizGeneral(
            "¿En qué ciudad se ubica el museo virtual desarrollado en este proyecto?",
            "Valparaíso",
            "Santiago",
            "La Serena",
            0,
            "El museo virtual está centrado en lugares patrimoniales y culturales de Valparaíso."
        ));

        bancoPreguntas.Add(new PreguntaQuizGeneral(
            "¿Qué lugar del museo está asociado directamente con Pablo Neruda?",
            "Plaza Sotomayor",
            "La Sebastiana",
            "Muelle Prat",
            1,
            "La Sebastiana fue una casa de Pablo Neruda en Valparaíso y actualmente funciona como casa-museo."
        ));

        bancoPreguntas.Add(new PreguntaQuizGeneral(
            "¿En qué cerro se ubica La Sebastiana?",
            "Cerro Florida",
            "Cerro Barón",
            "Cerro Cordillera",
            0,
            "La Sebastiana se ubica en el Cerro Florida de Valparaíso."
        ));

        bancoPreguntas.Add(new PreguntaQuizGeneral(
            "¿Quién construyó originalmente la casa que luego sería conocida como La Sebastiana?",
            "Sebastián Collado",
            "Arturo Prat",
            "Rafael Sotomayor",
            0,
            "La construcción original pertenecía al español Sebastián Collado, por quien Neruda bautizó la casa como La Sebastiana."
        ));

        bancoPreguntas.Add(new PreguntaQuizGeneral(
            "¿Qué representa principalmente el Street Art de Valparaíso?",
            "Una expresión cultural, urbana y social",
            "Un sistema de transporte patrimonial",
            "Una institución militar",
            0,
            "El street art porteño mezcla identidad barrial, memoria social, turismo, color y libertad de expresión."
        ));

        bancoPreguntas.Add(new PreguntaQuizGeneral(
            "¿En qué cerros es especialmente visible el arte urbano de Valparaíso?",
            "Cerro Alegre, Cerro Concepción y Cerro Bellavista",
            "Cerro Manquehue y Cerro San Cristóbal",
            "Cerro Castillo y Cerro Mauco",
            0,
            "El street art es especialmente visible en sectores patrimoniales como Cerro Alegre, Cerro Concepción y Cerro Bellavista."
        ));

        bancoPreguntas.Add(new PreguntaQuizGeneral(
            "¿Qué influencia histórica destaca en la arquitectura del Cerro Alegre?",
            "Influencia inglesa y europea",
            "Influencia japonesa moderna",
            "Influencia minera del norte",
            0,
            "Cerro Alegre se asocia a la presencia de inmigrantes ingleses y europeos durante el desarrollo urbano de Valparaíso."
        ));

        bancoPreguntas.Add(new PreguntaQuizGeneral(
            "¿Qué caracteriza turísticamente al Cerro Alegre?",
            "Casonas coloridas, miradores, restaurantes y vida cultural",
            "Grandes centros comerciales subterráneos",
            "Campos agrícolas y viñedos",
            0,
            "Cerro Alegre destaca por su arquitectura colorida, miradores, gastronomía, galerías y vida cultural."
        ));

        bancoPreguntas.Add(new PreguntaQuizGeneral(
            "¿Dónde se ubica el Ascensor Artillería?",
            "Cerro Artillería",
            "Cerro Florida",
            "Cerro Alegre",
            0,
            "El Ascensor Artillería se ubica en el Cerro Artillería de Valparaíso."
        ));

        bancoPreguntas.Add(new PreguntaQuizGeneral(
            "¿Cuál es el estado operativo actual del Ascensor Artillería indicado en el museo?",
            "Funcionando normalmente",
            "Detenido sin reparación",
            "Convertido en estación de metro",
            1,
            "El contexto actualizado del museo indica que en 2026 el Ascensor Artillería se encuentra detenido sin reparación."
        ));

        bancoPreguntas.Add(new PreguntaQuizGeneral(
            "¿Qué función histórica cumplen los ascensores de Valparaíso?",
            "Conectar los cerros con el plan de la ciudad",
            "Transportar barcos por el mar",
            "Servir como monumentos sin uso urbano",
            0,
            "Los ascensores surgieron como una solución de transporte vertical para conectar los cerros con el plan."
        ));

        bancoPreguntas.Add(new PreguntaQuizGeneral(
            "¿Qué monumento destacado se encuentra en la Plaza Sotomayor?",
            "Monumento a los Héroes de Iquique",
            "Monumento a Gabriela Mistral",
            "Monumento al Cristo Redentor",
            0,
            "En la Plaza Sotomayor se encuentra el Monumento a los Héroes de Iquique, vinculado a la memoria naval chilena."
        ));

        bancoPreguntas.Add(new PreguntaQuizGeneral(
            "¿Qué personaje es recordado en la Plaza Sotomayor a través de su nombre?",
            "Rafael Sotomayor",
            "Pablo Neruda",
            "Sebastián Collado",
            0,
            "La plaza lleva el nombre de Rafael Sotomayor, ministro de Estado del siglo XIX y figura civil de la Guerra del Pacífico."
        ));

        bancoPreguntas.Add(new PreguntaQuizGeneral(
            "¿Qué institución ocupa actualmente el edificio de la antigua Intendencia en Plaza Sotomayor?",
            "Armada de Chile",
            "Universidad de Chile",
            "Biblioteca Nacional",
            0,
            "El Edificio Armada de Chile corresponde a la antigua Intendencia ubicada en el entorno de Plaza Sotomayor."
        ));

        bancoPreguntas.Add(new PreguntaQuizGeneral(
            "¿Qué importancia tiene el Puerto de Valparaíso para la ciudad?",
            "Es clave para la historia marítima, comercial y cultural de Valparaíso",
            "Es únicamente una zona deportiva",
            "Fue construido solo como parque urbano",
            0,
            "El puerto ha sido fundamental para el comercio, la llegada de pasajeros, la actividad marítima y la identidad porteña."
        ));

        bancoPreguntas.Add(new PreguntaQuizGeneral(
            "¿Cómo llamaban los changos a la bahía de Valparaíso?",
            "Quintil",
            "Aconcagua",
            "Mapocho",
            0,
            "Los changos, antiguos habitantes pescadores del sector, llamaban Quintil a esta bahía."
        ));

        bancoPreguntas.Add(new PreguntaQuizGeneral(
            "¿Qué embarcación llegó a la bahía de Valparaíso en 1536?",
            "Santiaguillo",
            "Esmeralda",
            "Huáscar",
            0,
            "La primera embarcación registrada en la bahía fue el Santiaguillo, vinculada a la expedición de Diego de Almagro."
        ));

        bancoPreguntas.Add(new PreguntaQuizGeneral(
            "¿Qué obra portuaria fue terminada en 1884 y también funcionó como paseo urbano?",
            "Muelle Prat",
            "Ascensor Polanco",
            "La Sebastiana",
            0,
            "El Muelle Prat fue terminado en 1884 y también fue utilizado como paseo por los habitantes de la época."
        ));

        bancoPreguntas.Add(new PreguntaQuizGeneral(
            "¿Qué cambio internacional afectó el protagonismo portuario de Valparaíso en 1914?",
            "La apertura del Canal de Panamá",
            "La llegada del tren eléctrico",
            "La creación del Metro de Santiago",
            0,
            "La apertura del Canal de Panamá cambió las rutas marítimas y redujo parte del protagonismo comercial de Valparaíso."
        ));

        bancoPreguntas.Add(new PreguntaQuizGeneral(
            "¿Qué tipo de experiencia busca entregar el Museo Virtual de Valparaíso?",
            "Una experiencia cultural interactiva con recorrido 3D y guía inteligente",
            "Un editor de fotografías patrimoniales",
            "Una aplicación de compras en línea",
            0,
            "El museo busca combinar recorrido 3D, información patrimonial e interacción con un guía inteligente local."
        ));
    }
}
