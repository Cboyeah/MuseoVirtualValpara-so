using System.Collections.Generic;
using UnityEngine;

public partial class VirtualMuseumVisualTheme
{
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

    private static Bounds GetWorldBounds(GameObject root)
    {
        Renderer[] renderers = root.GetComponentsInChildren<Renderer>(true);
        if (renderers.Length == 0)
        {
            return new Bounds(root.transform.position, Vector3.one);
        }

        Bounds bounds = renderers[0].bounds;
        for (int i = 1; i < renderers.Length; i++)
        {
            bounds.Encapsulate(renderers[i].bounds);
        }
        return bounds;
    }
}