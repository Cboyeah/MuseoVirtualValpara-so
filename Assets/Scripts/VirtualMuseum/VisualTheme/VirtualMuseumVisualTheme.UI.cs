using TMPro;
using UnityEngine;
using UnityEngine.UI;

public partial class VirtualMuseumVisualTheme
{
    private void ApplyUiTheme()
    {
        StylePanel("PanelUI", new Color(0.97f, 0.965f, 0.93f, 0.97f), true);
        StylePanel("PanelInfo", new Color(1f, 0.985f, 0.94f, 0.98f), true);
        StylePanel("PanelChat", new Color(0.96f, 0.97f, 0.985f, 0.98f), true);
        StylePanel("PanelQuiz", new Color(1f, 0.985f, 0.95f, 0.98f), true);
        StylePanel("ScrollChat", new Color(1f, 1f, 1f, 0.68f), true);
        StylePanel("InputPregunta", White, true);

        StyleTitle("TxtNombre", 34f);
        StyleBody("TxtDescripcion", 20f, new Color(0.13f, 0.13f, 0.11f));
        StyleBody("txtDatos", 18f, new Color(0.20f, 0.18f, 0.15f));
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
        ApplyMuseumUiComposition();
        HideNormalQuizButton();
    }

    private void HideNormalQuizButton()
    {
        GameObject button = FindObject("BtnQuiz");
        if (button != null)
        {
            button.SetActive(false);
        }
    }

    private void ApplyMuseumUiComposition()
    {
        StyleMuseumSurface("PanelUI", uiWoodPanelSprite, new Color(0.95f, 0.74f, 0.48f, 1f), new Color(0.16f, 0.075f, 0.025f, 0.78f), true);
        StyleMuseumSurface("PanelInfo", uiParchmentSprite, new Color(1f, 0.94f, 0.76f, 0.99f), new Color(0.34f, 0.18f, 0.065f, 0.88f), true);
        StyleMuseumSurface("PanelChat", uiMetalPanelSprite, new Color(0.86f, 0.80f, 0.68f, 0.98f), new Color(0.13f, 0.10f, 0.075f, 0.90f), true);
        StyleMuseumSurface("PanelQuiz", uiMetalPanelSprite, new Color(0.82f, 0.76f, 0.64f, 0.98f), new Color(0.12f, 0.09f, 0.065f, 0.92f), true);
        StyleMuseumSurface("ScrollChat", uiDarkInsetSprite, new Color(0.12f, 0.10f, 0.08f, 0.92f), new Color(0.58f, 0.39f, 0.19f, 0.82f), false);
        StyleMuseumSurface("InputPregunta", uiDarkInsetSprite, new Color(0.15f, 0.10f, 0.065f, 0.94f), new Color(0.74f, 0.50f, 0.24f, 0.92f), false);

        EnsureMuseumPanelLayers("PanelInfo", true);
        EnsureMuseumPanelLayers("PanelChat", false);
        EnsureMuseumPanelLayers("PanelQuiz", true);
        EnsureMuseumBrandStamp("PanelUI");

        StyleMuseumText("TxtNombre", 36f, Hex("14213A"), true, TextAlignmentOptions.Center);
        StyleMuseumText("TxtDescripcion", 21f, Hex("24170D"), false, TextAlignmentOptions.TopLeft);
        StyleMuseumText("txtDatos", 19f, Hex("3A2A1A"), false, TextAlignmentOptions.TopLeft);
        StyleMuseumText("TxtTituloChat", 25f, Hex("3B1D0F"), true, TextAlignmentOptions.Center);
        StyleMuseumText("TxtTituloQuiz", 30f, Hex("1C1830"), true, TextAlignmentOptions.Center);
        StyleMuseumText("TxtPreguntaQuiz", 23f, Hex("1F1A14"), false, TextAlignmentOptions.Center);
        StyleMuseumText("TxtProgresoQuiz", 16f, Hex("4B3523"), false, TextAlignmentOptions.Center);
        StyleMuseumText("txtFeedback", 18f, Hex("3A2313"), false, TextAlignmentOptions.Center);

        StyleMuseumButton("BtnQuiz", new Color(0.34f, 0.13f, 0.075f, 1f), new Color(1f, 0.86f, 0.56f, 1f));
        StyleMuseumButton("BtnCerrar", new Color(0.34f, 0.13f, 0.075f, 1f), new Color(1f, 0.86f, 0.56f, 1f));
        StyleMuseumButton("BtnCerrarQuiz", new Color(0.34f, 0.13f, 0.075f, 1f), new Color(1f, 0.86f, 0.56f, 1f));
        StyleMuseumButton("BtnEnviar", new Color(0.30f, 0.25f, 0.20f, 1f), new Color(1f, 0.88f, 0.62f, 1f));
        StyleMuseumButton("BtnSiguienteQuiz", new Color(0.38f, 0.31f, 0.23f, 1f), new Color(1f, 0.88f, 0.62f, 1f));
        StyleMuseumAnswerButton("BtnOpcionA");
        StyleMuseumAnswerButton("BtnOpcionB");
        StyleMuseumAnswerButton("BtnOpcionC");

        StyleMuseumInput();
    }

    private void StyleMuseumSurface(string objectName, Sprite sprite, Color color, Color outlineColor, bool pronouncedShadow)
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

        image.sprite = sprite;
        image.type = Image.Type.Sliced;
        image.color = color;

        Outline outline = target.GetComponent<Outline>();
        if (outline == null)
        {
            outline = target.AddComponent<Outline>();
        }
        outline.effectColor = outlineColor;
        outline.effectDistance = pronouncedShadow ? new Vector2(2f, -2f) : new Vector2(1f, -1f);

        Shadow shadow = target.GetComponent<Shadow>();
        if (shadow == null)
        {
            shadow = target.AddComponent<Shadow>();
        }
        shadow.effectColor = pronouncedShadow ? new Color(0.04f, 0.025f, 0.01f, 0.42f) : new Color(0f, 0f, 0f, 0.24f);
        shadow.effectDistance = pronouncedShadow ? new Vector2(0f, -6f) : new Vector2(0f, -2f);

        Transform textureLayer = target.transform.Find("Chrome_FondoMuseo");
        if (textureLayer != null)
        {
            Image textureImage = textureLayer.GetComponent<Image>();
            if (textureImage != null)
            {
                textureImage.sprite = sprite;
                textureImage.type = Image.Type.Sliced;
                textureImage.color = new Color(1f, 1f, 1f, objectName == "PanelUI" ? 0.24f : 0.18f);
            }
        }
    }

    private void EnsureMuseumPanelLayers(string objectName, bool parchmentInset)
    {
        GameObject target = FindObject(objectName);
        RectTransform targetRect = target != null ? target.GetComponent<RectTransform>() : null;
        if (targetRect == null)
        {
            return;
        }

        if (parchmentInset)
        {
            EnsureUiLayer(target.transform, "Chrome_PergaminoInterior", uiParchmentSprite, new Color(1f, 0.92f, 0.72f, 0.82f), new Vector2(24f, 24f), new Vector2(-24f, -24f), 0);
        }
        else
        {
            EnsureUiLayer(target.transform, "Chrome_RecuadroOscuro", uiDarkInsetSprite, new Color(0.095f, 0.08f, 0.065f, 0.62f), new Vector2(18f, 46f), new Vector2(-18f, -58f), 0);
        }

        EnsureUiLayer(target.transform, "Chrome_BordeInteriorBronce", uiPanelTextureSprite, new Color(0.84f, 0.58f, 0.28f, 0.26f), new Vector2(14f, 14f), new Vector2(-14f, -14f), 1);
    }

    private void EnsureMuseumBrandStamp(string objectName)
    {
        GameObject target = FindObject(objectName);
        if (target == null || target.transform.Find("Chrome_MuseoMarca") != null)
        {
            return;
        }

        GameObject stamp = new GameObject("Chrome_MuseoMarca", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI), typeof(LayoutElement));
        stamp.transform.SetParent(target.transform, false);
        stamp.transform.SetAsFirstSibling();

        RectTransform rect = stamp.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 1f);
        rect.anchorMax = new Vector2(0.5f, 1f);
        rect.pivot = new Vector2(0.5f, 1f);
        rect.anchoredPosition = new Vector2(0f, -16f);
        rect.sizeDelta = new Vector2(360f, 54f);

        TMP_Text text = stamp.GetComponent<TMP_Text>();
        text.text = "Museo Virtual\nPatrimonio de Valparaiso";
        text.color = new Color(0.98f, 0.79f, 0.55f, 0.62f);
        text.fontSize = 20f;
        text.fontStyle = FontStyles.Bold;
        text.alignment = TextAlignmentOptions.Center;
        text.raycastTarget = false;
        text.lineSpacing = -18f;

        stamp.GetComponent<LayoutElement>().ignoreLayout = true;
    }

    private void EnsureUiLayer(Transform parent, string name, Sprite sprite, Color color, Vector2 offsetMin, Vector2 offsetMax, int siblingIndex)
    {
        Transform existing = parent.Find(name);
        GameObject layer = existing != null ? existing.gameObject : new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(LayoutElement));
        layer.transform.SetParent(parent, false);
        layer.transform.SetSiblingIndex(Mathf.Clamp(siblingIndex, 0, parent.childCount - 1));

        RectTransform rect = layer.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = offsetMin;
        rect.offsetMax = offsetMax;

        Image image = layer.GetComponent<Image>();
        image.sprite = sprite;
        image.type = Image.Type.Sliced;
        image.color = color;
        image.raycastTarget = false;

        LayoutElement layoutElement = layer.GetComponent<LayoutElement>();
        if (layoutElement != null)
        {
            layoutElement.ignoreLayout = true;
        }
    }

    private void StyleMuseumText(string objectName, float maxSize, Color color, bool title, TextAlignmentOptions alignment)
    {
        TMP_Text text = FindObject(objectName)?.GetComponent<TMP_Text>();
        if (text == null)
        {
            return;
        }

        ApplyAntiqueFont(text);
        text.color = color;
        text.enableAutoSizing = true;
        text.fontSizeMin = Mathf.Max(13f, maxSize * 0.70f);
        text.fontSizeMax = maxSize;
        text.fontStyle = title ? FontStyles.Bold : FontStyles.Normal;
        text.alignment = alignment;
        text.characterSpacing = 0f;
        text.lineSpacing = title ? -4f : 4f;

        Shadow shadow = text.GetComponent<Shadow>();
        if (shadow == null)
        {
            shadow = text.gameObject.AddComponent<Shadow>();
        }
        shadow.effectColor = title ? new Color(0.65f, 0.45f, 0.22f, 0.22f) : new Color(0f, 0f, 0f, 0.08f);
        shadow.effectDistance = title ? new Vector2(0f, -1.5f) : new Vector2(0f, -1f);
    }

    private void ApplyAntiqueFont(TMP_Text text)
    {
        if (text != null && antiqueFontAsset != null)
        {
            text.font = antiqueFontAsset;
        }
    }

    private void StyleMuseumButton(string objectName, Color background, Color textColor)
    {
        GameObject target = FindObject(objectName);
        if (target == null)
        {
            return;
        }

        Image image = target.GetComponent<Image>();
        if (image != null)
        {
            image.sprite = uiMetalPanelSprite;
            image.type = Image.Type.Sliced;
            image.color = background;
        }

        Outline outline = target.GetComponent<Outline>();
        if (outline == null)
        {
            outline = target.AddComponent<Outline>();
        }
        outline.effectColor = new Color(0.96f, 0.72f, 0.38f, 0.55f);
        outline.effectDistance = new Vector2(1f, -1f);

        Button button = target.GetComponent<Button>();
        if (button != null)
        {
            ColorBlock colors = button.colors;
            colors.normalColor = background;
            colors.highlightedColor = Color.Lerp(background, new Color(1f, 0.82f, 0.48f, 1f), 0.22f);
            colors.pressedColor = Color.Lerp(background, Color.black, 0.22f);
            colors.selectedColor = colors.highlightedColor;
            button.colors = colors;
        }

        foreach (TMP_Text text in target.GetComponentsInChildren<TMP_Text>(true))
        {
            ApplyAntiqueFont(text);
            text.color = textColor;
            text.fontStyle = FontStyles.Bold;
            text.enableAutoSizing = true;
            text.fontSizeMin = 14f;
            text.fontSizeMax = 20f;
        }
    }

    private void StyleMuseumAnswerButton(string objectName)
    {
        GameObject target = FindObject(objectName);
        if (target == null)
        {
            return;
        }

        Image image = target.GetComponent<Image>();
        if (image != null)
        {
            image.sprite = uiParchmentSprite;
            image.type = Image.Type.Sliced;
            image.color = new Color(1f, 0.90f, 0.68f, 0.96f);
        }

        Outline outline = target.GetComponent<Outline>();
        if (outline == null)
        {
            outline = target.AddComponent<Outline>();
        }
        outline.effectColor = new Color(0.22f, 0.11f, 0.035f, 0.86f);
        outline.effectDistance = new Vector2(2f, -2f);

        TMP_Text text = target.GetComponentInChildren<TMP_Text>(true);
        if (text != null)
        {
            ApplyAntiqueFont(text);
            text.color = Hex("24170D");
            text.fontSizeMin = 15f;
            text.fontSizeMax = 19f;
            text.fontStyle = FontStyles.Normal;
        }
    }

    private void StyleMuseumInput()
    {
        TMP_InputField input = FindObject("InputPregunta")?.GetComponent<TMP_InputField>();
        if (input == null)
        {
            return;
        }

        if (input.textComponent != null)
        {
            input.textComponent.color = new Color(1f, 0.88f, 0.62f, 1f);
            input.textComponent.fontSize = 17f;
        }

        if (input.placeholder is TMP_Text placeholder)
        {
            placeholder.color = new Color(0.86f, 0.68f, 0.46f, 0.78f);
            placeholder.fontStyle = FontStyles.Italic;
        }
    }

    // ═══════════════════════════════════════════════════════════════════
    //  MENU THEME (unchanged)
    // ═══════════════════════════════════════════════════════════════════

    private void ApplyMenuTheme()
    {
        GameObject canvas = FindObject("Canvas_Menu");
        if (canvas == null)
        {
            return;
        }

        if (canvas.transform.Find("MenuVisualRoot") != null)
        {
            StyleExistingMenuComposition();

            Camera styledCamera = Camera.main;
            if (styledCamera != null)
            {
                styledCamera.backgroundColor = Hex("080E24");
            }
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
        StyleExistingMenuComposition();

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

    private void StyleExistingMenuComposition()
    {
        RectTransform titlePlate = FindObject("PlacaTitulo")?.GetComponent<RectTransform>();
        if (titlePlate != null)
        {
            titlePlate.sizeDelta = new Vector2(790f, 96f);
            titlePlate.anchoredPosition = new Vector2(0f, 292f);
        }

        SetMenuImageAlpha("MarcoPrincipal", 0.58f);
        SetMenuImageAlpha("MarcoBronce", 0.48f);
        SetMenuImageAlpha("MarcoInterior", 0.52f);
        SetMenuImageAlpha("PlacaTitulo", 0.70f);
        SetMenuImageAlpha("FileteTitulo", 0.46f);
        SetMenuImageAlpha("BtnIniciar", 0.66f);
        SetMenuImageAlpha("BtnInstrucciones", 0.66f);
        SetMenuImageAlpha("BtnSalir", 0.66f);
        SetMenuImageAlpha("RepisaMadera", 0.48f);

        Outline titleOutline = FindObject("PlacaTitulo")?.GetComponent<Outline>();
        if (titleOutline != null)
        {
            titleOutline.effectColor = new Color(0f, 0f, 0f, 0.38f);
            titleOutline.effectDistance = new Vector2(0f, -4f);
        }
    }

    private void SetMenuImageAlpha(string objectName, float alpha)
    {
        Image image = FindObject(objectName)?.GetComponent<Image>();
        if (image == null)
        {
            return;
        }

        Color color = image.color;
        color.a = alpha;
        image.color = color;
    }

    // ═══════════════════════════════════════════════════════════════════
    //  UI STYLING HELPERS (unchanged)
    // ═══════════════════════════════════════════════════════════════════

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
            shadow.effectColor = new Color(0.08f, 0.05f, 0.02f, 0.26f);
            shadow.effectDistance = new Vector2(0f, -4f);
        }

        bool accentPanel = objectName == "PanelUI" || objectName == "PanelInfo" || objectName == "PanelChat" || objectName == "PanelQuiz";
        EnsurePanelChrome(target, accentPanel);
    }

    private void EnsurePanelChrome(GameObject target, bool accentPanel)
    {
        RectTransform parentRect = target.GetComponent<RectTransform>();
        if (parentRect == null)
        {
            return;
        }

        Transform existingBackground = target.transform.Find("Chrome_FondoMuseo");
        if (existingBackground == null)
        {
            GameObject background = new GameObject("Chrome_FondoMuseo", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(LayoutElement));
            background.transform.SetParent(target.transform, false);
            background.transform.SetAsFirstSibling();

            RectTransform rect = background.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = new Vector2(6f, 6f);
            rect.offsetMax = new Vector2(-6f, -6f);

            Image image = background.GetComponent<Image>();
            image.sprite = uiPanelTextureSprite;
            image.type = Image.Type.Sliced;
            image.color = new Color(1f, 1f, 1f, 0.36f);
            image.raycastTarget = false;

            background.GetComponent<LayoutElement>().ignoreLayout = true;
        }

        if (!accentPanel || target.transform.Find("Chrome_LineaBronce") != null)
        {
            return;
        }

        GameObject accent = new GameObject("Chrome_LineaBronce", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(LayoutElement));
        accent.transform.SetParent(target.transform, false);
        accent.transform.SetSiblingIndex(Mathf.Min(1, target.transform.childCount - 1));

        RectTransform accentRect = accent.GetComponent<RectTransform>();
        accentRect.anchorMin = new Vector2(0f, 1f);
        accentRect.anchorMax = new Vector2(1f, 1f);
        accentRect.pivot = new Vector2(0.5f, 1f);
        accentRect.offsetMin = new Vector2(18f, -10f);
        accentRect.offsetMax = new Vector2(-18f, -4f);

        Image accentImage = accent.GetComponent<Image>();
        accentImage.color = new Color(GoldPlaque.r, GoldPlaque.g, GoldPlaque.b, 0.78f);
        accentImage.raycastTarget = false;

        accent.GetComponent<LayoutElement>().ignoreLayout = true;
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
            ApplyAntiqueFont(text);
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
            ApplyAntiqueFont(text);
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
        ApplyAntiqueFont(text);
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
            layout.padding = new RectOffset(12, 12, 12, 30);
            layout.spacing = 12f;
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
        ApplyAntiqueFont(text);
        text.fontSize = size;
        text.enableAutoSizing = true;
        text.fontSizeMin = Mathf.Max(14f, size * 0.78f);
        text.fontSizeMax = size;
        text.fontStyle = FontStyles.Bold;
        text.characterSpacing = 0f;
        text.lineSpacing = 0f;
        text.textWrappingMode = TextWrappingModes.Normal;
        text.overflowMode = TextOverflowModes.Ellipsis;
    }

    private void StyleBody(string objectName, float size, Color color)
    {
        TMP_Text text = FindObject(objectName)?.GetComponent<TMP_Text>();
        if (text == null)
        {
            return;
        }

        text.color = color;
        ApplyAntiqueFont(text);
        text.fontSize = size;
        text.enableAutoSizing = true;
        text.fontSizeMin = Mathf.Max(13f, size * 0.82f);
        text.fontSizeMax = size;
        text.fontStyle = FontStyles.Normal;
        text.characterSpacing = 0f;
        text.lineSpacing = 6f;
        text.textWrappingMode = TextWrappingModes.Normal;
    }

    // ═══════════════════════════════════════════════════════════════════
    //  TEXT / FORMAT HELPERS (unchanged)
    // ═══════════════════════════════════════════════════════════════════


}
