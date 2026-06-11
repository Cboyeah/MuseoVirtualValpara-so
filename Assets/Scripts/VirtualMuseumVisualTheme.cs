using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class VirtualMuseumVisualTheme : MonoBehaviour
{
    private static VirtualMuseumVisualTheme instance;

    private static readonly Color PucvBlue = Hex("003B7A");
    private static readonly Color PucvBlueSoft = Hex("1E5AA8");
    private static readonly Color PucvRed = Hex("C62828");
    private static readonly Color White = Color.white;
    private static readonly Color GrayLight = Hex("F2F4F7");
    private static readonly Color GrayMedium = Hex("D9DEE5");
    private static readonly Color GrayDark = Hex("2F3A45");

    private Sprite roundedPanelSprite;
    private Sprite roundedButtonSprite;
    private Sprite roundedPillSprite;
    private Sprite menuBackgroundSprite;

    private Material floorMaterial;
    private Material wallMaterial;
    private Material ceilingMaterial;
    private Material interactiveMaterial;
    private Material trimMaterial;
    private Material lightStripMaterial;
    private Material plaqueMaterial;
    private Material decorativeCanvasMaterialA;
    private Material decorativeCanvasMaterialB;
    private Material decorativeCanvasMaterialC;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Bootstrap()
    {
        if (instance != null)
        {
            return;
        }

        GameObject themeObject = new GameObject("VirtualMuseumVisualTheme");
        instance = themeObject.AddComponent<VirtualMuseumVisualTheme>();
        DontDestroyOnLoad(themeObject);
    }

    private void Awake()
    {
        BuildSprites();
        BuildMaterials();
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void Start()
    {
        StartCoroutine(ApplyThemeDelayed());
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        StartCoroutine(ApplyThemeDelayed());
    }

    public static GameObject CreateChatMessage(Transform parent, GameObject prefabMensaje, string texto)
    {
        if (parent == null || prefabMensaje == null)
        {
            return null;
        }

        EnsureInstance();

        bool visitante = texto.StartsWith("Visitante:");
        bool guia = texto.StartsWith("Gu") && texto.Contains(":");

        GameObject wrapper = new GameObject(visitante ? "Mensaje_Visitante" : "Mensaje_Guia", typeof(RectTransform), typeof(HorizontalLayoutGroup), typeof(LayoutElement));
        wrapper.transform.SetParent(parent, false);

        RectTransform wrapperRect = wrapper.GetComponent<RectTransform>();
        wrapperRect.anchorMin = new Vector2(0f, 1f);
        wrapperRect.anchorMax = new Vector2(1f, 1f);
        wrapperRect.pivot = new Vector2(0.5f, 1f);

        HorizontalLayoutGroup row = wrapper.GetComponent<HorizontalLayoutGroup>();
        row.padding = new RectOffset(8, 8, 0, 0);
        row.childAlignment = visitante ? TextAnchor.MiddleRight : TextAnchor.MiddleLeft;
        row.childControlWidth = true;
        row.childControlHeight = true;
        row.childForceExpandWidth = false;
        row.childForceExpandHeight = false;

        GameObject bubble = new GameObject("Burbuja", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(LayoutElement));
        bubble.transform.SetParent(wrapper.transform, false);

        Image bubbleImage = bubble.GetComponent<Image>();
        bubbleImage.sprite = instance.roundedPanelSprite;
        bubbleImage.type = Image.Type.Sliced;
        bubbleImage.color = visitante ? new Color(0.88f, 0.93f, 1f, 0.98f) : new Color(1f, 1f, 1f, 0.98f);

        Outline outline = bubble.AddComponent<Outline>();
        outline.effectColor = visitante ? new Color(0.12f, 0.35f, 0.66f, 0.25f) : new Color(0.85f, 0.88f, 0.93f, 0.95f);
        outline.effectDistance = new Vector2(1f, -1f);

        GameObject textObject = Instantiate(prefabMensaje, bubble.transform);
        textObject.name = "TextoMensaje";

        TMP_Text text = textObject.GetComponent<TMP_Text>() ?? textObject.GetComponentInChildren<TMP_Text>();
        if (text == null)
        {
            Destroy(wrapper);
            return null;
        }

        string cleanText = StripSpeaker(texto);
        text.text = FormatChatText(texto, cleanText, visitante, guia);
        text.color = GrayDark;
        text.fontSize = 17f;
        text.fontStyle = FontStyles.Normal;
        text.alignment = TextAlignmentOptions.TopLeft;
        text.textWrappingMode = TextWrappingModes.Normal;
        text.richText = true;
        text.raycastTarget = false;
        text.margin = Vector4.zero;

        const float textWidth = 390f;
        float preferredHeight = Mathf.Clamp(text.GetPreferredValues(cleanText, textWidth, 0f).y + 28f, 58f, 180f);
        float bubbleWidth = 430f;

        RectTransform textRect = textObject.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = new Vector2(16f, 10f);
        textRect.offsetMax = new Vector2(-16f, -10f);

        RectTransform bubbleRect = bubble.GetComponent<RectTransform>();
        bubbleRect.sizeDelta = new Vector2(bubbleWidth, preferredHeight);

        LayoutElement bubbleLayout = bubble.GetComponent<LayoutElement>();
        bubbleLayout.preferredWidth = bubbleWidth;
        bubbleLayout.preferredHeight = preferredHeight;
        bubbleLayout.flexibleWidth = 0f;

        LayoutElement wrapperLayout = wrapper.GetComponent<LayoutElement>();
        wrapperLayout.preferredHeight = preferredHeight + 2f;
        wrapperLayout.flexibleWidth = 1f;

        return wrapper;
    }

    private static void EnsureInstance()
    {
        if (instance == null)
        {
            Bootstrap();
        }
    }

    private IEnumerator ApplyThemeDelayed()
    {
        yield return null;
        ApplyTheme();
    }

    private void ApplyTheme()
    {
        ApplySceneLighting();
        ApplyMuseumMaterials();
        ApplyMuseumDetails();
        ApplyExhibitPlaques();
        ApplyDecorativeFrames();
        ApplyUiTheme();
        ApplyMenuTheme();
    }

    private void BuildSprites()
    {
        roundedPanelSprite = CreateRoundedSprite(40, 10);
        roundedButtonSprite = CreateRoundedSprite(32, 8);
        roundedPillSprite = CreateRoundedSprite(28, 14);
        menuBackgroundSprite = CreateVerticalGradientSprite(Hex("001F41"), PucvBlue, Hex("F7F9FC"));
    }

    private void BuildMaterials()
    {
        floorMaterial = CreateStandardMaterial("MAT_Runtime_Piso_MaderaSobria", new Color(0.54f, 0.455f, 0.34f, 1f), 0.42f, 0f);
        wallMaterial = CreateStandardMaterial("MAT_Runtime_Pared_Academica", new Color(0.899f, 0.925f, 0.955f, 1f), 0.32f, 0f);
        ceilingMaterial = CreateStandardMaterial("MAT_Runtime_Techo_Claro", new Color(0.84f, 0.88f, 0.92f, 1f), 0.28f, 0f);
        interactiveMaterial = CreateStandardMaterial("MAT_Runtime_PuntoInteractivo_Azul", new Color(0.055f, 0.22f, 0.44f, 1f), 0.5f, 0f, new Color(0.01f, 0.045f, 0.075f));
        trimMaterial = CreateStandardMaterial("MAT_Runtime_Moldura_GrisAzulado", new Color(0.16f, 0.22f, 0.28f, 1f), 0.4f, 0f);
        lightStripMaterial = CreateStandardMaterial("MAT_Runtime_Linea_Luminosa", new Color(1f, 0.96f, 0.84f, 1f), 0.1f, 0f, new Color(0.25f, 0.21f, 0.12f));
        plaqueMaterial = CreateStandardMaterial("MAT_Runtime_Placa_Dorada", new Color(0.93f, 0.72f, 0.28f, 1f), 0.36f, 0f, new Color(0.12f, 0.07f, 0.015f));
        decorativeCanvasMaterialA = CreateStandardMaterial("MAT_Runtime_Cuadro_Decorativo_A", new Color(0.78f, 0.84f, 0.88f, 1f), 0.28f, 0f);
        decorativeCanvasMaterialB = CreateStandardMaterial("MAT_Runtime_Cuadro_Decorativo_B", new Color(0.62f, 0.70f, 0.58f, 1f), 0.3f, 0f);
        decorativeCanvasMaterialC = CreateStandardMaterial("MAT_Runtime_Cuadro_Decorativo_C", new Color(0.82f, 0.72f, 0.58f, 1f), 0.32f, 0f);
    }

    private void ApplySceneLighting()
    {
        Camera mainCamera = Camera.main;
        if (mainCamera != null)
        {
            mainCamera.backgroundColor = Hex("DCE6F2");
        }

        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.48f, 0.54f, 0.62f);
        RenderSettings.ambientEquatorColor = new Color(0.36f, 0.39f, 0.43f);
        RenderSettings.ambientGroundColor = new Color(0.23f, 0.22f, 0.2f);
        RenderSettings.reflectionIntensity = 0.22f;

        Light directional = FindObject("Luz_Direccional")?.GetComponent<Light>() ?? FindObject("Directional Light")?.GetComponent<Light>();
        if (directional != null)
        {
            directional.color = new Color(1f, 0.96f, 0.86f);
            directional.intensity = 0.38f;
            directional.shadows = LightShadows.Soft;
        }

        ApplyLampLighting();
    }

    private void ApplyLampLighting()
    {
        foreach (GameObject lampLightObject in FindObjectsStartingWith("Luz_Lampara_"))
        {
            Light lampLight = lampLightObject.GetComponent<Light>();
            if (lampLight == null)
            {
                continue;
            }

            lampLight.type = LightType.Point;
            lampLight.color = new Color(1f, 0.86f, 0.58f);
            lampLight.intensity = 1.15f;
            lampLight.range = 8.5f;
            lampLight.shadows = LightShadows.None;
        }
    }

    private void ApplyMuseumMaterials()
    {
        AssignMaterial("Piso", floorMaterial);
        AssignMaterial("Techo", ceilingMaterial);

        AssignMaterial("Pared1", wallMaterial);
        AssignMaterial("Pared2", wallMaterial);
        AssignMaterial("Pared3", wallMaterial);
        AssignMaterial("Pared4", wallMaterial);

        foreach (GameObject pedestal in FindObjectsStartingWith("Pedestal_"))
        {
            Renderer renderer = pedestal.GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.enabled = false;
            }

            Collider collider = pedestal.GetComponent<Collider>();
            if (collider != null)
            {
                collider.enabled = false;
            }
        }

        foreach (GameObject punto in FindObjectsStartingWith("Obj_"))
        {
            AssignMaterial(punto, interactiveMaterial);

            Renderer renderer = punto.GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.enabled = false;
            }
        }

        foreach (GameObject label in FindObjectsStartingWith("Txt_"))
        {
            TMP_Text text = label.GetComponent<TMP_Text>();
            if (text == null)
            {
                continue;
            }

            text.color = PucvBlue;
            text.fontSize = Mathf.Max(text.fontSize, 2.8f);
            text.fontStyle = FontStyles.Bold;
            text.alignment = TextAlignmentOptions.Center;
            text.gameObject.SetActive(false);
        }
    }

    private void ApplyMuseumDetails()
    {
        if (FindObject("Sala3D") == null || FindObject("Moldura_Museo_Norte") != null)
        {
            return;
        }

        Transform parent = FindObject("Sala3D").transform;

        CreateTrim("Moldura_Museo_Norte", parent, new Vector3(0f, 1.2f, 9.88f), new Vector3(19.2f, 0.08f, 0.08f), trimMaterial);
        CreateTrim("Moldura_Museo_Sur", parent, new Vector3(0f, 1.2f, -9.88f), new Vector3(19.2f, 0.08f, 0.08f), trimMaterial);
        CreateTrim("Moldura_Museo_Oeste", parent, new Vector3(-9.88f, 1.2f, 0f), new Vector3(0.08f, 0.08f, 19.2f), trimMaterial);
        CreateTrim("Moldura_Museo_Este", parent, new Vector3(9.88f, 1.2f, 0f), new Vector3(0.08f, 0.08f, 19.2f), trimMaterial);

        CreateTrim("Linea_Techo_Norte", parent, new Vector3(0f, 3.82f, 7.2f), new Vector3(12f, 0.035f, 0.035f), lightStripMaterial);
        CreateTrim("Linea_Techo_Sur", parent, new Vector3(0f, 3.82f, -7.2f), new Vector3(12f, 0.035f, 0.035f), lightStripMaterial);
    }

    private void ApplyExhibitPlaques()
    {
        foreach (GameObject labelObject in FindObjectsStartingWith("Rotulo_"))
        {
            TMP_Text label = labelObject.GetComponent<TMP_Text>();
            Transform frame = labelObject.transform.parent;
            if (label == null || frame == null)
            {
                continue;
            }

            string plaqueId = labelObject.name.Substring("Rotulo_".Length);
            if (frame.Find("Placa_" + plaqueId) == null)
            {
                CreateExhibitPlaque(frame, plaqueId);
            }

            label.transform.localPosition = new Vector3(0f, 1.16f, -0.22f);
            label.transform.localRotation = Quaternion.identity;
            label.transform.localScale = Vector3.one * 0.075f;
            label.color = GrayDark;
            label.fontStyle = FontStyles.Bold;
            label.alignment = TextAlignmentOptions.Center;
            label.textWrappingMode = TextWrappingModes.Normal;
            label.overflowMode = TextOverflowModes.Ellipsis;
            label.enableAutoSizing = true;
            label.fontSizeMin = 2.1f;
            label.fontSizeMax = 3.4f;
            label.margin = new Vector4(0.55f, 0.1f, 0.55f, 0.1f);
            label.rectTransform.sizeDelta = new Vector2(18.5f, 2.2f);
        }
    }

    private void CreateExhibitPlaque(Transform frame, string plaqueId)
    {
        CreatePlaquePart("Placa_" + plaqueId, frame, new Vector3(0f, 1.16f, -0.15f), new Vector3(1.58f, 0.34f, 0.035f), plaqueMaterial);
        CreatePlaquePart("BordePlacaSuperior_" + plaqueId, frame, new Vector3(0f, 1.35f, -0.19f), new Vector3(1.68f, 0.035f, 0.045f), trimMaterial);
        CreatePlaquePart("BordePlacaInferior_" + plaqueId, frame, new Vector3(0f, 0.97f, -0.19f), new Vector3(1.68f, 0.035f, 0.045f), trimMaterial);
        CreatePlaquePart("BordePlacaIzquierdo_" + plaqueId, frame, new Vector3(-0.84f, 1.16f, -0.19f), new Vector3(0.035f, 0.38f, 0.045f), trimMaterial);
        CreatePlaquePart("BordePlacaDerecho_" + plaqueId, frame, new Vector3(0.84f, 1.16f, -0.19f), new Vector3(0.035f, 0.38f, 0.045f), trimMaterial);
    }

    private void CreatePlaquePart(string name, Transform parent, Vector3 localPosition, Vector3 localScale, Material material)
    {
        GameObject part = GameObject.CreatePrimitive(PrimitiveType.Cube);
        part.name = name;
        part.transform.SetParent(parent, false);
        part.transform.localPosition = localPosition;
        part.transform.localRotation = Quaternion.identity;
        part.transform.localScale = localScale;
        part.GetComponent<Renderer>().sharedMaterial = material;

        Collider collider = part.GetComponent<Collider>();
        if (collider != null)
        {
            Destroy(collider);
        }
    }

    private void ApplyDecorativeFrames()
    {
        if (FindObject("Cuadros_Decorativos_Museo") != null || FindObject("Sala3D") == null)
        {
            return;
        }

        Transform parent = FindObject("Sala3D").transform;
        GameObject root = new GameObject("Cuadros_Decorativos_Museo");
        root.transform.SetParent(parent, false);

        CreateDecorativeFrame(root.transform, "Oeste_01", new Vector3(-9.34f, 2.12f, -5.4f), Quaternion.Euler(0f, 90f, 0f), decorativeCanvasMaterialA);
        CreateDecorativeFrame(root.transform, "Oeste_02", new Vector3(-9.34f, 2.18f, -1.7f), Quaternion.Euler(0f, 90f, 0f), decorativeCanvasMaterialB);
        CreateDecorativeFrame(root.transform, "Oeste_03", new Vector3(-9.34f, 2.12f, 2.1f), Quaternion.Euler(0f, 90f, 0f), decorativeCanvasMaterialC);

        CreateDecorativeFrame(root.transform, "Este_01", new Vector3(9.34f, 2.12f, -5.4f), Quaternion.Euler(0f, -90f, 0f), decorativeCanvasMaterialC);
        CreateDecorativeFrame(root.transform, "Este_02", new Vector3(9.34f, 2.18f, -1.7f), Quaternion.Euler(0f, -90f, 0f), decorativeCanvasMaterialA);
        CreateDecorativeFrame(root.transform, "Este_03", new Vector3(9.34f, 2.12f, 2.1f), Quaternion.Euler(0f, -90f, 0f), decorativeCanvasMaterialB);

        CreateDecorativeFrame(root.transform, "Sur_01", new Vector3(-4.8f, 2.15f, -9.34f), Quaternion.Euler(0f, 180f, 0f), decorativeCanvasMaterialB);
        CreateDecorativeFrame(root.transform, "Sur_02", new Vector3(0f, 2.2f, -9.34f), Quaternion.Euler(0f, 180f, 0f), decorativeCanvasMaterialA);
        CreateDecorativeFrame(root.transform, "Sur_03", new Vector3(4.8f, 2.15f, -9.34f), Quaternion.Euler(0f, 180f, 0f), decorativeCanvasMaterialC);
    }

    private void CreateDecorativeFrame(Transform parent, string frameId, Vector3 position, Quaternion rotation, Material canvasMaterial)
    {
        GameObject frame = new GameObject("CuadroDecorativo_" + frameId);
        frame.transform.SetParent(parent, false);
        frame.transform.localPosition = position;
        frame.transform.localRotation = rotation;

        CreateDecorativeFramePart("Fondo", frame.transform, Vector3.zero, new Vector3(1.25f, 0.82f, 0.04f), wallMaterial);
        CreateDecorativeFramePart("Lienzo", frame.transform, new Vector3(0f, 0f, -0.045f), new Vector3(1.08f, 0.66f, 0.03f), canvasMaterial);
        CreateDecorativeFramePart("BordeSuperior", frame.transform, new Vector3(0f, 0.47f, -0.03f), new Vector3(1.38f, 0.08f, 0.08f), trimMaterial);
        CreateDecorativeFramePart("BordeInferior", frame.transform, new Vector3(0f, -0.47f, -0.03f), new Vector3(1.38f, 0.08f, 0.08f), trimMaterial);
        CreateDecorativeFramePart("BordeIzquierdo", frame.transform, new Vector3(-0.69f, 0f, -0.03f), new Vector3(0.08f, 0.9f, 0.08f), trimMaterial);
        CreateDecorativeFramePart("BordeDerecho", frame.transform, new Vector3(0.69f, 0f, -0.03f), new Vector3(0.08f, 0.9f, 0.08f), trimMaterial);
    }

    private void CreateDecorativeFramePart(string name, Transform parent, Vector3 localPosition, Vector3 localScale, Material material)
    {
        GameObject part = GameObject.CreatePrimitive(PrimitiveType.Cube);
        part.name = name;
        part.transform.SetParent(parent, false);
        part.transform.localPosition = localPosition;
        part.transform.localScale = localScale;
        part.GetComponent<Renderer>().sharedMaterial = material;

        Collider collider = part.GetComponent<Collider>();
        if (collider != null)
        {
            Destroy(collider);
        }
    }

    private void ApplyUiTheme()
    {
        StylePanel("PanelUI", new Color(0.96f, 0.975f, 1f, 0.96f), true);
        StylePanel("PanelInfo", new Color(1f, 1f, 1f, 0.97f), true);
        StylePanel("PanelChat", new Color(0.95f, 0.965f, 0.985f, 0.98f), true);
        StylePanel("PanelQuiz", new Color(1f, 1f, 1f, 0.98f), true);
        StylePanel("ScrollChat", new Color(1f, 1f, 1f, 0.68f), true);
        StylePanel("InputPregunta", White, true);

        StyleTitle("TxtNombre", 31f);
        StyleBody("TxtDescripcion", 19f, new Color(0.14f, 0.18f, 0.22f));
        StyleBody("txtDatos", 17f, new Color(0.22f, 0.27f, 0.32f));
        StyleTitle("TxtTituloChat", 24f);
        StyleTitle("TxtTituloQuiz", 25f);
        StyleBody("TxtPreguntaQuiz", 22f, GrayDark);
        StyleBody("TxtProgresoQuiz", 16f, PucvBlueSoft);
        StyleBody("txtFeedback", 17f, GrayDark);
        StyleBody("TxtEscribiendo", 15f, PucvBlueSoft);

        StyleButton("BtnCerrar", PucvRed, White);
        StyleButton("BtnCerrarQuiz", PucvRed, White);
        StyleButton("BtnEnviar", PucvBlue, White);
        StyleButton("BtnQuiz", PucvRed, White);
        StyleButton("BtnSiguienteQuiz", PucvBlue, White);
        StyleButton("BtnOpcionA", White, PucvBlue, true);
        StyleButton("BtnOpcionB", White, PucvBlue, true);
        StyleButton("BtnOpcionC", White, PucvBlue, true);
        StyleQuizLayout();

        StyleInputField();
        StyleScrollContent();
    }

    private void ApplyMenuTheme()
    {
        GameObject canvas = FindObject("Canvas_Menu");
        if (canvas == null)
        {
            return;
        }

        EnsureMenuBackground(canvas.transform);
        StyleTitle("TxtTitulo", 46f);
        StyleMenuTitle();
        StylePanel("PanelInstrucciones", new Color(1f, 1f, 1f, 0.96f), true);
        StyleBody("txtInstrucciones", 19f, GrayDark);
        StyleButton("BtnIniciar", PucvBlue, White);
        StyleButton("BtnInstrucciones", White, PucvBlue, true);
        StyleButton("BtnCerrarInstrucciones", PucvRed, White);
        StyleButton("BtnSalir", PucvRed, White);

        Camera mainCamera = Camera.main;
        if (mainCamera != null)
        {
            mainCamera.backgroundColor = PucvBlue;
        }
    }

    private void EnsureMenuBackground(Transform canvas)
    {
        if (canvas.Find("Fondo_Institucional_PUCV") != null)
        {
            return;
        }

        GameObject background = new GameObject("Fondo_Institucional_PUCV", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        background.transform.SetParent(canvas, false);
        background.transform.SetAsFirstSibling();

        RectTransform rect = background.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        Image image = background.GetComponent<Image>();
        image.sprite = menuBackgroundSprite;
        image.type = Image.Type.Simple;
        image.color = White;

        GameObject redLine = new GameObject("Linea_Acento_Roja", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        redLine.transform.SetParent(background.transform, false);
        RectTransform redRect = redLine.GetComponent<RectTransform>();
        redRect.anchorMin = new Vector2(0f, 0f);
        redRect.anchorMax = new Vector2(1f, 0f);
        redRect.pivot = new Vector2(0.5f, 0f);
        redRect.sizeDelta = new Vector2(0f, 8f);
        redLine.GetComponent<Image>().color = PucvRed;
    }

    private void StyleMenuTitle()
    {
        TMP_Text title = FindObject("TxtTitulo")?.GetComponent<TMP_Text>();
        if (title == null)
        {
            return;
        }

        title.color = White;
        title.fontStyle = FontStyles.Bold;
        title.alignment = TextAlignmentOptions.Center;

        Shadow shadow = title.GetComponent<Shadow>();
        if (shadow == null)
        {
            shadow = title.gameObject.AddComponent<Shadow>();
        }

        shadow.effectColor = new Color(0f, 0.05f, 0.12f, 0.45f);
        shadow.effectDistance = new Vector2(0f, -3f);
    }

    private void StylePanel(string objectName, Color color, bool withShadow)
    {
        GameObject target = FindObject(objectName);
        if (target == null)
        {
            return;
        }

        Image image = target.GetComponent<Image>();
        if (image == null)
        {
            image = target.AddComponent<Image>();
        }

        image.sprite = roundedPanelSprite;
        image.type = Image.Type.Sliced;
        image.color = color;

        Outline outline = target.GetComponent<Outline>();
        if (outline == null)
        {
            outline = target.AddComponent<Outline>();
        }
        outline.effectColor = new Color(0.09f, 0.16f, 0.25f, 0.18f);
        outline.effectDistance = new Vector2(1f, -1f);

        if (withShadow && target.GetComponent<Shadow>() == null)
        {
            Shadow shadow = target.AddComponent<Shadow>();
            shadow.effectColor = new Color(0f, 0.08f, 0.18f, 0.2f);
            shadow.effectDistance = new Vector2(0f, -3f);
        }
    }

    private void StyleButton(string objectName, Color background, Color textColor, bool outlined = false)
    {
        GameObject target = FindObject(objectName);
        if (target == null)
        {
            return;
        }

        Image image = target.GetComponent<Image>();
        if (image != null)
        {
            image.sprite = roundedButtonSprite;
            image.type = Image.Type.Sliced;
            image.color = background;
        }

        Button button = target.GetComponent<Button>();
        if (button != null)
        {
            ColorBlock colors = button.colors;
            colors.normalColor = background;
            colors.highlightedColor = Color.Lerp(background, White, 0.12f);
            colors.pressedColor = Color.Lerp(background, Color.black, 0.12f);
            colors.selectedColor = colors.highlightedColor;
            colors.disabledColor = new Color(0.74f, 0.78f, 0.84f, 0.7f);
            colors.colorMultiplier = 1f;
            colors.fadeDuration = 0.12f;
            button.colors = colors;
        }

        Outline outline = target.GetComponent<Outline>();
        if (outlined)
        {
            if (outline == null)
            {
                outline = target.AddComponent<Outline>();
            }
            outline.effectColor = new Color(PucvBlue.r, PucvBlue.g, PucvBlue.b, 0.45f);
            outline.effectDistance = new Vector2(1f, -1f);
        }
        else if (outline != null)
        {
            outline.effectColor = new Color(0f, 0f, 0f, 0.1f);
        }

        foreach (TMP_Text text in target.GetComponentsInChildren<TMP_Text>(true))
        {
            text.color = textColor;
            text.fontSize = Mathf.Max(text.fontSize, 17f);
            text.fontStyle = FontStyles.Bold;
            text.alignment = TextAlignmentOptions.Center;
            text.characterSpacing = 0f;
        }
    }

    private void StyleInputField()
    {
        TMP_InputField input = FindObject("InputPregunta")?.GetComponent<TMP_InputField>();
        if (input == null)
        {
            return;
        }

        input.selectionColor = new Color(PucvBlueSoft.r, PucvBlueSoft.g, PucvBlueSoft.b, 0.35f);
        input.caretColor = PucvBlue;

        if (input.textComponent != null)
        {
            input.textComponent.color = GrayDark;
            input.textComponent.fontSize = 17f;
        }

        if (input.placeholder is TMP_Text placeholder)
        {
            placeholder.color = new Color(0.4f, 0.46f, 0.54f, 0.85f);
            placeholder.fontSize = 16f;
        }
    }

    private void StyleQuizLayout()
    {
        RectTransform panel = FindObject("PanelQuiz")?.GetComponent<RectTransform>();
        if (panel == null)
        {
            return;
        }

        SetAnchoredRect("TxtTituloQuiz", new Vector2(0f, 262f), new Vector2(610f, 44f));
        SetAnchoredRect("TxtProgresoQuiz", new Vector2(0f, 226f), new Vector2(610f, 28f));
        SetAnchoredRect("TxtPreguntaQuiz", new Vector2(0f, 158f), new Vector2(620f, 96f));
        SetAnchoredRect("BtnOpcionA", new Vector2(0f, 54f), new Vector2(600f, 72f));
        SetAnchoredRect("BtnOpcionB", new Vector2(0f, -34f), new Vector2(600f, 72f));
        SetAnchoredRect("BtnOpcionC", new Vector2(0f, -122f), new Vector2(600f, 72f));
        SetAnchoredRect("txtFeedback", new Vector2(0f, -210f), new Vector2(620f, 64f));
        SetAnchoredRect("BtnSiguienteQuiz", new Vector2(0f, -282f), new Vector2(210f, 46f));

        StyleQuizText("TxtPreguntaQuiz", 18f, 24f, TextAlignmentOptions.Center);
        StyleQuizText("txtFeedback", 14f, 18f, TextAlignmentOptions.Center);

        StyleQuizOptionButton("BtnOpcionA");
        StyleQuizOptionButton("BtnOpcionB");
        StyleQuizOptionButton("BtnOpcionC");
    }

    private void StyleQuizOptionButton(string objectName)
    {
        GameObject buttonObject = FindObject(objectName);
        if (buttonObject == null)
        {
            return;
        }

        TMP_Text text = buttonObject.GetComponentInChildren<TMP_Text>(true);
        if (text != null)
        {
            text.enableAutoSizing = true;
            text.fontSizeMin = 13f;
            text.fontSizeMax = 17f;
            text.fontStyle = FontStyles.Bold;
            text.alignment = TextAlignmentOptions.Center;
            text.textWrappingMode = TextWrappingModes.Normal;
            text.overflowMode = TextOverflowModes.Ellipsis;
            text.margin = new Vector4(18f, 8f, 18f, 8f);
            text.characterSpacing = 0f;
            text.lineSpacing = -4f;

            RectTransform textRect = text.GetComponent<RectTransform>();
            if (textRect != null)
            {
                textRect.anchorMin = Vector2.zero;
                textRect.anchorMax = Vector2.one;
                textRect.offsetMin = Vector2.zero;
                textRect.offsetMax = Vector2.zero;
            }
        }
    }

    private void StyleQuizText(string objectName, float minSize, float maxSize, TextAlignmentOptions alignment)
    {
        TMP_Text text = FindObject(objectName)?.GetComponent<TMP_Text>();
        if (text == null)
        {
            return;
        }

        text.enableAutoSizing = true;
        text.fontSizeMin = minSize;
        text.fontSizeMax = maxSize;
        text.alignment = alignment;
        text.textWrappingMode = TextWrappingModes.Normal;
        text.overflowMode = TextOverflowModes.Ellipsis;
        text.margin = new Vector4(16f, 4f, 16f, 4f);
        text.characterSpacing = 0f;
    }

    private void SetAnchoredRect(string objectName, Vector2 position, Vector2 size)
    {
        RectTransform rect = FindObject(objectName)?.GetComponent<RectTransform>();
        if (rect == null)
        {
            return;
        }

        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
    }

    private void StyleScrollContent()
    {
        GameObject content = FindObject("Content");
        if (content == null)
        {
            return;
        }

        VerticalLayoutGroup layout = content.GetComponent<VerticalLayoutGroup>();
        if (layout != null)
        {
            layout.padding = new RectOffset(12, 12, 12, 12);
            layout.spacing = 10f;
            layout.childAlignment = TextAnchor.UpperLeft;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = true;
            layout.childForceExpandHeight = false;
        }
    }

    private void StyleTitle(string objectName, float size)
    {
        TMP_Text text = FindObject(objectName)?.GetComponent<TMP_Text>();
        if (text == null)
        {
            return;
        }

        text.color = PucvBlue;
        text.fontSize = size;
        text.fontStyle = FontStyles.Bold;
        text.characterSpacing = 0f;
        text.lineSpacing = 0f;
    }

    private void StyleBody(string objectName, float size, Color color)
    {
        TMP_Text text = FindObject(objectName)?.GetComponent<TMP_Text>();
        if (text == null)
        {
            return;
        }

        text.color = color;
        text.fontSize = size;
        text.fontStyle = FontStyles.Normal;
        text.characterSpacing = 0f;
        text.lineSpacing = 6f;
    }

    private void CreateTrim(string name, Transform parent, Vector3 position, Vector3 scale, Material material)
    {
        GameObject trim = GameObject.CreatePrimitive(PrimitiveType.Cube);
        trim.name = name;
        trim.transform.SetParent(parent, false);
        trim.transform.localPosition = position;
        trim.transform.localScale = scale;
        trim.GetComponent<Renderer>().sharedMaterial = material;

        Collider collider = trim.GetComponent<Collider>();
        if (collider != null)
        {
            Destroy(collider);
        }
    }

    private void AssignMaterial(string objectName, Material material)
    {
        AssignMaterial(FindObject(objectName), material);
    }

    private void AssignMaterial(GameObject target, Material material)
    {
        Renderer renderer = target != null ? target.GetComponent<Renderer>() : null;
        if (renderer != null && material != null)
        {
            renderer.sharedMaterial = material;
        }
    }

    private static string FormatChatText(string original, string cleanText, bool visitante, bool guia)
    {
        if (visitante)
        {
            return "<b><color=#003B7A>Visitante</color></b>\n" + cleanText;
        }

        if (guia)
        {
            return "<b><color=#C62828>Guia Porteno</color></b>\n" + cleanText;
        }

        return cleanText;
    }

    private static string StripSpeaker(string text)
    {
        int separator = text.IndexOf(':');
        if (separator < 0 || separator >= text.Length - 1)
        {
            return text;
        }

        return text.Substring(separator + 1).Trim();
    }

    private static Material CreateStandardMaterial(string name, Color color, float smoothness, float metallic, Color? emission = null)
    {
        Material material = new Material(Shader.Find("Standard"));
        material.name = name;
        material.color = color;
        material.SetFloat("_Glossiness", smoothness);
        material.SetFloat("_Metallic", metallic);

        if (emission.HasValue)
        {
            material.EnableKeyword("_EMISSION");
            material.SetColor("_EmissionColor", emission.Value);
        }

        return material;
    }

    private static Sprite CreateRoundedSprite(int size, int radius)
    {
        Texture2D texture = new Texture2D(size, size, TextureFormat.ARGB32, false);
        texture.name = "SPR_Runtime_Rounded";
        texture.wrapMode = TextureWrapMode.Clamp;
        texture.filterMode = FilterMode.Bilinear;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float alpha = IsInsideRoundedRect(x, y, size, radius) ? 1f : 0f;
                texture.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
            }
        }

        texture.Apply();
        return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, Vector4.one * radius);
    }

    private static bool IsInsideRoundedRect(int x, int y, int size, int radius)
    {
        int min = radius;
        int max = size - radius - 1;

        if (x >= min && x <= max)
        {
            return true;
        }

        if (y >= min && y <= max)
        {
            return true;
        }

        int cx = x < min ? min : max;
        int cy = y < min ? min : max;
        float dx = x - cx;
        float dy = y - cy;
        return dx * dx + dy * dy <= radius * radius;
    }

    private static Sprite CreateVerticalGradientSprite(Color top, Color middle, Color bottom)
    {
        const int width = 8;
        const int height = 128;
        Texture2D texture = new Texture2D(width, height, TextureFormat.ARGB32, false);
        texture.name = "SPR_Runtime_MenuBackground";
        texture.wrapMode = TextureWrapMode.Clamp;
        texture.filterMode = FilterMode.Bilinear;

        for (int y = 0; y < height; y++)
        {
            float t = y / (height - 1f);
            Color color = t < 0.58f
                ? Color.Lerp(bottom, middle, t / 0.58f)
                : Color.Lerp(middle, top, (t - 0.58f) / 0.42f);

            for (int x = 0; x < width; x++)
            {
                texture.SetPixel(x, y, color);
            }
        }

        texture.Apply();
        return Sprite.Create(texture, new Rect(0, 0, width, height), new Vector2(0.5f, 0.5f), 100f);
    }

    private static Color Hex(string hex)
    {
        ColorUtility.TryParseHtmlString("#" + hex, out Color color);
        return color;
    }

    private static GameObject FindObject(string objectName)
    {
        foreach (GameObject obj in SceneObjects())
        {
            if (obj.name == objectName)
            {
                return obj;
            }
        }

        return null;
    }

    private static IEnumerable<GameObject> FindObjectsStartingWith(string prefix)
    {
        foreach (GameObject obj in SceneObjects())
        {
            if (obj.name.StartsWith(prefix))
            {
                yield return obj;
            }
        }
    }

    private static IEnumerable<GameObject> SceneObjects()
    {
        foreach (GameObject obj in Resources.FindObjectsOfTypeAll<GameObject>())
        {
            if (obj.scene.IsValid())
            {
                yield return obj;
            }
        }
    }
}
