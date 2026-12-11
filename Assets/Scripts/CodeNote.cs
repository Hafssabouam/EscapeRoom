using System.Collections;
using UnityEngine;

// Note west l armoire: kaywerri l code
public class CodeNote : MonoBehaviour, IInteractable
{
    [SerializeField] private Door armoire;
    [SerializeField] private GameObject codePanel;
    [SerializeField] private float readTime = 3f;   // ch7al kayban l code

    private bool reading;
    private bool chestGuideShown;

    public bool WasRead { get; private set; }

    public string Prompt
    {
        get { return CanRead() ? "Press E to read the note" : ""; }
    }

    private void Awake()
    {
        Require.Field(armoire, "armoire", this);
        Require.Field(codePanel, "codePanel", this);
    }

    private bool CanRead()
    {
        // L code kayt9ra mra wa7da gha
        return !reading && !WasRead &&
            armoire != null && armoire.State == DoorState.Open;
    }

    public void Interact(Interactor who)
    {
        if (!CanRead() || codePanel == null) return;

        StartCoroutine(Show());
    }

    private IEnumerator Show()
    {
        reading = true;
        WasRead = true;

        CanvasGroup group = codePanel.GetComponent<CanvasGroup>();

        if (group == null)
            group = codePanel.AddComponent<CanvasGroup>();

        group.alpha = 1f;
        codePanel.SetActive(true);

        yield return new WaitForSeconds(readTime);

        codePanel.SetActive(false);
        reading = false;

        ShowChestGuide();
    }

    // Mli ykhtafi l code, sondo9 kaych3el bach la3eb y3ref fin ymchi
    private void ShowChestGuide()
    {
        if (chestGuideShown) return;

        ChestInteraction chest = FindAnyObjectByType<ChestInteraction>();

        if (chest == null)
        {
            Debug.LogError("CodeNote: Chest not found!", this);
            return;
        }

        chestGuideShown = true;

        Renderer body = chest.GetComponentInChildren<Renderer>();
        Vector3 center = body != null ? body.bounds.center : chest.transform.position;

        // Prompt kaywlli khawi mli sondo9 yt7el
        GuideLight.Show(chest.gameObject, center + Vector3.up * 0.9f,
            () => chest.Prompt == "");
    }
}