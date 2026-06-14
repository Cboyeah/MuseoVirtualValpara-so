using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float speed = 4f;
    public float mouseSensitivity = 2f;
    public bool lockPlayerHeight = true;
    public float fixedCameraHeight = 2.05f;
    public float controllerHeight = 1.9f;
    public float controllerRadius = 0.32f;
    public float maxStepHeight = 0.03f;

    private float rotX = 0f;
    private CharacterController cc;
    private Camera cam;
    private bool cursorLocked = true;
    private float fixedWorldY;

    void Start()
    {
        cc = GetComponent<CharacterController>();
        cam = GetComponentInChildren<Camera>();

        fixedWorldY = transform.position.y;
        ConfigureFixedHeight();
        SetCursorLocked(true);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            UIManager uiManager = FindAnyObjectByType<UIManager>();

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
        move.y = 0f;
        cc.Move(move * speed * Time.deltaTime);
        KeepHeightFixed();

        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        rotX -= mouseY;
        rotX = Mathf.Clamp(rotX, -80f, 80f);

        cam.transform.localRotation = Quaternion.Euler(rotX, 0f, 0f);
        transform.Rotate(Vector3.up * mouseX);
    }

    void LateUpdate()
    {
        KeepHeightFixed();
    }

    public void SetFixedWorldY(float worldY)
    {
        fixedWorldY = worldY;
        KeepHeightFixed();
    }

    private void ConfigureFixedHeight()
    {
        if (cc != null)
        {
            cc.height = controllerHeight;
            cc.radius = controllerRadius;
            cc.center = new Vector3(0f, controllerHeight * 0.5f, 0f);
            cc.stepOffset = maxStepHeight;
            cc.slopeLimit = 35f;
            cc.minMoveDistance = 0f;
        }

        if (cam != null)
        {
            Vector3 localPosition = cam.transform.localPosition;
            localPosition.y = fixedCameraHeight;
            cam.transform.localPosition = localPosition;
        }
    }

    private void KeepHeightFixed()
    {
        if (!lockPlayerHeight)
        {
            return;
        }

        ConfigureFixedHeight();

        Vector3 position = transform.position;
        if (!Mathf.Approximately(position.y, fixedWorldY))
        {
            position.y = fixedWorldY;
            transform.position = position;
        }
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
