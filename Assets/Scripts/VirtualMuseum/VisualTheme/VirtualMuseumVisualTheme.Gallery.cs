using TMPro;
using UnityEngine;

public partial class VirtualMuseumVisualTheme
{
    private static readonly float[] SideWallPilasterZ = { -10f, -6f, -2f, 2f, 6f, 10f };
    private static readonly int[] SideWallExhibitBays = { 0, 2, 4 };
    private static readonly int[] SideWallPanelBays = { 1, 3 };

    private bool ApplyGalleryModel()
    {
        GameObject existing = FindObject("Galeria_HWY");
        if (existing != null)
        {
            BuildPatrimonialGalleryDetails(existing.transform);
            galleryBounds = GetWorldBounds(existing);
            return true;
        }

        GameObject gallery = new GameObject("Galeria_HWY");
        gallery.transform.position = Vector3.zero;
        gallery.transform.rotation = Quaternion.identity;
        gallery.transform.localScale = Vector3.one;

        BuildProceduralGallery(gallery);

        foreach (MeshFilter mf in gallery.GetComponentsInChildren<MeshFilter>(true))
        {
            if (mf.sharedMesh != null && mf.GetComponent<Collider>() == null)
            {
                MeshCollider mc = mf.gameObject.AddComponent<MeshCollider>();
                mc.sharedMesh = mf.sharedMesh;
            }
        }

        foreach (Renderer r in gallery.GetComponentsInChildren<Renderer>(true))
        {
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
            r.receiveShadows = true;
        }

        galleryBounds = GetWorldBounds(gallery);
        RepositionPlayer();

        return true;
    }

    private void BuildProceduralGallery(GameObject root)
    {
        // 1. Piso
        CreateProceduralPart("Piso_Procedural", root.transform, new Vector3(0f, -0.05f, 0f), new Vector3(8f, 0.1f, 24f), floorMaterial);

        // 2. Paredes Base
        CreateProceduralPart("Pared_Izquierda_Base", root.transform, new Vector3(-4.05f, 2.75f, 0f), new Vector3(0.1f, 5.5f, 24f), academicRedMaterial);
        CreateProceduralPart("Pared_Derecha_Base", root.transform, new Vector3(4.05f, 2.75f, 0f), new Vector3(0.1f, 5.5f, 24f), academicRedMaterial);
        CreateProceduralPart("Pared_Trasera_Base", root.transform, new Vector3(0f, 2.75f, -12.05f), new Vector3(8.2f, 5.5f, 0.1f), academicRedMaterial);
        CreateProceduralPart("Pared_Delantera_Base", root.transform, new Vector3(0f, 2.75f, 12.05f), new Vector3(8.2f, 5.5f, 0.1f), academicRedMaterial);

        // 3. Zócalo de madera noble en la parte inferior de las paredes
        CreateProceduralPart("Zocalo_Izquierdo", root.transform, new Vector3(-3.99f, 0.6f, 0f), new Vector3(0.04f, 1.2f, 24f), nobleWoodMaterial);
        CreateProceduralPart("Zocalo_Derecho", root.transform, new Vector3(3.99f, 0.6f, 0f), new Vector3(0.04f, 1.2f, 24f), nobleWoodMaterial);
        CreateProceduralPart("Zocalo_Trasero", root.transform, new Vector3(0f, 0.6f, -11.99f), new Vector3(8f, 1.2f, 0.04f), nobleWoodMaterial);
        CreateProceduralPart("Zocalo_Delantero", root.transform, new Vector3(0f, 0.6f, 11.99f), new Vector3(8f, 1.2f, 0.04f), nobleWoodMaterial);

        // 4. Moldura superior del zócalo (Oro brillante)
        CreateProceduralPart("Moldura_Zocalo_Izquierda", root.transform, new Vector3(-3.97f, 1.2f, 0f), new Vector3(0.06f, 0.04f, 24f), goldTrimMaterial);
        CreateProceduralPart("Moldura_Zocalo_Derecha", root.transform, new Vector3(3.97f, 1.2f, 0f), new Vector3(0.06f, 0.04f, 24f), goldTrimMaterial);
        CreateProceduralPart("Moldura_Zocalo_Trasera", root.transform, new Vector3(0f, 1.2f, -11.97f), new Vector3(8f, 0.04f, 0.06f), goldTrimMaterial);
        CreateProceduralPart("Moldura_Zocalo_Delantera", root.transform, new Vector3(0f, 1.2f, 11.97f), new Vector3(8f, 0.04f, 0.06f), goldTrimMaterial);

        // 5. Pilastras decorativas (Medias columnas) a lo largo de las paredes
        foreach (float z in SideWallPilasterZ)
        {
            CreatePilaster(root.transform, new Vector3(-3.92f, 2.75f, z), true);
            CreatePilaster(root.transform, new Vector3(3.92f, 2.75f, z), false);
        }

        // 6. Cornisa superior del techo
        CreateProceduralPart("Cornisa_Izquierda", root.transform, new Vector3(-3.95f, 4.4f, 0f), new Vector3(0.1f, 0.12f, 24f), nobleWoodMaterial);
        CreateProceduralPart("Cornisa_Derecha", root.transform, new Vector3(3.95f, 4.4f, 0f), new Vector3(0.1f, 0.12f, 24f), nobleWoodMaterial);
        CreateProceduralPart("Cornisa_Izquierda_Oro", root.transform, new Vector3(-3.93f, 4.46f, 0f), new Vector3(0.04f, 0.04f, 24f), goldTrimMaterial);
        CreateProceduralPart("Cornisa_Derecha_Oro", root.transform, new Vector3(3.93f, 4.46f, 0f), new Vector3(0.04f, 0.04f, 24f), goldTrimMaterial);

        // 7. Techo abovedado (Lados inclinados)
        GameObject leftSlope = CreateProceduralPart("Boveda_Izquierda", root.transform, new Vector3(-2.8f, 5.1f, 0f), new Vector3(2.6f, 0.08f, 24f), ceilingMaterial);
        leftSlope.transform.rotation = Quaternion.Euler(0f, 0f, 22f);

        GameObject rightSlope = CreateProceduralPart("Boveda_Derecha", root.transform, new Vector3(2.8f, 5.1f, 0f), new Vector3(2.6f, 0.08f, 24f), ceilingMaterial);
        rightSlope.transform.rotation = Quaternion.Euler(0f, 0f, -22f);

        // 8. Claraboya central de vidrio con vigas de madera noble
        CreateProceduralPart("Claraboya_Vidrio", root.transform, new Vector3(0f, 5.5f, 0f), new Vector3(3.2f, 0.04f, 24f), glassSkylightMaterial);
        CreateProceduralPart("Claraboya_Marco_L", root.transform, new Vector3(-1.6f, 5.48f, 0f), new Vector3(0.12f, 0.08f, 24f), nobleWoodMaterial);
        CreateProceduralPart("Claraboya_Marco_R", root.transform, new Vector3(1.6f, 5.48f, 0f), new Vector3(0.12f, 0.08f, 24f), nobleWoodMaterial);
        CreateProceduralPart("Claraboya_Marco_C", root.transform, new Vector3(0f, 5.48f, 0f), new Vector3(0.08f, 0.08f, 24f), nobleWoodMaterial);

        for (float z = -12f; z <= 12f; z += 3f)
        {
            CreateProceduralPart("Claraboya_Viga_T_" + z, root.transform, new Vector3(0f, 5.46f, z), new Vector3(3.2f, 0.06f, 0.08f), nobleWoodMaterial);
        }

        // 9. Bancos clásicos de galería
        CreateBench(root.transform, new Vector3(0f, 0f, -3.5f));
        CreateBench(root.transform, new Vector3(0f, 0f, 3.5f));

        BuildPatrimonialGalleryDetails(root.transform);
    }

    private void BuildPatrimonialGalleryDetails(Transform galleryRoot)
    {
        if (galleryRoot == null)
        {
            return;
        }

        Transform detailsFolder = EnsureRuntimeFolder(galleryRoot, "02_DetallesPatrimoniales");
        if (detailsFolder.Find("DetallePatrimonial_Runtime") != null)
        {
            return;
        }

        GameObject detailRoot = new GameObject("DetallePatrimonial_Runtime");
        detailRoot.transform.SetParent(detailsFolder, false);

        CreateFloorPlankPattern(detailRoot.transform);
        CreateWallPanelSystem(detailRoot.transform);
        CreateLayeredCornices(detailRoot.transform);
        CreateCeilingCoffers(detailRoot.transform);
        CreateLowMuseumRailings(detailRoot.transform);
        CreateDecorativeWallSconces(detailRoot.transform);
        OrganizeProceduralGalleryHierarchy(galleryRoot);
    }

    private void OrganizeProceduralGalleryHierarchy(Transform galleryRoot)
    {
        if (galleryRoot == null)
        {
            return;
        }

        Transform architectureFolder = EnsureRuntimeFolder(galleryRoot, "01_Arquitectura");
        Transform furnitureFolder = EnsureRuntimeFolder(galleryRoot, "06_Mobiliario");

        Transform[] children = new Transform[galleryRoot.childCount];
        for (int i = 0; i < galleryRoot.childCount; i++)
        {
            children[i] = galleryRoot.GetChild(i);
        }

        foreach (Transform child in children)
        {
            if (child == null || child == architectureFolder || child == furnitureFolder)
            {
                continue;
            }

            if (child.name.StartsWith("Banco_"))
            {
                child.SetParent(furnitureFolder, true);
            }
            else if (IsArchitectureGeneratedName(child.name))
            {
                child.SetParent(architectureFolder, true);
            }
        }
    }

    private bool IsArchitectureGeneratedName(string objectName)
    {
        string[] prefixes =
        {
            "Piso_",
            "Pared_",
            "Zocalo_",
            "Moldura_Zocalo_",
            "Pilastra_",
            "Cornisa_",
            "Boveda_",
            "Claraboya_"
        };

        foreach (string prefix in prefixes)
        {
            if (objectName.StartsWith(prefix))
            {
                return true;
            }
        }

        return false;
    }

    private void CreateFloorPlankPattern(Transform parent)
    {
        const float width = 7.7f;
        const float length = 23.6f;
        const int plankCount = 18;
        float plankWidth = width / plankCount;

        for (int i = 0; i < plankCount; i++)
        {
            float x = -width * 0.5f + plankWidth * (i + 0.5f);
            Material mat = i % 2 == 0 ? floorPlankLightMaterial : floorPlankDarkMaterial;
            CreateGalleryDetailPart("Piso_Tabla_" + i, parent, new Vector3(x, 0.016f, 0f), Quaternion.identity, new Vector3(plankWidth * 0.94f, 0.026f, length), mat, false);
        }

        for (int i = 1; i < plankCount; i++)
        {
            float x = -width * 0.5f + plankWidth * i;
            CreateGalleryDetailPart("Piso_Junta_Longitudinal_" + i, parent, new Vector3(x, 0.034f, 0f), Quaternion.identity, new Vector3(0.012f, 0.012f, length), bronzeMaterial, false);
        }

        for (int i = 0; i <= 8; i++)
        {
            float z = -length * 0.5f + i * (length / 8f);
            CreateGalleryDetailPart("Piso_Junta_Transversal_" + i, parent, new Vector3(0f, 0.036f, z), Quaternion.identity, new Vector3(width, 0.01f, 0.018f), bronzeMaterial, false);
        }
    }

    private void CreateWallPanelSystem(Transform parent)
    {
        for (int i = 0; i < SideWallPanelBays.Length; i++)
        {
            float panelZ = GetSideWallBayCenter(SideWallPanelBays[i]);
            CreateSideWallPanel(parent, "Izquierda_" + i, true, panelZ);
            CreateSideWallPanel(parent, "Derecha_" + i, false, panelZ);
        }

        float[] endPanelX = { -2.55f, 0f, 2.55f };
        for (int i = 0; i < endPanelX.Length; i++)
        {
            CreateEndWallPanel(parent, "Trasera_" + i, false, endPanelX[i]);
            CreateEndWallPanel(parent, "Delantera_" + i, true, endPanelX[i]);
        }
    }

    private void CreateSideWallPanel(Transform parent, string id, bool leftWall, float z)
    {
        float x = leftWall ? -3.965f : 3.965f;
        float sign = leftWall ? 1f : -1f;
        string prefix = "PanelMural_" + id;

        CreateGalleryDetailPart(prefix + "_Fondo", parent, new Vector3(x, 2.62f, z), Quaternion.identity, new Vector3(0.026f, 2.62f, 2.45f), plasterPanelMaterial);
        CreateGalleryDetailPart(prefix + "_Inset", parent, new Vector3(x + sign * 0.018f, 2.62f, z), Quaternion.identity, new Vector3(0.024f, 2.16f, 1.96f), plasterInsetMaterial);
        CreateGalleryDetailPart(prefix + "_BordeSup", parent, new Vector3(x + sign * 0.036f, 3.96f, z), Quaternion.identity, new Vector3(0.052f, 0.085f, 2.55f), goldTrimMaterial);
        CreateGalleryDetailPart(prefix + "_BordeInf", parent, new Vector3(x + sign * 0.036f, 1.28f, z), Quaternion.identity, new Vector3(0.052f, 0.085f, 2.55f), goldTrimMaterial);
        CreateGalleryDetailPart(prefix + "_BordeA", parent, new Vector3(x + sign * 0.036f, 2.62f, z - 1.28f), Quaternion.identity, new Vector3(0.052f, 2.62f, 0.075f), goldTrimMaterial);
        CreateGalleryDetailPart(prefix + "_BordeB", parent, new Vector3(x + sign * 0.036f, 2.62f, z + 1.28f), Quaternion.identity, new Vector3(0.052f, 2.62f, 0.075f), goldTrimMaterial);
    }

    private void CreateEndWallPanel(Transform parent, string id, bool frontWall, float x)
    {
        float z = frontWall ? 11.965f : -11.965f;
        float sign = frontWall ? -1f : 1f;
        string prefix = "PanelMural_" + id;

        CreateGalleryDetailPart(prefix + "_Fondo", parent, new Vector3(x, 2.62f, z), Quaternion.identity, new Vector3(2.1f, 2.62f, 0.026f), plasterPanelMaterial);
        CreateGalleryDetailPart(prefix + "_Inset", parent, new Vector3(x, 2.62f, z + sign * 0.018f), Quaternion.identity, new Vector3(1.64f, 2.16f, 0.024f), plasterInsetMaterial);
        CreateGalleryDetailPart(prefix + "_BordeSup", parent, new Vector3(x, 3.96f, z + sign * 0.036f), Quaternion.identity, new Vector3(2.2f, 0.085f, 0.052f), goldTrimMaterial);
        CreateGalleryDetailPart(prefix + "_BordeInf", parent, new Vector3(x, 1.28f, z + sign * 0.036f), Quaternion.identity, new Vector3(2.2f, 0.085f, 0.052f), goldTrimMaterial);
        CreateGalleryDetailPart(prefix + "_BordeA", parent, new Vector3(x - 1.1f, 2.62f, z + sign * 0.036f), Quaternion.identity, new Vector3(0.075f, 2.62f, 0.052f), goldTrimMaterial);
        CreateGalleryDetailPart(prefix + "_BordeB", parent, new Vector3(x + 1.1f, 2.62f, z + sign * 0.036f), Quaternion.identity, new Vector3(0.075f, 2.62f, 0.052f), goldTrimMaterial);
    }

    private void CreateLayeredCornices(Transform parent)
    {
        CreateGalleryDetailPart("Cornisa_Lateral_Izq_CapaMedia", parent, new Vector3(-3.91f, 4.62f, 0f), Quaternion.identity, new Vector3(0.16f, 0.14f, 24f), plasterPanelMaterial);
        CreateGalleryDetailPart("Cornisa_Lateral_Der_CapaMedia", parent, new Vector3(3.91f, 4.62f, 0f), Quaternion.identity, new Vector3(0.16f, 0.14f, 24f), plasterPanelMaterial);
        CreateGalleryDetailPart("Cornisa_Lateral_Izq_CapaProfunda", parent, new Vector3(-3.86f, 4.78f, 0f), Quaternion.identity, new Vector3(0.24f, 0.10f, 24f), goldTrimMaterial);
        CreateGalleryDetailPart("Cornisa_Lateral_Der_CapaProfunda", parent, new Vector3(3.86f, 4.78f, 0f), Quaternion.identity, new Vector3(0.24f, 0.10f, 24f), goldTrimMaterial);
        CreateGalleryDetailPart("Cornisa_Trasera_CapaMedia", parent, new Vector3(0f, 4.62f, -11.91f), Quaternion.identity, new Vector3(8.2f, 0.14f, 0.16f), plasterPanelMaterial);
        CreateGalleryDetailPart("Cornisa_Delantera_CapaMedia", parent, new Vector3(0f, 4.62f, 11.91f), Quaternion.identity, new Vector3(8.2f, 0.14f, 0.16f), plasterPanelMaterial);
        CreateGalleryDetailPart("Cornisa_Trasera_CapaProfunda", parent, new Vector3(0f, 4.78f, -11.86f), Quaternion.identity, new Vector3(8.2f, 0.10f, 0.24f), goldTrimMaterial);
        CreateGalleryDetailPart("Cornisa_Delantera_CapaProfunda", parent, new Vector3(0f, 4.78f, 11.86f), Quaternion.identity, new Vector3(8.2f, 0.10f, 0.24f), goldTrimMaterial);

        for (int i = 0; i < 42; i++)
        {
            float z = -11.5f + i * 0.56f;
            CreateGalleryDetailPart("Denticulo_Izq_" + i, parent, new Vector3(-3.78f, 4.53f, z), Quaternion.identity, new Vector3(0.12f, 0.12f, 0.16f), bronzeMaterial);
            CreateGalleryDetailPart("Denticulo_Der_" + i, parent, new Vector3(3.78f, 4.53f, z), Quaternion.identity, new Vector3(0.12f, 0.12f, 0.16f), bronzeMaterial);
        }
    }

    private void CreateCeilingCoffers(Transform parent)
    {
        for (int i = 0; i <= 10; i++)
        {
            float z = -10.5f + i * 2.1f;
            CreateGalleryDetailPart("Viga_Caseton_Central_" + i, parent, new Vector3(0f, 5.32f, z), Quaternion.identity, new Vector3(3.7f, 0.085f, 0.085f), railMetalMaterial);
            CreateGalleryDetailPart("Nervio_Boveda_Izq_" + i, parent, new Vector3(-2.58f, 5.03f, z), Quaternion.Euler(0f, 0f, 22f), new Vector3(2.1f, 0.055f, 0.07f), goldTrimMaterial);
            CreateGalleryDetailPart("Nervio_Boveda_Der_" + i, parent, new Vector3(2.58f, 5.03f, z), Quaternion.Euler(0f, 0f, -22f), new Vector3(2.1f, 0.055f, 0.07f), goldTrimMaterial);
        }

        for (int i = 0; i <= 4; i++)
        {
            float x = -1.2f + i * 0.6f;
            CreateGalleryDetailPart("Claraboya_Perfil_Long_" + i, parent, new Vector3(x, 5.54f, 0f), Quaternion.identity, new Vector3(0.035f, 0.055f, 23.2f), railMetalMaterial);
        }

        for (int i = 0; i <= 14; i++)
        {
            float z = -11.2f + i * 1.6f;
            CreateGalleryDetailPart("Claraboya_Perfil_Corto_" + i, parent, new Vector3(0f, 5.56f, z), Quaternion.identity, new Vector3(3.15f, 0.055f, 0.035f), railMetalMaterial);
        }
    }

    private void CreateLowMuseumRailings(Transform parent)
    {
        for (int side = 0; side < 2; side++)
        {
            float x = side == 0 ? -3.1f : 3.1f;
            string prefix = side == 0 ? "Izq" : "Der";
            CreateGalleryDetailPart("Baranda_" + prefix + "_Pasamanos", parent, new Vector3(x, 0.68f, 0f), Quaternion.identity, new Vector3(0.07f, 0.07f, 18.6f), railMetalMaterial);

            for (int i = 0; i < 10; i++)
            {
                float z = -9f + i * 2f;
                CreateGalleryPrimitive(PrimitiveType.Cylinder, "Baranda_" + prefix + "_Poste_" + i, parent, new Vector3(x, 0.36f, z), Quaternion.identity, new Vector3(0.055f, 0.36f, 0.055f), railMetalMaterial);
            }
        }
    }

    private void CreateDecorativeWallSconces(Transform parent)
    {
        float[] zValues = { -8f, 0f, 8f };
        for (int i = 0; i < zValues.Length; i++)
        {
            CreateSingleSconce(parent, "Izq_" + i, new Vector3(-3.74f, 3.55f, zValues[i]), true);
            CreateSingleSconce(parent, "Der_" + i, new Vector3(3.74f, 3.55f, zValues[i]), false);
        }
    }

    private void CreateSingleSconce(Transform parent, string id, Vector3 localPosition, bool leftWall)
    {
        float sign = leftWall ? 1f : -1f;
        CreateGalleryDetailPart("Aplique_" + id + "_Base", parent, localPosition, Quaternion.identity, new Vector3(0.08f, 0.30f, 0.24f), bronzeMaterial);
        CreateGalleryDetailPart("Aplique_" + id + "_Brazo", parent, localPosition + new Vector3(sign * 0.15f, -0.08f, 0f), Quaternion.identity, new Vector3(0.22f, 0.045f, 0.045f), goldTrimMaterial);
        CreateGalleryPrimitive(PrimitiveType.Sphere, "Aplique_" + id + "_Luz", parent, localPosition + new Vector3(sign * 0.28f, -0.08f, 0f), Quaternion.identity, new Vector3(0.18f, 0.18f, 0.18f), lightStripMaterial);

        GameObject lightObject = new GameObject("Luz_Aplique_" + id);
        lightObject.transform.SetParent(parent, false);
        lightObject.transform.localPosition = localPosition + new Vector3(sign * 0.33f, -0.08f, 0f);

        Light light = lightObject.AddComponent<Light>();
        light.type = LightType.Point;
        light.color = Hex("FFDCA0");
        light.intensity = 0.45f;
        light.range = 3.6f;
        light.shadows = LightShadows.None;
    }

    private Transform EnsureRuntimeFolder(Transform parent, string folderName)
    {
        if (parent == null)
        {
            return null;
        }

        Transform existing = parent.Find(folderName);
        if (existing != null)
        {
            return existing;
        }

        GameObject folder = new GameObject(folderName);
        folder.transform.SetParent(parent, false);
        folder.transform.localPosition = Vector3.zero;
        folder.transform.localRotation = Quaternion.identity;
        folder.transform.localScale = Vector3.one;
        return folder.transform;
    }

    private Transform EnsureGalleryFolder(string folderName)
    {
        GameObject gallery = FindObject("Galeria_HWY");
        return gallery != null ? EnsureRuntimeFolder(gallery.transform, folderName) : null;
    }

    private GameObject CreateGalleryDetailPart(string name, Transform parent, Vector3 localPosition, Quaternion localRotation, Vector3 localScale, Material material, bool collidable = true)
    {
        GameObject part = CreateProceduralPart(name, parent, localPosition, localScale, material);
        part.transform.localRotation = localRotation;

        Collider collider = part.GetComponent<Collider>();
        if (!collidable && collider != null)
        {
            Destroy(collider);
        }
        else if (collidable)
        {
            EnsureSolidCollider(part);
        }

        return part;
    }

    private GameObject CreateGalleryPrimitive(PrimitiveType primitive, string name, Transform parent, Vector3 localPosition, Quaternion localRotation, Vector3 localScale, Material material)
    {
        GameObject part = GameObject.CreatePrimitive(primitive);
        part.name = name;
        part.transform.SetParent(parent, false);
        part.transform.localPosition = localPosition;
        part.transform.localRotation = localRotation;
        part.transform.localScale = localScale;
        part.GetComponent<Renderer>().sharedMaterial = material;

        EnsureSolidCollider(part);

        return part;
    }

    private GameObject CreateProceduralPart(string name, Transform parent, Vector3 localPosition, Vector3 localScale, Material material)
    {
        GameObject part = GameObject.CreatePrimitive(PrimitiveType.Cube);
        part.name = name;
        part.transform.SetParent(parent, false);
        part.transform.localPosition = localPosition;
        part.transform.localRotation = Quaternion.identity;
        part.transform.localScale = localScale;
        part.GetComponent<Renderer>().sharedMaterial = material;
        return part;
    }

    private void CreatePilaster(Transform parent, Vector3 pos, bool leftWall)
    {
        float xOffset = leftWall ? 0.03f : -0.03f;
        float sign = leftWall ? 1f : -1f;
        string id = (leftWall ? "Izq_" : "Der_") + Mathf.RoundToInt((pos.z + 12f) * 10f);

        CreateProceduralPart("Pilastra_" + id + "_Fuste", parent, pos, new Vector3(0.08f, 4.0f, 0.34f), nobleWoodMaterial);
        CreateProceduralPart("Pilastra_" + id + "_BaseInferior", parent, new Vector3(pos.x + xOffset, 0.16f, pos.z), new Vector3(0.18f, 0.24f, 0.48f), bronzeMaterial);
        CreateProceduralPart("Pilastra_" + id + "_BaseSuperior", parent, new Vector3(pos.x + xOffset, 0.38f, pos.z), new Vector3(0.14f, 0.14f, 0.42f), goldTrimMaterial);
        CreateProceduralPart("Pilastra_" + id + "_Capitel", parent, new Vector3(pos.x + xOffset, 4.78f, pos.z), new Vector3(0.18f, 0.18f, 0.50f), goldTrimMaterial);
        CreateProceduralPart("Pilastra_" + id + "_Tapa", parent, new Vector3(pos.x + xOffset, 5.02f, pos.z), new Vector3(0.22f, 0.12f, 0.58f), bronzeMaterial);

        for (int i = 0; i < 3; i++)
        {
            float zOffset = -0.12f + i * 0.12f;
            CreateGalleryDetailPart("Pilastra_" + id + "_Canal_" + i, parent, new Vector3(pos.x + sign * 0.048f, 2.55f, pos.z + zOffset), Quaternion.identity, new Vector3(0.026f, 3.34f, 0.026f), goldTrimMaterial);
        }
    }

    private void CreateBench(Transform parent, Vector3 pos)
    {
        GameObject bench = new GameObject("Banco_Clasico");
        bench.transform.SetParent(parent, false);
        bench.transform.localPosition = pos;

        // Asiento
        CreateProceduralPart("Asiento_Madera", bench.transform, new Vector3(0f, 0.45f, 0f), new Vector3(1.1f, 0.08f, 2.2f), nobleWoodMaterial);
        // Cojín de cuero
        CreateProceduralPart("Cojin_Cuero", bench.transform, new Vector3(0f, 0.52f, 0f), new Vector3(0.95f, 0.08f, 2.0f), darkLeatherMaterial);
        CreateGalleryDetailPart("Costura_Cuero_Central", bench.transform, new Vector3(0f, 0.57f, 0f), Quaternion.identity, new Vector3(0.98f, 0.012f, 0.025f), bronzeMaterial);
        CreateGalleryDetailPart("Costura_Cuero_Lateral_A", bench.transform, new Vector3(0f, 0.575f, -0.72f), Quaternion.identity, new Vector3(0.98f, 0.012f, 0.018f), bronzeMaterial);
        CreateGalleryDetailPart("Costura_Cuero_Lateral_B", bench.transform, new Vector3(0f, 0.575f, 0.72f), Quaternion.identity, new Vector3(0.98f, 0.012f, 0.018f), bronzeMaterial);
        // Patas
        CreateProceduralPart("Pata_FL", bench.transform, new Vector3(-0.45f, 0.22f, -0.9f), new Vector3(0.1f, 0.44f, 0.1f), nobleWoodMaterial);
        CreateProceduralPart("Pata_FR", bench.transform, new Vector3(0.45f, 0.22f, -0.9f), new Vector3(0.1f, 0.44f, 0.1f), nobleWoodMaterial);
        CreateProceduralPart("Pata_BL", bench.transform, new Vector3(-0.45f, 0.22f, 0.9f), new Vector3(0.1f, 0.44f, 0.1f), nobleWoodMaterial);
        CreateProceduralPart("Pata_BR", bench.transform, new Vector3(0.45f, 0.22f, 0.9f), new Vector3(0.1f, 0.44f, 0.1f), nobleWoodMaterial);
        // Travesaño
        CreateProceduralPart("Soporte_Patas", bench.transform, new Vector3(0f, 0.12f, 0f), new Vector3(0.08f, 0.08f, 1.8f), nobleWoodMaterial);
    }

    private void HideOldRoom()
    {
        string[] roomParts = { "Piso", "Techo", "Pared1", "Pared2", "Pared3", "Pared4" };
        foreach (string part in roomParts)
        {
            GameObject obj = FindObject(part);
            if (obj == null) continue;

            Renderer r = obj.GetComponent<Renderer>();
            if (r != null) r.enabled = false;

            Collider c = obj.GetComponent<Collider>();
            if (c != null) c.enabled = false;
        }

        string[] hidePatterns = { "Lampara_", "Bombilla_", "Cable_", "Soporte_", "Pantalla_", "Lamparas_" };
        foreach (string prefix in hidePatterns)
        {
            foreach (GameObject obj in FindObjectsStartingWith(prefix))
            {
                Renderer r = obj.GetComponent<Renderer>();
                if (r != null) r.enabled = false;
            }
        }
    }

    private void RepositionPlayer()
    {
        GameObject player = FindObject("Player");
        if (player == null) return;

        CharacterController cc = player.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;

        float floorY = galleryBounds.min.y + 0.08f;
        float paintingCenterY = galleryBounds.min.y + galleryBounds.size.y * 0.42f;
        player.transform.position = new Vector3(
            galleryBounds.center.x,
            floorY,
            galleryBounds.center.z
        );

        PlayerController playerController = player.GetComponent<PlayerController>();
        if (playerController != null)
        {
            playerController.lockPlayerHeight = true;
            playerController.controllerHeight = 1.9f;
            playerController.controllerRadius = 0.32f;
            playerController.maxStepHeight = 0.03f;
            playerController.fixedCameraHeight = Mathf.Max(1.75f, paintingCenterY - floorY);
            playerController.SetFixedWorldY(floorY);
        }

        if (cc != null) cc.enabled = true;
    }

    // ═══════════════════════════════════════════════════════════════════
    //  EXHIBIT REPOSITIONING
    // ═══════════════════════════════════════════════════════════════════

    private void RepositionExhibitsInGallery()
    {
        Bounds b = galleryBounds;

        float paintingY = b.min.y + b.size.y * 0.42f;
        float wallInset = 0.18f;

        bool corridorAlongX = b.size.x >= b.size.z;

        string[] wallA = { "AscensorArtilleria", "PlazaSotomayor", "PuertoValparaiso" };
        string[] wallB = { "CerroAlegre", "StreetArt", "LaSebastiana" };

        for (int i = 0; i < 3; i++)
        {
            float bayCenter = GetSideWallBayCenter(SideWallExhibitBays[i]);

            Vector3 posA, posB;
            Quaternion rotA, rotB;

            if (corridorAlongX)
            {
                float xPos = b.center.x + bayCenter;
                posA = new Vector3(xPos, paintingY, b.min.z + wallInset);
                rotA = Quaternion.Euler(0f, 180f, 0f);
                posB = new Vector3(xPos, paintingY, b.max.z - wallInset);
                rotB = Quaternion.Euler(0f, 0f, 0f);
            }
            else
            {
                float zPos = b.center.z + bayCenter;
                posA = new Vector3(b.min.x + wallInset, paintingY, zPos);
                rotA = Quaternion.Euler(0f, -90f, 0f);
                posB = new Vector3(b.max.x - wallInset, paintingY, zPos);
                rotB = Quaternion.Euler(0f, 90f, 0f);
            }

            MoveExhibitToWall(wallA[i], posA, rotA);
            MoveExhibitToWall(wallB[i], posB, rotB);
        }
    }

    private static float GetSideWallBayCenter(int bayIndex)
    {
        return (SideWallPilasterZ[bayIndex] + SideWallPilasterZ[bayIndex + 1]) * 0.5f;
    }

    private void MoveExhibitToWall(string exhibitId, Vector3 wallPos, Quaternion wallRot)
    {
        Transform exhibitsFolder = EnsureGalleryFolder("03_Exhibiciones");
        Transform exhibitFolder = exhibitsFolder != null ? EnsureRuntimeFolder(exhibitsFolder, exhibitId) : null;

        GameObject marco = FindObject("Marco_" + exhibitId);
        if (marco != null)
        {
            marco.transform.position = wallPos;
            marco.transform.rotation = wallRot;
            if (exhibitFolder != null)
            {
                marco.transform.SetParent(exhibitFolder, true);
            }
        }

        GameObject pedestal = FindObject("Pedestal_" + exhibitId);
        if (pedestal != null)
        {
            Vector3 inFront = wallRot * new Vector3(0f, 0f, 1f);
            pedestal.transform.position = new Vector3(
                wallPos.x - inFront.x * 1.2f,
                galleryBounds.min.y,
                wallPos.z - inFront.z * 1.2f
            );
            pedestal.transform.rotation = wallRot;
            if (exhibitFolder != null)
            {
                pedestal.transform.SetParent(exhibitFolder, true);
            }

            Renderer pr = pedestal.GetComponent<Renderer>();
            if (pr != null) pr.enabled = false;

            Collider pc = pedestal.GetComponent<Collider>();
            if (pc != null) pc.enabled = false;
        }

        GameObject obj = FindObject("Obj_" + exhibitId);
        if (obj != null)
        {
            obj.transform.SetParent(null, false);
            obj.SetActive(true);

            obj.transform.position = wallPos;
            obj.transform.rotation = wallRot;
            obj.transform.localScale = new Vector3(1.8f, 1.4f, 0.4f);
            if (exhibitFolder != null)
            {
                obj.transform.SetParent(exhibitFolder, true);
            }

            Renderer objR = obj.GetComponent<Renderer>();
            if (objR != null) objR.enabled = false;
        }
    }

    // ═══════════════════════════════════════════════════════════════════
    //  GALLERY LIGHTING
    // ═══════════════════════════════════════════════════════════════════

    private void CreateQuizPainting()
    {
        GameObject gallery = FindObject("Galeria_HWY");
        GameObject painting = FindObject(QuizPaintingTitle);

        if (painting == null)
        {
            painting = new GameObject(QuizPaintingTitle);
            if (gallery != null)
            {
                Transform interactivesFolder = EnsureRuntimeFolder(gallery.transform, "04_Interactivos");
                painting.transform.SetParent(interactivesFolder, true);
            }
        }
        else if (gallery != null)
        {
            Transform interactivesFolder = EnsureRuntimeFolder(gallery.transform, "04_Interactivos");
            painting.transform.SetParent(interactivesFolder, true);
        }

        QuizPaintingInteractivo marker = painting.GetComponent<QuizPaintingInteractivo>();
        if (marker == null)
        {
            marker = painting.AddComponent<QuizPaintingInteractivo>();
        }
        marker.titulo = QuizPaintingTitle;

        PositionQuizPainting(painting.transform);

        EnsureQuizPaintingPart(painting.transform, "Fondo", Vector3.zero, new Vector3(2.58f, 1.78f, 0.05f), plasterPanelMaterial);
        EnsureQuizPaintingPart(painting.transform, "LienzoInteractivo", new Vector3(0f, 0f, -0.06f), new Vector3(2.16f, 1.34f, 0.035f), antiquePaperMaterial);
        EnsureQuizPaintingPart(painting.transform, "BordeSuperior", new Vector3(0f, 0.96f, -0.03f), new Vector3(2.78f, 0.14f, 0.12f), nobleWoodMaterial);
        EnsureQuizPaintingPart(painting.transform, "BordeInferior", new Vector3(0f, -0.96f, -0.03f), new Vector3(2.78f, 0.14f, 0.12f), nobleWoodMaterial);
        EnsureQuizPaintingPart(painting.transform, "BordeIzquierdo", new Vector3(-1.39f, 0f, -0.03f), new Vector3(0.14f, 1.84f, 0.12f), nobleWoodMaterial);
        EnsureQuizPaintingPart(painting.transform, "BordeDerecho", new Vector3(1.39f, 0f, -0.03f), new Vector3(0.14f, 1.84f, 0.12f), nobleWoodMaterial);
        EnsureQuizPaintingPart(painting.transform, "FileteSuperior", new Vector3(0f, 0.75f, -0.11f), new Vector3(2.12f, 0.04f, 0.04f), goldTrimMaterial);
        EnsureQuizPaintingPart(painting.transform, "FileteInferior", new Vector3(0f, -0.75f, -0.11f), new Vector3(2.12f, 0.04f, 0.04f), goldTrimMaterial);
        EnsureQuizPaintingPart(painting.transform, "FileteIzquierdo", new Vector3(-1.08f, 0f, -0.11f), new Vector3(0.04f, 1.42f, 0.04f), goldTrimMaterial);
        EnsureQuizPaintingPart(painting.transform, "FileteDerecho", new Vector3(1.08f, 0f, -0.11f), new Vector3(0.04f, 1.42f, 0.04f), goldTrimMaterial);

        RemoveQuizPaintingElement(painting.transform, "PlacaNombre");
        RemoveQuizPaintingElement(painting.transform, "BordePlacaNombre");
        RemoveQuizPaintingElement(painting.transform, "TextoPlacaQuizCultural");

        EnsureQuizPaintingText(painting.transform, "TextoTituloQuizCultural", QuizPaintingTitle, new Vector3(0f, 0.34f, -0.14f), new Vector2(27f, 7f), 12.0f, FontStyles.Bold, Hex("2B170D"));
        EnsureQuizPaintingText(painting.transform, "TextoSubtituloQuizCultural", "Pon a prueba tu memoria porte\u00F1a", new Vector3(0f, -0.16f, -0.14f), new Vector2(26f, 5f), 7.5f, FontStyles.Italic, Hex("5A351D"));

        PositionQuizPaintingLight(painting.transform);
    }

    private void PositionQuizPainting(Transform painting)
    {
        Bounds b = galleryBounds;
        float paintingY = b.min.y + b.size.y * 0.44f;
        float wallInset = 0.22f;
        bool corridorAlongX = b.size.x >= b.size.z;

        if (corridorAlongX)
        {
            painting.position = new Vector3(b.max.x - wallInset, paintingY, b.center.z);
            painting.rotation = Quaternion.Euler(0f, 90f, 0f);
        }
        else
        {
            painting.position = new Vector3(b.center.x, paintingY, b.max.z - wallInset);
            painting.rotation = Quaternion.identity;
        }
    }

    private void PositionQuizPaintingLight(Transform painting)
    {
        GameObject lightObject = FindObject("Spotlight_QuizCultural");
        if (lightObject == null)
        {
            lightObject = new GameObject("Spotlight_QuizCultural");
        }

        Transform lightingFolder = EnsureGalleryFolder("05_Iluminacion");
        if (lightingFolder != null)
        {
            lightObject.transform.SetParent(lightingFolder, true);
        }

        lightObject.transform.position = painting.position + Vector3.up * 1.9f - painting.forward * 1.05f;
        lightObject.transform.LookAt(painting.position);

        Light spot = lightObject.GetComponent<Light>();
        if (spot == null)
        {
            spot = lightObject.AddComponent<Light>();
        }

        spot.type = LightType.Spot;
        spot.color = Hex("FFF0C8");
        spot.intensity = 3.0f;
        spot.range = 5.5f;
        spot.spotAngle = 48f;
        spot.innerSpotAngle = 30f;
        spot.shadows = LightShadows.Soft;
        spot.shadowStrength = 0.38f;
    }

    private void EnsureQuizPaintingPart(Transform parent, string name, Vector3 localPosition, Vector3 localScale, Material material)
    {
        Transform existing = parent.Find(name);
        GameObject part = existing != null ? existing.gameObject : GameObject.CreatePrimitive(PrimitiveType.Cube);
        part.name = name;
        part.transform.SetParent(parent, false);
        part.transform.localPosition = localPosition;
        part.transform.localRotation = Quaternion.identity;
        part.transform.localScale = localScale;

        Renderer renderer = part.GetComponent<Renderer>();
        if (renderer != null && material != null)
        {
            renderer.sharedMaterial = material;
        }

        EnsureSolidCollider(part);
    }

    private void RemoveQuizPaintingElement(Transform parent, string elementName)
    {
        Transform existing = parent.Find(elementName);
        if (existing != null)
        {
            Destroy(existing.gameObject);
        }
    }

    private void EnsureQuizPaintingText(Transform parent, string name, string value, Vector3 localPosition, Vector2 size, float fontSize, FontStyles style, Color color)
    {
        Transform existing = parent.Find(name);
        GameObject textObject = existing != null ? existing.gameObject : new GameObject(name, typeof(TextMeshPro));
        textObject.transform.SetParent(parent, false);
        textObject.transform.localPosition = localPosition;
        textObject.transform.localRotation = Quaternion.identity;
        textObject.transform.localScale = Vector3.one * 0.085f;

        TextMeshPro text = textObject.GetComponent<TextMeshPro>();
        ApplyAntiqueFont(text);
        text.text = value;
        text.color = color;
        text.fontSize = fontSize;
        text.fontStyle = style;
        text.alignment = TextAlignmentOptions.Center;
        text.textWrappingMode = TextWrappingModes.Normal;
        text.overflowMode = TextOverflowModes.Ellipsis;
        text.enableAutoSizing = true;
        text.fontSizeMin = fontSize * 0.62f;
        text.fontSizeMax = fontSize;
        text.rectTransform.sizeDelta = size;

        Renderer renderer = text.GetComponent<Renderer>();
        if (renderer != null)
        {
            renderer.sortingOrder = 30;
        }
    }

    private void ApplyGalleryLighting()
    {
        QualitySettings.pixelLightCount = 32;

        Camera mainCam = Camera.main;
        if (mainCam != null)
        {
            mainCam.backgroundColor = Hex("1A1510");
        }

        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.30f, 0.27f, 0.22f);
        RenderSettings.ambientEquatorColor = new Color(0.24f, 0.21f, 0.17f);
        RenderSettings.ambientGroundColor = new Color(0.16f, 0.14f, 0.10f);
        RenderSettings.reflectionIntensity = 0.12f;

        Light directional = FindObject("Luz_Direccional")?.GetComponent<Light>() ?? FindObject("Directional Light")?.GetComponent<Light>();
        if (directional != null)
        {
            directional.color = new Color(1f, 0.94f, 0.82f);
            directional.intensity = 0.22f;
            directional.shadows = LightShadows.Soft;
            directional.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
        }

        foreach (GameObject lampObj in FindObjectsStartingWith("Luz_Lampara_"))
        {
            Light lamp = lampObj.GetComponent<Light>();
            if (lamp != null) lamp.enabled = false;
        }

        CreatePaintingSpotlights();
        CreateCeilingGuides();
        CreateCoveGlowLights();
    }

    private void CreatePaintingSpotlights()
    {
        if (FindObject("Spotlight_AscensorArtilleria") != null) return;

        string[] exhibits = { "AscensorArtilleria", "PlazaSotomayor", "PuertoValparaiso",
                              "CerroAlegre", "StreetArt", "LaSebastiana" };
        Transform lightingFolder = EnsureGalleryFolder("05_Iluminacion");

        foreach (string id in exhibits)
        {
            GameObject marco = FindObject("Marco_" + id);
            if (marco == null) continue;

            Vector3 intoRoom = -marco.transform.forward;
            Vector3 spotPos = marco.transform.position + Vector3.up * 2.2f + intoRoom * 0.9f;

            GameObject spotObj = new GameObject("Spotlight_" + id);
            if (lightingFolder != null)
            {
                spotObj.transform.SetParent(lightingFolder, true);
            }
            spotObj.transform.position = spotPos;
            spotObj.transform.LookAt(marco.transform.position);

            Light spot = spotObj.AddComponent<Light>();
            spot.type = LightType.Spot;
            spot.color = Hex("FFF5D6");
            spot.intensity = 3.2f;
            spot.range = 6f;
            spot.spotAngle = 48f;
            spot.innerSpotAngle = 32f;
            spot.shadows = LightShadows.Soft;
            spot.shadowStrength = 0.45f;
        }
    }

    private void CreateCoveGlowLights()
    {
        if (FindObject("LuzIndirecta_Cornisa_Izq") != null)
        {
            return;
        }

        Bounds b = galleryBounds;
        Vector3[] positions =
        {
            new Vector3(b.min.x + 0.55f, b.max.y - 0.78f, b.center.z),
            new Vector3(b.max.x - 0.55f, b.max.y - 0.78f, b.center.z),
            new Vector3(b.center.x, b.max.y - 0.72f, b.min.z + 0.8f),
            new Vector3(b.center.x, b.max.y - 0.72f, b.max.z - 0.8f)
        };

        string[] names =
        {
            "LuzIndirecta_Cornisa_Izq",
            "LuzIndirecta_Cornisa_Der",
            "LuzIndirecta_Cornisa_Trasera",
            "LuzIndirecta_Cornisa_Delantera"
        };
        Transform lightingFolder = EnsureGalleryFolder("05_Iluminacion");

        for (int i = 0; i < positions.Length; i++)
        {
            GameObject lightObject = new GameObject(names[i]);
            if (lightingFolder != null)
            {
                lightObject.transform.SetParent(lightingFolder, true);
            }
            lightObject.transform.position = positions[i];

            Light light = lightObject.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = Hex("FFD9A0");
            light.intensity = 0.42f;
            light.range = 7.5f;
            light.shadows = LightShadows.None;
        }
    }

    private void CreateCeilingGuides()
    {
        if (FindObject("GuiaTecho_A") != null) return;

        Bounds b = galleryBounds;
        bool corridorAlongX = b.size.x >= b.size.z;

        float ceilingY = b.max.y - 0.12f;
        float stripOffset = (corridorAlongX ? b.size.z : b.size.x) * 0.28f;
        Transform lightingFolder = EnsureGalleryFolder("05_Iluminacion");

        for (int side = 0; side < 2; side++)
        {
            string stripName = side == 0 ? "GuiaTecho_A" : "GuiaTecho_B";
            float offset = side == 0 ? -stripOffset : stripOffset;

            Vector3 stripPos;
            Vector3 stripScale;

            if (corridorAlongX)
            {
                stripPos = new Vector3(b.center.x, ceilingY, b.center.z + offset);
                stripScale = new Vector3(b.size.x * 0.82f, 0.035f, 0.035f);
            }
            else
            {
                stripPos = new Vector3(b.center.x + offset, ceilingY, b.center.z);
                stripScale = new Vector3(0.035f, 0.035f, b.size.z * 0.82f);
            }

            CreateTrim(stripName, lightingFolder, stripPos, stripScale, lightStripMaterial);
        }

        for (int i = 0; i < 3; i++)
        {
            float lerpT = 0.25f + 0.25f * i;

            Vector3 lightPos;
            if (corridorAlongX)
            {
                lightPos = new Vector3(Mathf.Lerp(b.min.x, b.max.x, lerpT), ceilingY - 0.5f, b.center.z);
            }
            else
            {
                lightPos = new Vector3(b.center.x, ceilingY - 0.5f, Mathf.Lerp(b.min.z, b.max.z, lerpT));
            }

            GameObject pointObj = new GameObject("LuzAmbienteGaleria_" + i);
            if (lightingFolder != null)
            {
                pointObj.transform.SetParent(lightingFolder, true);
            }
            pointObj.transform.position = lightPos;

            Light pLight = pointObj.AddComponent<Light>();
            pLight.type = LightType.Point;
            pLight.color = Hex("FFF5D6");
            pLight.intensity = 0.55f;
            pLight.range = b.size.y * 2.2f;
            pLight.shadows = LightShadows.None;
        }
    }

    // ═══════════════════════════════════════════════════════════════════
    //  ENHANCED FRAMES
    // ═══════════════════════════════════════════════════════════════════

    private void ApplyEnhancedFrames()
    {
        string[] exhibits = { "AscensorArtilleria", "PlazaSotomayor", "PuertoValparaiso",
                              "CerroAlegre", "StreetArt", "LaSebastiana" };

        foreach (string id in exhibits)
        {
            AssignMaterial("MarcoSuperior_" + id, nobleWoodMaterial);
            AssignMaterial("MarcoInferior_" + id, nobleWoodMaterial);
            AssignMaterial("MarcoIzquierdo_" + id, nobleWoodMaterial);
            AssignMaterial("MarcoDerecho_" + id, nobleWoodMaterial);
            AssignMaterial("Acento_" + id, bronzeMaterial);
            AssignMaterial("Respaldo_" + id, wallMaterial);

            EnlargeExistingFrameBars(id);
            AddFrameCorners("Marco_" + id);
            AddDeepFrameRelief("Marco_" + id);
        }
    }

    private void EnlargeExistingFrameBars(string id)
    {
        ScaleFrameBar("MarcoSuperior_" + id, new Vector3(1.22f, 1.18f, 1.10f));
        ScaleFrameBar("MarcoInferior_" + id, new Vector3(1.22f, 1.18f, 1.10f));
        ScaleFrameBar("MarcoIzquierdo_" + id, new Vector3(1.18f, 1.22f, 1.10f));
        ScaleFrameBar("MarcoDerecho_" + id, new Vector3(1.18f, 1.22f, 1.10f));
    }

    private void ScaleFrameBar(string objectName, Vector3 multiplier)
    {
        GameObject bar = FindObject(objectName);
        if (bar == null || bar.transform.Find("EscalaMarcoAplicada") != null)
        {
            return;
        }

        GameObject marker = new GameObject("EscalaMarcoAplicada");
        marker.transform.SetParent(bar.transform, false);
        marker.hideFlags = HideFlags.HideInHierarchy;

        Vector3 scale = bar.transform.localScale;
        bar.transform.localScale = new Vector3(scale.x * multiplier.x, scale.y * multiplier.y, scale.z * multiplier.z);
    }

    private void AddFrameCorners(string marcoName)
    {
        GameObject marco = FindObject(marcoName);
        if (marco == null || marco.transform.Find("EsquinaDorada_TL") != null) return;

        Transform parent = marco.transform;

        float w = 0.92f;
        float h = 0.69f;

        Vector3[] offsets =
        {
            new Vector3(-w, h, -0.06f),
            new Vector3(w, h, -0.06f),
            new Vector3(-w, -h, -0.06f),
            new Vector3(w, -h, -0.06f)
        };

        string[] cornerNames = { "TL", "TR", "BL", "BR" };

        for (int i = 0; i < 4; i++)
        {
            GameObject corner = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            corner.name = "EsquinaDorada_" + cornerNames[i];
            corner.transform.SetParent(parent, false);
            corner.transform.localPosition = offsets[i];
            corner.transform.localScale = Vector3.one * 0.085f;
            corner.GetComponent<Renderer>().sharedMaterial = bronzeMaterial;

            EnsureSolidCollider(corner);
        }
    }

    private void AddDeepFrameRelief(string marcoName)
    {
        GameObject marco = FindObject(marcoName);
        if (marco == null)
        {
            return;
        }

        Transform existingRoot = marco.transform.Find("MarcoPatrimonial_RelieveRoot");
        GameObject root = existingRoot != null ? existingRoot.gameObject : new GameObject("MarcoPatrimonial_RelieveRoot");
        if (existingRoot == null)
        {
            root.transform.SetParent(marco.transform, false);
        }

        root.transform.localPosition = Vector3.zero;
        root.transform.localRotation = Quaternion.identity;
        root.transform.localScale = Vector3.one;

        Transform parent = root.transform;
        EnsureFrameReliefPart(parent, "Sombra_Profundidad", new Vector3(0f, 0f, 0.045f), new Vector3(2.18f, 1.68f, 0.045f), trimMaterial);
        EnsureFrameReliefPart(parent, "Moldura_Exterior_Superior", new Vector3(0f, 0.86f, -0.075f), new Vector3(2.18f, 0.17f, 0.15f), goldTrimMaterial);
        EnsureFrameReliefPart(parent, "Moldura_Exterior_Inferior", new Vector3(0f, -0.86f, -0.075f), new Vector3(2.18f, 0.17f, 0.15f), goldTrimMaterial);
        EnsureFrameReliefPart(parent, "Moldura_Exterior_Izquierda", new Vector3(-1.09f, 0f, -0.075f), new Vector3(0.17f, 1.68f, 0.15f), goldTrimMaterial);
        EnsureFrameReliefPart(parent, "Moldura_Exterior_Derecha", new Vector3(1.09f, 0f, -0.075f), new Vector3(0.17f, 1.68f, 0.15f), goldTrimMaterial);
        EnsureFrameReliefPart(parent, "Moldura_Interior_Superior", new Vector3(0f, 0.66f, -0.13f), new Vector3(1.66f, 0.065f, 0.08f), bronzeMaterial);
        EnsureFrameReliefPart(parent, "Moldura_Interior_Inferior", new Vector3(0f, -0.66f, -0.13f), new Vector3(1.66f, 0.065f, 0.08f), bronzeMaterial);
        EnsureFrameReliefPart(parent, "Moldura_Interior_Izquierda", new Vector3(-0.86f, 0f, -0.13f), new Vector3(0.065f, 1.22f, 0.08f), bronzeMaterial);
        EnsureFrameReliefPart(parent, "Moldura_Interior_Derecha", new Vector3(0.86f, 0f, -0.13f), new Vector3(0.065f, 1.22f, 0.08f), bronzeMaterial);

        Vector3[] cornerPositions =
        {
            new Vector3(-1.09f, 0.86f, -0.16f),
            new Vector3(1.09f, 0.86f, -0.16f),
            new Vector3(-1.09f, -0.86f, -0.16f),
            new Vector3(1.09f, -0.86f, -0.16f)
        };

        for (int i = 0; i < cornerPositions.Length; i++)
        {
            Transform existingOrnament = parent.Find("Ornamento_Esquina_" + i);
            GameObject ornament = existingOrnament != null ? existingOrnament.gameObject : GameObject.CreatePrimitive(PrimitiveType.Sphere);
            ornament.name = "Ornamento_Esquina_" + i;
            ornament.transform.SetParent(parent, false);
            ornament.transform.localPosition = cornerPositions[i];
            ornament.transform.localScale = new Vector3(0.16f, 0.16f, 0.052f);
            ornament.GetComponent<Renderer>().sharedMaterial = bronzeMaterial;

            EnsureSolidCollider(ornament);
        }
    }

    private void EnsureFrameReliefPart(Transform parent, string name, Vector3 localPosition, Vector3 localScale, Material material)
    {
        Transform existingPart = parent.Find(name);
        if (existingPart == null)
        {
            CreatePlaquePart(name, parent, localPosition, localScale, material);
            return;
        }

        existingPart.localPosition = localPosition;
        existingPart.localRotation = Quaternion.identity;
        existingPart.localScale = localScale;

        Renderer renderer = existingPart.GetComponent<Renderer>();
        if (renderer != null)
        {
            renderer.sharedMaterial = material;
        }

        EnsureSolidCollider(existingPart.gameObject);
    }

    // ═══════════════════════════════════════════════════════════════════
    //  CLASSICAL PEDESTALS
    // ═══════════════════════════════════════════════════════════════════

    private void CreateClassicalPedestals()
    {
        if (FindObject("PedestalClasico_Centro") != null) return;

        Bounds b = galleryBounds;
        bool corridorAlongX = b.size.x >= b.size.z;

        string[] names = { "Izquierdo", "Centro", "Derecho" };
        float[] ts = { 0.28f, 0.50f, 0.72f };

        for (int i = 0; i < 3; i++)
        {
            Vector3 pos;
            if (corridorAlongX)
            {
                pos = new Vector3(Mathf.Lerp(b.min.x, b.max.x, ts[i]), b.min.y, b.center.z);
            }
            else
            {
                pos = new Vector3(b.center.x, b.min.y, Mathf.Lerp(b.min.z, b.max.z, ts[i]));
            }

            CreateSinglePedestal("PedestalClasico_" + names[i], pos);
        }
    }

    private void CreateSinglePedestal(string name, Vector3 position)
    {
        GameObject root = new GameObject(name);
        root.transform.position = position;

        CreatePlaquePart("Base_" + name, root.transform,
            new Vector3(0f, 0.08f, 0f), new Vector3(0.85f, 0.16f, 0.55f), pedestalMaterial);

        CreatePlaquePart("MolduraBase_" + name, root.transform,
            new Vector3(0f, 0.18f, 0f), new Vector3(0.90f, 0.04f, 0.58f), bronzeMaterial);

        CreatePlaquePart("Columna_" + name, root.transform,
            new Vector3(0f, 0.58f, 0f), new Vector3(0.52f, 0.76f, 0.36f), pedestalMaterial);

        CreatePlaquePart("MolduraSuperior_" + name, root.transform,
            new Vector3(0f, 0.99f, 0f), new Vector3(0.72f, 0.04f, 0.48f), bronzeMaterial);

        CreatePlaquePart("Tapa_" + name, root.transform,
            new Vector3(0f, 1.04f, 0f), new Vector3(0.68f, 0.06f, 0.44f), goldPlaqueMaterial);
    }

    // ═══════════════════════════════════════════════════════════════════
    //  EXHIBIT MATERIALS & PLAQUES
    // ═══════════════════════════════════════════════════════════════════

    private void ApplyExhibitMaterials()
    {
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

            PositionExhibitPlaque(frame, plaqueId);

            label.transform.localPosition = new Vector3(0f, -1.12f, -0.36f);
            label.transform.localRotation = Quaternion.identity;
            label.transform.localScale = Vector3.one * 0.18f;
            label.color = Hex("201A12");
            label.outlineColor = new Color(1f, 0.92f, 0.66f, 0.72f);
            label.outlineWidth = 0.11f;
            label.fontStyle = FontStyles.Bold;
            label.alignment = TextAlignmentOptions.Center;
            label.textWrappingMode = TextWrappingModes.Normal;
            label.overflowMode = TextOverflowModes.Overflow;
            label.enableAutoSizing = true;
            label.fontSizeMin = 4.8f;
            label.fontSizeMax = 8.2f;
            label.margin = new Vector4(0.25f, 0.02f, 0.25f, 0.02f);
            label.rectTransform.sizeDelta = new Vector2(28f, 6.5f);

            Renderer labelRenderer = label.GetComponent<Renderer>();
            if (labelRenderer != null)
            {
                labelRenderer.sortingOrder = 20;
            }
        }
    }

    private void CreateExhibitPlaque(Transform frame, string plaqueId)
    {
        Material plaqueBody = galleryActive ? antiquePaperMaterial : plaqueMaterial;
        Material plaqueBorder = galleryActive ? bronzeMaterial : trimMaterial;

        CreatePlaquePart("Placa_" + plaqueId, frame, new Vector3(0f, -1.12f, -0.18f), new Vector3(2.48f, 0.58f, 0.022f), plaqueBody);
        CreatePlaquePart("PlacaSombra_" + plaqueId, frame, new Vector3(0.035f, -1.15f, -0.135f), new Vector3(2.50f, 0.58f, 0.014f), trimMaterial);
        CreatePlaquePart("BordePlacaSuperior_" + plaqueId, frame, new Vector3(0f, -0.78f, -0.22f), new Vector3(2.62f, 0.04f, 0.038f), plaqueBorder);
        CreatePlaquePart("BordePlacaInferior_" + plaqueId, frame, new Vector3(0f, -1.46f, -0.22f), new Vector3(2.62f, 0.04f, 0.038f), plaqueBorder);
        CreatePlaquePart("BordePlacaIzquierdo_" + plaqueId, frame, new Vector3(-1.27f, -1.12f, -0.22f), new Vector3(0.04f, 0.68f, 0.038f), plaqueBorder);
        CreatePlaquePart("BordePlacaDerecho_" + plaqueId, frame, new Vector3(1.27f, -1.12f, -0.22f), new Vector3(0.04f, 0.68f, 0.038f), plaqueBorder);
        CreatePlaquePart("FiletePlacaOro_" + plaqueId, frame, new Vector3(0f, -0.84f, -0.245f), new Vector3(2.20f, 0.024f, 0.024f), goldTrimMaterial);
        PositionExhibitPlaque(frame, plaqueId);
    }

    private void PositionExhibitPlaque(Transform frame, string plaqueId)
    {
        SetPlaquePartTransform(frame, "Placa_" + plaqueId, new Vector3(0f, -1.12f, -0.18f), new Vector3(2.48f, 0.58f, 0.022f));
        SetPlaquePartTransform(frame, "PlacaSombra_" + plaqueId, new Vector3(0.035f, -1.15f, -0.135f), new Vector3(2.50f, 0.58f, 0.014f));
        SetPlaquePartTransform(frame, "BordePlacaSuperior_" + plaqueId, new Vector3(0f, -0.78f, -0.22f), new Vector3(2.62f, 0.04f, 0.038f));
        SetPlaquePartTransform(frame, "BordePlacaInferior_" + plaqueId, new Vector3(0f, -1.46f, -0.22f), new Vector3(2.62f, 0.04f, 0.038f));
        SetPlaquePartTransform(frame, "BordePlacaIzquierdo_" + plaqueId, new Vector3(-1.27f, -1.12f, -0.22f), new Vector3(0.04f, 0.68f, 0.038f));
        SetPlaquePartTransform(frame, "BordePlacaDerecho_" + plaqueId, new Vector3(1.27f, -1.12f, -0.22f), new Vector3(0.04f, 0.68f, 0.038f));
        SetPlaquePartTransform(frame, "FiletePlacaOro_" + plaqueId, new Vector3(0f, -0.84f, -0.245f), new Vector3(2.20f, 0.024f, 0.024f));
    }

    private void SetPlaquePartTransform(Transform frame, string partName, Vector3 localPosition, Vector3 localScale)
    {
        Transform part = frame.Find(partName);
        if (part == null)
        {
            return;
        }

        part.localPosition = localPosition;
        part.localRotation = Quaternion.identity;
        part.localScale = localScale;
        EnsureSolidCollider(part.gameObject);
    }

    // ═══════════════════════════════════════════════════════════════════
    //  FALLBACK (old room if gallery fails to load)
    // ═══════════════════════════════════════════════════════════════════

    private void ApplyFallbackRoom()
    {
        Camera mainCam = Camera.main;
        if (mainCam != null)
        {
            mainCam.backgroundColor = Hex("DCE6F2");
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

        AssignMaterial("Piso", floorMaterial);
        AssignMaterial("Techo", ceilingMaterial);
        AssignMaterial("Pared1", wallMaterial);
        AssignMaterial("Pared2", wallMaterial);
        AssignMaterial("Pared3", wallMaterial);
        AssignMaterial("Pared4", wallMaterial);

        foreach (GameObject lampLightObject in FindObjectsStartingWith("Luz_Lampara_"))
        {
            Light lampLight = lampLightObject.GetComponent<Light>();
            if (lampLight == null) continue;

            lampLight.type = LightType.Point;
            lampLight.color = new Color(1f, 0.86f, 0.58f);
            lampLight.intensity = 1.15f;
            lampLight.range = 8.5f;
            lampLight.shadows = LightShadows.None;
        }

        if (FindObject("Sala3D") != null && FindObject("Moldura_Museo_Norte") == null)
        {
            Transform parent = FindObject("Sala3D").transform;
            CreateTrim("Moldura_Museo_Norte", parent, new Vector3(0f, 1.2f, 9.88f), new Vector3(19.2f, 0.08f, 0.08f), trimMaterial);
            CreateTrim("Moldura_Museo_Sur", parent, new Vector3(0f, 1.2f, -9.88f), new Vector3(19.2f, 0.08f, 0.08f), trimMaterial);
            CreateTrim("Moldura_Museo_Oeste", parent, new Vector3(-9.88f, 1.2f, 0f), new Vector3(0.08f, 0.08f, 19.2f), trimMaterial);
            CreateTrim("Moldura_Museo_Este", parent, new Vector3(9.88f, 1.2f, 0f), new Vector3(0.08f, 0.08f, 19.2f), trimMaterial);
            CreateTrim("Linea_Techo_Norte", parent, new Vector3(0f, 3.82f, 7.2f), new Vector3(12f, 0.035f, 0.035f), lightStripMaterial);
            CreateTrim("Linea_Techo_Sur", parent, new Vector3(0f, 3.82f, -7.2f), new Vector3(12f, 0.035f, 0.035f), lightStripMaterial);
        }

        if (FindObject("Cuadros_Decorativos_Museo") == null && FindObject("Sala3D") != null)
        {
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
    }

    // ═══════════════════════════════════════════════════════════════════
    //  3D HELPER METHODS
    // ═══════════════════════════════════════════════════════════════════

    private void CreateTrim(string name, Transform parent, Vector3 position, Vector3 scale, Material material)
    {
        GameObject trim = GameObject.CreatePrimitive(PrimitiveType.Cube);
        trim.name = name;
        trim.transform.SetParent(parent, false);
        trim.transform.localPosition = position;
        trim.transform.localScale = scale;
        trim.GetComponent<Renderer>().sharedMaterial = material;

        EnsureSolidCollider(trim);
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

        EnsureSolidCollider(part);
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

        EnsureSolidCollider(part);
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

    // ═══════════════════════════════════════════════════════════════════
    //  UI THEME (unchanged)
    // ═══════════════════════════════════════════════════════════════════

    private static void EnsureSolidCollider(GameObject target)
    {
        if (target == null)
        {
            return;
        }

        Collider collider = target.GetComponent<Collider>();
        if (collider == null && target.GetComponent<MeshFilter>() != null)
        {
            collider = target.AddComponent<BoxCollider>();
        }

        if (collider != null)
        {
            collider.enabled = true;
            collider.isTrigger = false;
        }
    }


}
