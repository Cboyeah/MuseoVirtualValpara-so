using UnityEngine;
using UnityEngine.EventSystems;

public class InteractionManager : MonoBehaviour
{
    public UIManager uiManager;
    public float rayDistance = 5f;

    private Camera cam;

    void Start()
    {
        cam = GetComponent<Camera>();

        if (cam == null)
        {
            cam = Camera.main;
        }
    }

    void Update()
    {
        // Si el panel está abierto, no debe detectar cilindros.
        if (uiManager != null && uiManager.PanelAbierto)
        {
            return;
        }

        // Si el mouse está sobre cualquier elemento UI, no debe hacer raycast al mundo 3D.
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
        {
            return;
        }

        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = cam.ScreenPointToRay(new Vector3(
                Screen.width / 2f,
                Screen.height / 2f,
                0f
            ));

            if (Physics.Raycast(ray, out RaycastHit hit, rayDistance))
            {
                LugarInteractivo lugar = hit.collider.GetComponent<LugarInteractivo>();

                if (lugar != null && lugar.datos != null)
                {
                    MuseumAudioFeedback.PlayInteraction();
                    uiManager.MostrarLugar(lugar.datos);
                }
            }
        }
    }
}
