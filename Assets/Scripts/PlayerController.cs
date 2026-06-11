using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float speed = 4f;
    public float mouseSensitivity = 2f;

    private float rotX = 0f;
    private CharacterController cc;
    private Camera cam;
    private bool cursorLocked = true;

    void Start()
    {
        cc = GetComponent<CharacterController>();
        cam = GetComponentInChildren<Camera>();

        SetCursorLocked(true);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            UIManager uiManager = FindObjectOfType<UIManager>();

            if (uiManager != null && uiManager.PanelAbierto)
            {
                uiManager.CerrarPanel();
                return;
            }

            ToggleCursor();
            return;
        }

        if (!cursorLocked) return;

        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        Vector3 move = transform.right * h + transform.forward * v;
        cc.Move(move * speed * Time.deltaTime);

        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        rotX -= mouseY;
        rotX = Mathf.Clamp(rotX, -80f, 80f);

        cam.transform.localRotation = Quaternion.Euler(rotX, 0f, 0f);
        transform.Rotate(Vector3.up * mouseX);
    }

    public void ToggleCursor()
    {
        SetCursorLocked(!cursorLocked);
    }

    public void SetCursorLocked(bool locked)
    {
        cursorLocked = locked;

        Cursor.lockState = cursorLocked ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !cursorLocked;
    }
}