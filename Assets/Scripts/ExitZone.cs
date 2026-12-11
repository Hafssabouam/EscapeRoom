using UnityEngine;

// Zone mora l bab: mli la3eb ydkhoul liha, kayrbe7
[RequireComponent(typeof(BoxCollider))]
public class ExitZone : MonoBehaviour
{
    [SerializeField] private Door exitDoor;

    private const float ExtraSize = 1.2f;   // kankbbro zone bach la3eb ywslha b shoula
    private const float Reach = 0.5f;

    private BoxCollider zone;
    private Transform player;
    private bool reached;

    private void Awake()
    {
        zone = GetComponent<BoxCollider>();
        zone.isTrigger = true;
        zone.enabled = false;   // bach ma tqte3ch l ray qbel ma yt7el l bab

        Require.Field(exitDoor, "exitDoor", this);

        Inventory inventory = FindAnyObjectByType<Inventory>();

        if (inventory != null)
            player = inventory.transform;
        else
            Debug.LogError("ExitZone: Player Inventory not found!", this);
    }

    private void OnEnable()
    {
        if (exitDoor == null) return;

        exitDoor.Opening += PlayFarewell;
        exitDoor.Opened += OpenZone;
    }

    private void OnDisable()
    {
        if (exitDoor == null) return;

        exitDoor.Opening -= PlayFarewell;
        exitDoor.Opened -= OpenZone;
    }

    private void PlayFarewell()
    {
        GameAudio.PlayVoice("V09_Escape");
    }

    private void OpenZone()
    {
        zone.size += new Vector3(ExtraSize, 0f, ExtraSize);
        zone.enabled = true;
        Debug.Log("Exit zone is active!");
    }

    // Verification zayda, ila l 7it ma khlla la3eb ydkhoul mzyan
    private void Update()
    {
        if (reached || !zone.enabled || player == null) return;

        Bounds bounds = zone.bounds;
        Vector3 position = player.position;
        position.y = bounds.center.y;

        if (bounds.SqrDistance(position) <= Reach * Reach)
            Win();
    }

    private void OnTriggerEnter(Collider other)
    {
        Check(other);
    }

    private void OnTriggerStay(Collider other)
    {
        Check(other);
    }

    private void Check(Collider other)
    {
        if (reached || other.GetComponentInParent<Inventory>() == null)
            return;

        Win();
    }

    private void Win()
    {
        reached = true;
        VictoryScreen.Show();
    }
}