using TMPro;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;

public partial class VirtualMuseumVisualTheme
{
    private void BuildSprites()
    {
        roundedPanelSprite = CreateRoundedSprite(40, 10);
        roundedButtonSprite = CreateRoundedSprite(32, 8);
        roundedPillSprite = CreateRoundedSprite(28, 14);
        menuBackgroundSprite = CreateVerticalGradientSprite(Hex("001F41"), PucvBlue, Hex("F7F9FC"));
        uiPanelTextureSprite = CreatePaperPanelSprite(new Color(1f, 0.985f, 0.94f), new Color(0.91f, 0.94f, 0.98f));
        uiWoodPanelSprite = CreateWoodPanelSprite();
        uiParchmentSprite = CreateParchmentSprite();
        uiMetalPanelSprite = CreateBrushedMetalSprite();
        uiDarkInsetSprite = CreateDarkInsetSprite();
    }

    private void BuildMaterials()
    {
        Texture2D oakTexture = CreateWoodTexture("TEX_Runtime_MaderaRoble", new Color(0.38f, 0.19f, 0.08f), new Color(0.78f, 0.43f, 0.19f), 128, 128, 14f);
        Texture2D darkOakTexture = CreateWoodTexture("TEX_Runtime_MaderaNogal", new Color(0.20f, 0.10f, 0.045f), new Color(0.55f, 0.29f, 0.13f), 128, 128, 18f);
        Texture2D plasterTexture = CreateNoiseTexture("TEX_Runtime_EstucoFino", new Color(0.77f, 0.72f, 0.68f), new Color(0.98f, 0.94f, 0.88f), 128, 128, 0.08f, 7.5f);
        Texture2D redPlasterTexture = CreateNoiseTexture("TEX_Runtime_EstucoRojoPatrimonial", new Color(0.30f, 0.08f, 0.08f), new Color(0.58f, 0.18f, 0.18f), 128, 128, 0.1f, 6.5f);
        Texture2D ceilingTexture = CreateNoiseTexture("TEX_Runtime_TechoYeso", new Color(0.78f, 0.78f, 0.74f), new Color(1f, 0.96f, 0.86f), 128, 128, 0.07f, 8f);
        Texture2D stoneTexture = CreateStoneTexture("TEX_Runtime_PiedraPulida", new Color(0.45f, 0.39f, 0.34f), new Color(0.72f, 0.66f, 0.58f), 128, 128);
        Texture2D paperTexture = CreateNoiseTexture("TEX_Runtime_PapelMuseo", new Color(0.83f, 0.78f, 0.66f), new Color(1f, 0.95f, 0.78f), 96, 96, 0.06f, 10f);

        floorMaterial = CreateTexturedStandardMaterial("MAT_Runtime_Piso_MaderaPulida_Veteada", new Color(0.61f, 0.39f, 0.21f, 1f), 0.58f, 0f, oakTexture, new Vector2(2.4f, 7.5f));
        floorPlankDarkMaterial = CreateTexturedStandardMaterial("MAT_Runtime_Tabla_MaderaOscura", new Color(0.47f, 0.25f, 0.11f, 1f), 0.62f, 0f, darkOakTexture, new Vector2(0.9f, 5f));
        floorPlankLightMaterial = CreateTexturedStandardMaterial("MAT_Runtime_Tabla_MaderaClara", new Color(0.75f, 0.45f, 0.22f, 1f), 0.64f, 0f, oakTexture, new Vector2(0.9f, 5f));
        wallMaterial = CreateTexturedStandardMaterial("MAT_Runtime_Estuco_Patrimonial_Claro", new Color(0.89f, 0.84f, 0.79f, 1f), 0.36f, 0f, plasterTexture, new Vector2(3f, 4f));
        plasterPanelMaterial = CreateTexturedStandardMaterial("MAT_Runtime_Panel_Estuco_Iluminado", new Color(0.96f, 0.91f, 0.84f, 1f), 0.42f, 0f, plasterTexture, new Vector2(2f, 2f));
        plasterInsetMaterial = CreateTexturedStandardMaterial("MAT_Runtime_Panel_Estuco_Sombra", new Color(0.70f, 0.64f, 0.59f, 1f), 0.28f, 0f, plasterTexture, new Vector2(2.5f, 2.5f));
        ceilingMaterial = CreateTexturedStandardMaterial("MAT_Runtime_Techo_Yeseria_Calida", new Color(0.90f, 0.86f, 0.76f, 1f), 0.34f, 0f, ceilingTexture, new Vector2(3f, 5f));
        interactiveMaterial = CreateStandardMaterial("MAT_Runtime_PuntoInteractivo_Azul", new Color(0.055f, 0.22f, 0.44f, 1f), 0.5f, 0f, new Color(0.01f, 0.045f, 0.075f));
        trimMaterial = CreateStandardMaterial("MAT_Runtime_Moldura_GrisAzulado", new Color(0.16f, 0.22f, 0.28f, 1f), 0.4f, 0f);
        lightStripMaterial = CreateStandardMaterial("MAT_Runtime_Linea_Luminosa", new Color(1f, 0.96f, 0.84f, 1f), 0.1f, 0f, new Color(0.25f, 0.21f, 0.12f));
        plaqueMaterial = CreateStandardMaterial("MAT_Runtime_Placa_Dorada", new Color(0.93f, 0.72f, 0.28f, 1f), 0.36f, 0f, new Color(0.12f, 0.07f, 0.015f));
        decorativeCanvasMaterialA = CreateStandardMaterial("MAT_Runtime_Cuadro_Decorativo_A", new Color(0.78f, 0.84f, 0.88f, 1f), 0.28f, 0f);
        decorativeCanvasMaterialB = CreateStandardMaterial("MAT_Runtime_Cuadro_Decorativo_B", new Color(0.62f, 0.70f, 0.58f, 1f), 0.3f, 0f);
        decorativeCanvasMaterialC = CreateStandardMaterial("MAT_Runtime_Cuadro_Decorativo_C", new Color(0.82f, 0.72f, 0.58f, 1f), 0.32f, 0f);

        nobleWoodMaterial = CreateTexturedStandardMaterial("MAT_Runtime_Madera_Noble_Profunda", new Color(NobleWood.r, NobleWood.g, NobleWood.b, 1f), 0.58f, 0f, darkOakTexture, new Vector2(1.2f, 4f));
        bronzeMaterial = CreateTexturedStandardMaterial("MAT_Runtime_Bronce_Oxidado_Cepillado", new Color(BronzeOxidized.r, BronzeOxidized.g, BronzeOxidized.b, 1f), 0.52f, 0.4f, CreateNoiseTexture("TEX_Runtime_BronceCepillado", new Color(0.40f, 0.29f, 0.08f), new Color(0.85f, 0.62f, 0.18f), 96, 96, 0.12f, 18f), new Vector2(1f, 3f), new Color(0.04f, 0.025f, 0.005f));
        goldPlaqueMaterial = CreateTexturedStandardMaterial("MAT_Runtime_Placa_Bronce_Dorado_Cepillado", new Color(GoldPlaque.r, GoldPlaque.g, GoldPlaque.b, 1f), 0.62f, 0.35f, CreateNoiseTexture("TEX_Runtime_OroCepillado", new Color(0.64f, 0.42f, 0.08f), new Color(1f, 0.83f, 0.28f), 96, 96, 0.08f, 20f), new Vector2(1f, 3f), new Color(0.13f, 0.09f, 0.02f));
        pedestalMaterial = CreateTexturedStandardMaterial("MAT_Runtime_Pedestal_PiedraPulida", new Color(0.57f, 0.50f, 0.42f, 1f), 0.5f, 0f, stoneTexture, new Vector2(1.4f, 1.4f));

        academicRedMaterial = CreateTexturedStandardMaterial("MAT_Runtime_Pared_RojaAcademica_Texturada", new Color(0.42f, 0.12f, 0.15f, 1f), 0.26f, 0f, redPlasterTexture, new Vector2(2f, 5f));
        goldTrimMaterial = CreateTexturedStandardMaterial("MAT_Runtime_Trim_Oro_Antiguo", new Color(0.85f, 0.70f, 0.22f, 1f), 0.78f, 0.85f, CreateNoiseTexture("TEX_Runtime_OroAntiguo", new Color(0.52f, 0.37f, 0.08f), new Color(1f, 0.86f, 0.34f), 96, 96, 0.08f, 15f), new Vector2(1f, 2f));
        glassSkylightMaterial = CreateStandardMaterial("MAT_Runtime_Claraboya_Vidrio", new Color(0.95f, 0.97f, 1f, 1f), 0.9f, 0.1f, new Color(0.35f, 0.33f, 0.28f));
        darkLeatherMaterial = CreateTexturedStandardMaterial("MAT_Runtime_Cuero_Oscuro_Banco", new Color(0.22f, 0.12f, 0.08f, 1f), 0.48f, 0f, CreateNoiseTexture("TEX_Runtime_CueroGranulado", new Color(0.10f, 0.055f, 0.035f), new Color(0.36f, 0.20f, 0.12f), 96, 96, 0.18f, 22f), new Vector2(2f, 2f));
        antiquePaperMaterial = CreateTexturedStandardMaterial("MAT_Runtime_Papel_Antiguo_Placa", new Color(0.95f, 0.87f, 0.66f, 1f), 0.24f, 0f, paperTexture, new Vector2(1.5f, 1f));
        railMetalMaterial = CreateStandardMaterial("MAT_Runtime_Baranda_BronceOscuro", new Color(0.54f, 0.39f, 0.13f, 1f), 0.62f, 0.55f, new Color(0.05f, 0.035f, 0.01f));
    }

    private void BuildFonts()
    {
        if (antiqueFontAsset != null)
        {
            return;
        }

        Font sourceFont = Font.CreateDynamicFontFromOSFont(
            new[] { "Georgia", "Garamond", "Palatino Linotype", "Times New Roman" },
            90
        );

        if (sourceFont == null)
        {
            return;
        }

        antiqueFontAsset = TMP_FontAsset.CreateFontAsset(sourceFont, 90, 9, GlyphRenderMode.SDFAA, 1024, 1024, AtlasPopulationMode.Dynamic);
        if (antiqueFontAsset == null)
        {
            return;
        }

        antiqueFontAsset.name = "TMP_Runtime_FuenteAntiguaElegante";
    }

    // ═══════════════════════════════════════════════════════════════════
    //  GALLERY MODEL INTEGRATION
    // ═══════════════════════════════════════════════════════════════════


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

    private static Material CreateTexturedStandardMaterial(string name, Color color, float smoothness, float metallic, Texture2D texture, Vector2 textureScale, Color? emission = null)
    {
        Material material = CreateStandardMaterial(name, color, smoothness, metallic, emission);
        if (texture != null)
        {
            material.mainTexture = texture;
            material.mainTextureScale = textureScale;
        }

        return material;
    }

    private static Texture2D CreateNoiseTexture(string name, Color low, Color high, int width, int height, float grain, float scale)
    {
        Texture2D texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
        texture.name = name;
        texture.wrapMode = TextureWrapMode.Repeat;
        texture.filterMode = FilterMode.Bilinear;

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                float nx = x / (float)width;
                float ny = y / (float)height;
                float n = Mathf.PerlinNoise(nx * scale + 3.17f, ny * scale + 8.41f);
                float fine = Mathf.PerlinNoise(nx * scale * 4.1f + 19.2f, ny * scale * 4.1f + 2.6f);
                float t = Mathf.Clamp01(n * 0.72f + fine * grain);
                texture.SetPixel(x, y, Color.Lerp(low, high, t));
            }
        }

        texture.Apply();
        return texture;
    }

    private static Texture2D CreateWoodTexture(string name, Color dark, Color light, int width, int height, float rings)
    {
        Texture2D texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
        texture.name = name;
        texture.wrapMode = TextureWrapMode.Repeat;
        texture.filterMode = FilterMode.Bilinear;

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                float nx = x / (float)width;
                float ny = y / (float)height;
                float wave = Mathf.Sin((nx * rings + Mathf.PerlinNoise(nx * 3f, ny * 9f) * 1.65f) * Mathf.PI * 2f);
                float pore = Mathf.PerlinNoise(nx * 34f + 4.4f, ny * 5f + 2.2f) * 0.16f;
                float t = Mathf.Clamp01(0.52f + wave * 0.28f + pore);
                texture.SetPixel(x, y, Color.Lerp(dark, light, t));
            }
        }

        texture.Apply();
        return texture;
    }

    private static Texture2D CreateStoneTexture(string name, Color dark, Color light, int width, int height)
    {
        Texture2D texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
        texture.name = name;
        texture.wrapMode = TextureWrapMode.Repeat;
        texture.filterMode = FilterMode.Bilinear;

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                float nx = x / (float)width;
                float ny = y / (float)height;
                float baseNoise = Mathf.PerlinNoise(nx * 7.5f, ny * 7.5f);
                float vein = Mathf.Abs(Mathf.Sin((nx * 5.2f + ny * 3.7f + baseNoise * 1.8f) * Mathf.PI));
                float t = Mathf.Clamp01(baseNoise * 0.62f + Mathf.Pow(vein, 18f) * 0.38f);
                texture.SetPixel(x, y, Color.Lerp(dark, light, t));
            }
        }

        texture.Apply();
        return texture;
    }

    private static Sprite CreatePaperPanelSprite(Color top, Color bottom)
    {
        const int width = 64;
        const int height = 64;
        Texture2D texture = new Texture2D(width, height, TextureFormat.ARGB32, false);
        texture.name = "SPR_Runtime_TexturaPanelMuseo";
        texture.wrapMode = TextureWrapMode.Clamp;
        texture.filterMode = FilterMode.Bilinear;

        for (int y = 0; y < height; y++)
        {
            float vertical = y / (height - 1f);
            for (int x = 0; x < width; x++)
            {
                float grain = Mathf.PerlinNoise(x * 0.19f + 12f, y * 0.19f + 4f) * 0.075f;
                Color color = Color.Lerp(bottom, top, vertical);
                color = Color.Lerp(color, Color.white, grain);
                color.a = 1f;
                texture.SetPixel(x, y, color);
            }
        }

        texture.Apply();
        return Sprite.Create(texture, new Rect(0, 0, width, height), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, Vector4.one * 12f);
    }

    private static Sprite CreateWoodPanelSprite()
    {
        const int width = 128;
        const int height = 128;
        Texture2D texture = new Texture2D(width, height, TextureFormat.ARGB32, false);
        texture.name = "SPR_Runtime_UI_MaderaBarnizada";
        texture.wrapMode = TextureWrapMode.Clamp;
        texture.filterMode = FilterMode.Bilinear;

        Color dark = Hex("3A1607");
        Color mid = Hex("7B3518");
        Color warm = Hex("B66A32");

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                float nx = x / (float)width;
                float ny = y / (float)height;
                float grain = Mathf.Sin((ny * 16f + Mathf.PerlinNoise(nx * 5f, ny * 18f) * 2.2f) * Mathf.PI);
                float knots = Mathf.PerlinNoise(nx * 9.5f + 2f, ny * 3.4f + 7f);
                float highlight = Mathf.Clamp01(0.40f + grain * 0.22f + knots * 0.28f);
                Color color = Color.Lerp(dark, warm, highlight);
                color = Color.Lerp(color, mid, Mathf.PerlinNoise(nx * 24f, ny * 5f) * 0.22f);
                texture.SetPixel(x, y, color);
            }
        }

        AddSoftRectVignette(texture, new Color(0.05f, 0.02f, 0.005f, 1f), 0.35f);
        texture.Apply();
        return Sprite.Create(texture, new Rect(0, 0, width, height), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, Vector4.one * 18f);
    }

    private static Sprite CreateParchmentSprite()
    {
        const int width = 128;
        const int height = 128;
        Texture2D texture = new Texture2D(width, height, TextureFormat.ARGB32, false);
        texture.name = "SPR_Runtime_UI_PergaminoAntiguo";
        texture.wrapMode = TextureWrapMode.Clamp;
        texture.filterMode = FilterMode.Bilinear;

        Color edge = Hex("8A5A2C");
        Color body = Hex("F6E5B7");
        Color light = Hex("FFF4CF");

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                float nx = x / (float)width;
                float ny = y / (float)height;
                float border = Mathf.Min(Mathf.Min(nx, 1f - nx), Mathf.Min(ny, 1f - ny));
                float noise = Mathf.PerlinNoise(nx * 12f + 4f, ny * 12f + 8f);
                Color color = Color.Lerp(body, light, noise * 0.34f);
                float edgeT = Mathf.Clamp01((0.16f - border) / 0.16f);
                color = Color.Lerp(color, edge, edgeT * (0.55f + noise * 0.25f));
                texture.SetPixel(x, y, color);
            }
        }

        texture.Apply();
        return Sprite.Create(texture, new Rect(0, 0, width, height), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, Vector4.one * 18f);
    }

    private static Sprite CreateBrushedMetalSprite()
    {
        const int width = 128;
        const int height = 128;
        Texture2D texture = new Texture2D(width, height, TextureFormat.ARGB32, false);
        texture.name = "SPR_Runtime_UI_MetalCepillado";
        texture.wrapMode = TextureWrapMode.Clamp;
        texture.filterMode = FilterMode.Bilinear;

        Color dark = Hex("2D2924");
        Color mid = Hex("8B8170");
        Color light = Hex("C9BCA2");

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                float nx = x / (float)width;
                float ny = y / (float)height;
                float horizontalBrush = Mathf.PerlinNoise(nx * 42f, ny * 3.2f);
                float verticalShade = Mathf.Lerp(0.75f, 1.12f, 1f - Mathf.Abs(ny - 0.5f) * 1.35f);
                float t = Mathf.Clamp01((0.38f + horizontalBrush * 0.44f) * verticalShade);
                Color color = t < 0.62f
                    ? Color.Lerp(dark, mid, t / 0.62f)
                    : Color.Lerp(mid, light, (t - 0.62f) / 0.38f);
                texture.SetPixel(x, y, color);
            }
        }

        AddSoftRectVignette(texture, new Color(0.03f, 0.025f, 0.02f, 1f), 0.28f);
        texture.Apply();
        return Sprite.Create(texture, new Rect(0, 0, width, height), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, Vector4.one * 16f);
    }

    private static Sprite CreateDarkInsetSprite()
    {
        const int width = 96;
        const int height = 96;
        Texture2D texture = new Texture2D(width, height, TextureFormat.ARGB32, false);
        texture.name = "SPR_Runtime_UI_RecuadroOscuro";
        texture.wrapMode = TextureWrapMode.Clamp;
        texture.filterMode = FilterMode.Bilinear;

        Color center = Hex("2A251E");
        Color edge = Hex("070604");

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                float nx = x / (float)(width - 1);
                float ny = y / (float)(height - 1);
                float d = Vector2.Distance(new Vector2(nx, ny), new Vector2(0.5f, 0.5f));
                float noise = Mathf.PerlinNoise(nx * 16f + 3f, ny * 16f + 5f) * 0.08f;
                Color color = Color.Lerp(center, edge, Mathf.Clamp01(d * 1.55f + noise));
                texture.SetPixel(x, y, color);
            }
        }

        texture.Apply();
        return Sprite.Create(texture, new Rect(0, 0, width, height), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, Vector4.one * 14f);
    }

    private static void AddSoftRectVignette(Texture2D texture, Color vignetteColor, float strength)
    {
        int width = texture.width;
        int height = texture.height;

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                float nx = x / (float)(width - 1);
                float ny = y / (float)(height - 1);
                float edge = Mathf.Min(Mathf.Min(nx, 1f - nx), Mathf.Min(ny, 1f - ny));
                float t = Mathf.Clamp01((0.22f - edge) / 0.22f) * strength;
                texture.SetPixel(x, y, Color.Lerp(texture.GetPixel(x, y), vignetteColor, t));
            }
        }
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

    // ═══════════════════════════════════════════════════════════════════
    //  UTILITY
    // ═══════════════════════════════════════════════════════════════════


}