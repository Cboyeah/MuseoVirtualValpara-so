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

            RaycastHit[] hits = Physics.RaycastAll(ray, rayDistance);
            System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));

            foreach (RaycastHit hit in hits)
            {
                QuizPaintingInteractivo quizPainting = hit.collider.GetComponent<QuizPaintingInteractivo>() ?? hit.collider.GetComponentInParent<QuizPaintingInteractivo>();
                if (quizPainting != null)
                {
                    MuseumAudioFeedback.PlayInteraction();
                    uiManager.MostrarQuizCultural();
                    return;
                }

                LugarInteractivo lugar = hit.collider.GetComponent<LugarInteractivo>() ?? hit.collider.GetComponentInParent<LugarInteractivo>();

                if (lugar != null && lugar.datos != null)
                {
                    MuseumAudioFeedback.PlayInteraction();
                    uiManager.MostrarLugar(lugar.datos);
                    return;
                }
            }
        }
    }
}
