using System;
using System.Collections;
using UnityEngine;

public enum DoorState
{
    Locked,
    Closed,
    Opening,
    Open
}

// Nafs script l armoire w l bab dyal l khrouj
public class Door : MonoBehaviour, IInteractable
{
    [Header("Door Settings")]
    [SerializeField] private string requiredItem = "ExitKey";
    [SerializeField] private float openAngle = 90f;
    [SerializeField] private float openDuration = 1f;

    public event Action Opening;
    public event Action Opened;

    private DoorState state;
    private Quaternion closedRotation;
    private Quaternion openRotation;

    public DoorState State
    {
        get { return state; }
    }

    public string Prompt
    {
        get
        {
            if (state == DoorState.Locked)
                return "Door is locked";

            if (state == DoorState.Closed)
                return "Press E to open the door";

            if (state == DoorState.Opening)
                return "Opening door...";

            return "";
        }
    }

    private void Awake()
    {
        closedRotation = transform.localRotation;

        openRotation = closedRotation *
            Quaternion.Euler(0f, openAngle, 0f);

        if (string.IsNullOrWhiteSpace(requiredItem))
            state = DoorState.Closed;
        else
            state = DoorState.Locked;
    }

    public void Interact(Interactor who)
    {
        if (state == DoorState.Locked)
        {
            Inventory inventory = who.GetComponentInParent<Inventory>();

            if (inventory == null)
            {
                Debug.LogError("Player Inventory not found!");
                return;
            }

            if (!inventory.HasItem(requiredItem))
            {
                Debug.Log("You don't have the required key!");
                return;
            }

            TryUnlock(requiredItem);
        }

        if (state != DoorState.Closed)
            return;

        StartCoroutine(OpenDoor());
    }

    private IEnumerator OpenDoor()
    {
        state = DoorState.Opening;
        Opening?.Invoke();

        Quaternion startRotation = transform.localRotation;

        float elapsed = 0f;

        while (elapsed < openDuration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / openDuration);

            transform.localRotation = Quaternion.Slerp(
                startRotation,
                openRotation,
                t
            );

            yield return null;
        }

        transform.localRotation = openRotation;

        state = DoorState.Open;
        Opened?.Invoke();
    }

    public bool TryUnlock(string itemId)
    {
        if (state != DoorState.Locked)
            return false;

        if (itemId != requiredItem)
            return false;

        state = DoorState.Closed;

        Debug.Log("Door unlocked!");

        return true;
    }
}
