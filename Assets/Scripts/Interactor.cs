using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class Interactor : MonoBehaviour
{
    [SerializeField] private Camera playerCamera;
    [SerializeField] private TMP_Text promptText;
    [SerializeField] private float interactionDistance = 2.5f;

    private IInteractable currentInteractable;

    private void Awake()
    {
        bool hasCamera = Require.Field(playerCamera, "playerCamera", this);
        bool hasText = Require.Field(promptText, "promptText", this);

        if (!hasCamera || !hasText)
        {
            enabled = false;
            return;
        }

        promptText.gameObject.SetActive(false);
    }

    private void Update()
    {
        currentInteractable = null;

        Ray ray = new Ray(
            playerCamera.transform.position,
            playerCamera.transform.forward
        );

        if (Physics.Raycast(
            ray,
            out RaycastHit hit,
            interactionDistance,
            Physics.DefaultRaycastLayers,
            QueryTriggerInteraction.Collide))
        {
            currentInteractable =
                hit.collider.GetComponentInParent<IInteractable>();
        }

        if (currentInteractable != null)
        {
            promptText.text = currentInteractable.Prompt;
            promptText.gameObject.SetActive(true);

            if (Keyboard.current != null &&
                Keyboard.current.eKey.wasPressedThisFrame)
            {
                currentInteractable.Interact(this);
            }
        }
        else
        {
            promptText.gameObject.SetActive(false);
        }
    }
}
