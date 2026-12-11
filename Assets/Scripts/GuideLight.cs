using System;
using System.Collections.Generic;
using UnityEngine;

// Indice: daw dhbi kaynbed fo9 l object li khass la3eb ymchi lih
public class GuideLight : MonoBehaviour
{
    private static readonly Color Gold = new Color(1f, 0.68f, 0.2f);

    private readonly List<Material> materials = new List<Material>();
    private readonly List<Color> originalColors = new List<Color>();
    private readonly List<bool> hadEmission = new List<bool>();

    private Light lamp;
    private Func<bool> finished;

    public static void Show(GameObject target, Vector3 lightPosition, Func<bool> isFinished)
    {
        GuideLight guide = new GameObject("GuideLight_" + target.name)
            .AddComponent<GuideLight>();

        guide.transform.position = lightPosition;
        guide.finished = isFinished;
        guide.Setup(target);
    }

    private void Setup(GameObject target)
    {
        lamp = gameObject.AddComponent<Light>();
        lamp.type = LightType.Point;
        lamp.color = Gold;
        lamp.range = 3.5f;

        // L object brasso kaydwi, wakha l bit mdlem
        foreach (Renderer item in target.GetComponentsInChildren<Renderer>())
        {
            if (item is ParticleSystemRenderer) continue;

            foreach (Material material in item.materials)
            {
                if (!material.HasProperty("_EmissionColor")) continue;

                materials.Add(material);
                originalColors.Add(material.GetColor("_EmissionColor"));
                hadEmission.Add(material.IsKeywordEnabled("_EMISSION"));
                material.EnableKeyword("_EMISSION");
            }
        }
    }

    private void Update()
    {
        if (finished != null && finished())
        {
            Destroy(gameObject);
            return;
        }

        float pulse = (Mathf.Sin(Time.time * 3.5f) + 1f) * 0.5f;

        lamp.intensity = Mathf.Lerp(2f, 6f, pulse);

        foreach (Material material in materials)
            material.SetColor("_EmissionColor", Gold * Mathf.Lerp(0.04f, 0.22f, pulse));
    }

    private void OnDestroy()
    {
        for (int i = 0; i < materials.Count; i++)
        {
            if (materials[i] == null) continue;

            materials[i].SetColor("_EmissionColor", originalColors[i]);

            if (!hadEmission[i])
                materials[i].DisableKeyword("_EMISSION");
        }
    }
}
