using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public partial class VirtualMuseumVisualTheme : MonoBehaviour
{
    // ───────────────────────────── Singleton ─────────────────────────────

    private static VirtualMuseumVisualTheme instance;

    // ───────────────────────────── Palette ─────────────────────────────

    private static readonly Color PucvBlue = Hex("003B7A");
    private static readonly Color PucvBlueSoft = Hex("1E5AA8");
    private static readonly Color PucvRed = Hex("C62828");
    private static readonly Color White = Color.white;
    private static readonly Color GrayLight = Hex("F2F4F7");
    private static readonly Color GrayMedium = Hex("D9DEE5");
    private static readonly Color GrayDark = Hex("2F3A45");

    private static readonly Color GoldPlaque = Hex("EDB847");
    private static readonly Color WarmCeiling = Hex("FFF5D6");
    private static readonly Color BronzeOxidized = Hex("8B6914");
    private static readonly Color NobleWood = Hex("5C3A1E");

    // ───────────────────────────── Sprites ─────────────────────────────

    private Sprite roundedPanelSprite;
    private Sprite roundedButtonSprite;
    private Sprite roundedPillSprite;
    private Sprite menuBackgroundSprite;
    private Sprite uiPanelTextureSprite;
    private Sprite uiWoodPanelSprite;
    private Sprite uiParchmentSprite;
    private Sprite uiMetalPanelSprite;
    private Sprite uiDarkInsetSprite;
    private TMP_FontAsset antiqueFontAsset;

    // ───────────────────────────── Materials ─────────────────────────────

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

    private Material nobleWoodMaterial;
    private Material bronzeMaterial;
    private Material goldPlaqueMaterial;
    private Material pedestalMaterial;

    private Material academicRedMaterial;
    private Material goldTrimMaterial;
    private Material glassSkylightMaterial;
    private Material plasterPanelMaterial;
    private Material plasterInsetMaterial;
    private Material floorPlankDarkMaterial;
    private Material floorPlankLightMaterial;
    private Material darkLeatherMaterial;
    private Material antiquePaperMaterial;
    private Material railMetalMaterial;

    // ───────────────────────────── Gallery State ─────────────────────────

    private bool galleryActive;
    private Bounds galleryBounds;
    private const string QuizPaintingTitle = "Quiz Cultural de Valpara\u00EDso";

    // ═══════════════════════════════════════════════════════════════════
    //  LIFECYCLE
    // ═══════════════════════════════════════════════════════════════════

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
        BuildFonts();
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

    // ═══════════════════════════════════════════════════════════════════
    //  CHAT MESSAGE (preserved for ChatManager)
    // ═══════════════════════════════════════════════════════════════════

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
        string formattedText = FormatChatText(texto, cleanText, visitante, guia);
        text.text = formattedText;
        text.color = GrayDark;
        text.fontSize = 17f;
        text.fontStyle = FontStyles.Normal;
        text.alignment = TextAlignmentOptions.TopLeft;
        text.textWrappingMode = TextWrappingModes.Normal;
        text.overflowMode = TextOverflowModes.Overflow;
        text.richText = true;
        text.raycastTarget = false;
        text.margin = Vector4.zero;

        const float bubbleWidth = 430f;
        const float horizontalPadding = 16f;
        const float topPadding = 14f;
        const float bottomPadding = 20f;
        const float layoutSafety = 4f;
        float textWidth = bubbleWidth - horizontalPadding * 2f;
        float textHeight = text.GetPreferredValues(formattedText, textWidth, 0f).y;
        float preferredHeight = Mathf.Max(64f, textHeight + topPadding + bottomPadding + layoutSafety);

        RectTransform textRect = textObject.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = new Vector2(horizontalPadding, bottomPadding);
        textRect.offsetMax = new Vector2(-horizontalPadding, -topPadding);

        RectTransform bubbleRect = bubble.GetComponent<RectTransform>();
        bubbleRect.sizeDelta = new Vector2(bubbleWidth, preferredHeight);

        LayoutElement bubbleLayout = bubble.GetComponent<LayoutElement>();
        bubbleLayout.preferredWidth = bubbleWidth;
        bubbleLayout.preferredHeight = preferredHeight;
        bubbleLayout.flexibleWidth = 0f;

        LayoutElement wrapperLayout = wrapper.GetComponent<LayoutElement>();
        wrapperLayout.preferredHeight = preferredHeight + 4f;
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

    // ═══════════════════════════════════════════════════════════════════
    //  THEME ORCHESTRATION
    // ═══════════════════════════════════════════════════════════════════

    private IEnumerator ApplyThemeDelayed()
    {
        yield return null;
        ApplyTheme();
    }

    private void ApplyTheme()
    {
        galleryActive = ApplyGalleryModel();

        ApplyExhibitMaterials();

        if (galleryActive)
        {
            HideOldRoom();
            RepositionExhibitsInGallery();
            CreateQuizPainting();
            ApplyGalleryLighting();
            ApplyEnhancedFrames();
            CreateClassicalPedestals();
        }
        else
        {
            ApplyFallbackRoom();
        }

        ApplyExhibitPlaques();
        ApplyUiTheme();
        ApplyMenuTheme();
    }

    // ═══════════════════════════════════════════════════════════════════
    //  ASSET BUILDING
    // ═══════════════════════════════════════════════════════════════════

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

    // ═══════════════════════════════════════════════════════════════════
    //  MATERIAL / SPRITE FACTORIES (unchanged)
    // ═══════════════════════════════════════════════════════════════════


}
