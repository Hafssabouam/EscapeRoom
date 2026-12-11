
using UnityEngine;
using UnityEngine.InputSystem;

public class MouseLook : MonoBehaviour
{
    [SerializeField] private Transform playerBody;
    [SerializeField] private float sensitivity = 0.1f;
    [SerializeField] private float maxPitch = 80f;

    private float pitch;

    public bool IsUIOpen { get; private set; }

    private void Awake()
    {
        if (playerBody == null)
        {
            Debug.LogError($"[{name}] MouseLook : le champ 'playerBody' est vide dans l'Inspector.", this);
            enabled = false;
        }
    }

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void SetUIOpen(bool isOpen)
    {
        IsUIOpen = isOpen;

        Cursor.lockState = isOpen
            ? CursorLockMode.None
            : CursorLockMode.Locked;

        Cursor.visible = isOpen;
    }

    private void Update()
    {
        if (Mouse.current == null) return;

        if (IsUIOpen) return;

        Vector2 delta = Mouse.current.delta.ReadValue();

        playerBody.Rotate(Vector3.up, delta.x * sensitivity);

        pitch = Mathf.Clamp(
            pitch - delta.y * sensitivity,
            -maxPitch,
            maxPitch
        );

        transform.localEulerAngles = new Vector3(pitch, 0f, 0f);
    }
}
