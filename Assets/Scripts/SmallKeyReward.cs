using System.Collections;
using UnityEngine;

// Mli rmouz ykounou s7a7, kayban sarout sghir
public class SmallKeyReward : MonoBehaviour
{
    [SerializeField] private MemoryPuzzleManager puzzle;
    [SerializeField] private GameObject keyTemplate;
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private Light armoireLight;
    [SerializeField] private float delay = 2f;

    private void Awake()
    {
        Require.Field(puzzle, "puzzle", this);
        Require.Field(keyTemplate, "keyTemplate", this);
        Require.Field(spawnPoint, "spawnPoint", this);
        Require.Field(armoireLight, "armoireLight", this);
    }

    private void OnEnable()
    {
        if (puzzle != null) puzzle.Solved += Give;
    }

    private void OnDisable()
    {
        if (puzzle != null) puzzle.Solved -= Give;
    }

    private void Give()
    {
        StartCoroutine(SpawnKey());
    }

    private IEnumerator SpawnKey()
    {
        // Kantsennaw rmouz ykhtafiw
        yield return new WaitForSeconds(delay);

        if (keyTemplate == null || spawnPoint == null) yield break;

        GameObject key = Instantiate(keyTemplate, spawnPoint.position,
            keyTemplate.transform.rotation);

        key.name = "SmallKeyReward_Key";
        key.transform.localScale = keyTemplate.transform.lossyScale;

        KeyPickup pickup = key.GetComponentInChildren<KeyPickup>(true);

        if (pickup != null)
            pickup.SetItem("SmallKey");
        else
            Debug.LogError("SmallKeyReward: KeyPickup not found on key template!", this);

        Rigidbody body = key.GetComponent<Rigidbody>();

        if (body != null)
            body.isKinematic = true;

        key.SetActive(true);

        Light glow = new GameObject("KeyGlow").AddComponent<Light>();
        glow.transform.SetParent(key.transform, false);
        glow.type = LightType.Point;
        glow.color = new Color(1f, 0.75f, 0.3f);
        glow.intensity = 2f;
        glow.range = 1.5f;

        key.AddComponent<SymbolFloat>();

        ShowArmoireGuide();
    }

    // L bab dyal l armoire kaych3el 7ta la3eb y9ra l note
    private void ShowArmoireGuide()
    {
        if (armoireLight == null) return;

        Transform bookcase = armoireLight.transform.parent;
        if (bookcase == null) return;

        Transform pivot = bookcase.Find("ArmoirePivot");
        CodeNote note = bookcase.GetComponentInChildren<CodeNote>();

        if (pivot == null || note == null)
        {
            Debug.LogError("SmallKeyReward: ArmoirePivot or CodeNote not found!", this);
            return;
        }

        GuideLight.Show(pivot.gameObject, armoireLight.transform.position,
            () => note.WasRead);
    }
}