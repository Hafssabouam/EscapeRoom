using UnityEngine;

public class KeyPickup : MonoBehaviour, IInteractable
{
    [SerializeField] private string itemId = "small_key";

    private const float HitRadius = 0.35f;   // ch7al kbira l blassa li katban fiha E

    private void Start()
    {
        CreateHitArea();
    }

    // Blassa kbira ma katbanch 7da sarout, bach E tban b shoula
    private void CreateHitArea()
    {
        Renderer model = GetComponentInChildren<Renderer>();
        Vector3 center = model != null ? model.bounds.center : transform.position;

        GameObject area = new GameObject("KeyHitArea");
        area.transform.position = center;
        area.transform.SetParent(transform, true);

        Vector3 scale = transform.lossyScale;
        area.transform.localScale = new Vector3(
            1f / Mathf.Max(Mathf.Abs(scale.x), 0.001f),
            1f / Mathf.Max(Mathf.Abs(scale.y), 0.001f),
            1f / Mathf.Max(Mathf.Abs(scale.z), 0.001f));

        SphereCollider sphere = area.AddComponent<SphereCollider>();
        sphere.isTrigger = true;
        sphere.radius = HitRadius;
    }

    // Kaykhdem bih SmallKeyReward bach y3ti smiya l sarout
    public void SetItem(string id)
    {
        itemId = id;
    }

    public string Prompt
    {
        get { return "Press E to collect the key"; }
    }

    public void Interact(Interactor who)
    {
        Inventory inventory = who.GetComponentInParent<Inventory>();

        if (inventory == null)
        {
            Debug.LogError("Player Inventory not found!");
            return;
        }

        inventory.AddItem(itemId);

        Debug.Log("Key collected!");

        // Sawt w daw gha m3a sarout dyal l khrouj
        if (itemId == "ExitKey")
        {
            PlayLatchSound();

            RoomDarknessManager room = FindAnyObjectByType<RoomDarknessManager>();

            if (room != null)
                room.TurnOnRoom();
            else
                Debug.LogError("Room Darkness Manager not found!");
        }

        Destroy(gameObject);
    }

    // Sawt kaykhdem f object bou7dou, 7it sarout ghadi ytmse7
    private void PlayLatchSound()
    {
        AudioClip clip = Resources.Load<AudioClip>("S04_Latch");

        if (clip == null)
        {
            Debug.LogError("S04_Latch not found in Assets/Resources!");
            return;
        }

        GameObject sound = new GameObject("LatchSound");

        AudioSource source = sound.AddComponent<AudioSource>();
        source.spatialBlend = 0f;
        source.clip = clip;
        source.Play();

        Destroy(sound, clip.length + 0.5f);
    }
}