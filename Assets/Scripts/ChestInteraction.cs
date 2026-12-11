using System.Collections;
using UnityEngine;

public class ChestInteraction : MonoBehaviour, IInteractable
{
    [Header("Code Panel")]
    [SerializeField] private GameObject codePanel;

    [Header("Lid")]
    [SerializeField] private Transform lid;
    [SerializeField] private Vector3 openRotation = new Vector3(-100f, 0f, 0f);
    [SerializeField] private float openTime = 1.8f;

    [Header("Golden Glow")]
    [SerializeField] private Light chestLight;
    [SerializeField] private float glowIntensity = 4f;
    [SerializeField] private float glowRange = 1.5f;
    [SerializeField] private float lightHeight = 0.12f;

    [Header("Key")]
    [SerializeField] private GameObject key;
    [SerializeField] private float riseHeight = 0.35f;
    [SerializeField] private float rotateSpeed = 90f;

    private bool isOpen;
    private Keypad keypad;

    public string Prompt => isOpen || !GameProgress.MemorySolved ? "" : "E";

    private void Awake()
    {
        Require.Field(codePanel, "codePanel", this);
        Require.Field(lid, "lid", this);
        Require.Field(chestLight, "chestLight", this);
        Require.Field(key, "key", this);

        if (codePanel != null)
            keypad = codePanel.GetComponent<Keypad>();

        Require.Field(keypad, "Keypad (on codePanel)", this);

        // Mli l code ykoun s7i7, sondo9 kayt7el
        if (keypad != null)
            keypad.Solved += OpenChest;

        if (key != null)
            key.SetActive(false);

        if (chestLight != null)
            chestLight.enabled = false;
    }

    private void OnDestroy()
    {
        if (keypad != null)
            keypad.Solved -= OpenChest;
    }

    public void Interact(Interactor who)
    {
        if (!GameProgress.MemorySolved) return;

        if (isOpen || codePanel == null) return;

        codePanel.SetActive(true);
    }

    public void OpenChest()
    {
        if (isOpen || lid == null) return;

        isOpen = true;
        PlayOpenSound();
        StartCoroutine(OpenSequence());
    }

    private void PlayOpenSound()
    {
        AudioClip clip = Resources.Load<AudioClip>("S03_Chest");

        if (clip == null)
        {
            Debug.LogError("S03_Chest not found in Assets/Resources!");
            return;
        }

        AudioSource source = gameObject.AddComponent<AudioSource>();
        source.spatialBlend = 0f;
        source.PlayOneShot(clip);
    }

    private IEnumerator OpenSequence()
    {
        Bounds box = GetBoxBounds();
        Vector3 inside = new Vector3(box.center.x, box.max.y + lightHeight, box.center.z);

        if (chestLight != null)
        {
            chestLight.gameObject.SetActive(true);
            chestLight.enabled = true;
            chestLight.type = LightType.Point;
            chestLight.transform.position = inside;
            chestLight.color = new Color(1f, 0.72f, 0.25f);
            chestLight.range = glowRange;
            chestLight.shadows = LightShadows.None;
            chestLight.intensity = 0f;
        }

        CreateGoldDust(box);

        Quaternion start = lid.localRotation;
        Quaternion end = start * Quaternion.Euler(openRotation);

        for (float t = 0f; t < openTime; t += Time.deltaTime)
        {
            float progress = Mathf.SmoothStep(0f, 1f, t / openTime);
            lid.localRotation = Quaternion.Slerp(start, end, progress);

            if (chestLight != null)
                chestLight.intensity = glowIntensity * progress;

            yield return null;
        }

        lid.localRotation = end;

        Collider chestCollider = GetComponent<Collider>();
        if (chestCollider != null)
            chestCollider.enabled = false;

        if (key != null)
            StartCoroutine(ShowKey());

        while (chestLight != null)
        {
            float flicker = Mathf.PerlinNoise(Time.time * 4f, 0f);
            chestLight.intensity = glowIntensity * Mathf.Lerp(0.7f, 1.3f, flicker);
            yield return null;
        }
    }

    private Bounds GetBoxBounds()
    {
        Bounds box = new Bounds(transform.position, Vector3.one * 0.4f);
        bool found = false;

        foreach (Renderer r in GetComponentsInChildren<Renderer>())
        {
            if (r.transform.IsChildOf(lid)) continue;
            if (key != null && r.transform.IsChildOf(key.transform)) continue;

            if (!found)
            {
                box = r.bounds;
                found = true;
            }
            else
            {
                box.Encapsulate(r.bounds);
            }
        }

        return box;
    }

    private void CreateGoldDust(Bounds box)
    {
        GameObject dust = new GameObject("GoldDust");
        dust.transform.position = new Vector3(box.center.x, box.max.y, box.center.z);

        ParticleSystem particles = dust.AddComponent<ParticleSystem>();
        particles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        var main = particles.main;
        main.startLifetime = new ParticleSystem.MinMaxCurve(1f, 2.2f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(0.1f, 0.35f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.01f, 0.03f);
        main.startColor = new Color(1f, 0.8f, 0.3f);
        main.simulationSpace = ParticleSystemSimulationSpace.World;

        var emission = particles.emission;
        emission.rateOverTime = 35f;

        var shape = particles.shape;
        shape.shapeType = ParticleSystemShapeType.Box;
        shape.rotation = new Vector3(-90f, 0f, 0f);
        shape.scale = new Vector3(box.size.x * 0.5f, box.size.z * 0.5f, 0.02f);

        var fade = particles.colorOverLifetime;
        fade.enabled = true;
        Gradient gradient = new Gradient();
        gradient.SetKeys(
            new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
            new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.2f), new GradientAlphaKey(0f, 1f) });
        fade.color = gradient;

        Texture2D dot = new Texture2D(32, 32, TextureFormat.RGBA32, false);
        for (int x = 0; x < 32; x++)
        {
            for (int y = 0; y < 32; y++)
            {
                float distance = Vector2.Distance(new Vector2(x, y), new Vector2(15.5f, 15.5f)) / 15.5f;
                dot.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.Clamp01(1f - distance)));
            }
        }
        dot.Apply();

        Material material = new Material(Shader.Find("Sprites/Default"));
        material.mainTexture = dot;
        dust.GetComponent<ParticleSystemRenderer>().material = material;

        particles.Play();
    }

    private IEnumerator ShowKey()
    {
        key.SetActive(true);

        Rigidbody body = key.GetComponent<Rigidbody>();
        if (body != null)
            body.isKinematic = true;

        Renderer keyRenderer = key.GetComponentInChildren<Renderer>();
        float risen = 0f;

        while (key != null && key.activeInHierarchy)
        {
            if (risen < riseHeight)
            {
                float step = Mathf.Min(riseHeight * Time.deltaTime, riseHeight - risen);
                key.transform.position += Vector3.up * step;
                risen += step;
            }

            Vector3 center = keyRenderer != null
                ? keyRenderer.bounds.center
                : key.transform.position;

            key.transform.RotateAround(center, Vector3.up, rotateSpeed * Time.deltaTime);

            yield return null;
        }
    }
}
