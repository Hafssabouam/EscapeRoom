using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RoomDarknessManager : MonoBehaviour
{
    [Header("Room Lights")]
    [SerializeField] private Light[] roomLights;

    [Header("Fire Objects")]
    [SerializeField] private GameObject[] fireObjects;

    [Header("Memory Puzzle")]
    [SerializeField] private MemoryPuzzleSpawner memoryPuzzleSpawner;

    [Header("Light Return")]
    [SerializeField] private float returnDelay = 0.8f;
    [SerializeField] private float returnTime = 2f;

    // Kan7fdo gha dakchi li tfina, bach nrj3ouh kif kan
    private readonly List<Light> turnedOffLights = new List<Light>();
    private readonly List<GameObject> hiddenFires = new List<GameObject>();

    public void TurnOffRoom()
    {
        // Turn off all room lights
        foreach (Light lightSource in roomLights)
        {
            if (lightSource != null && lightSource.enabled)
            {
                lightSource.enabled = false;
                turnedOffLights.Add(lightSource);
            }
        }

        // Hide all fire objects
        foreach (GameObject fire in fireObjects)
        {
            if (fire != null && fire.activeSelf)
            {
                fire.SetActive(false);
                hiddenFires.Add(fire);
            }
        }

        // Show the 8 memory symbols
        if (memoryPuzzleSpawner != null)
        {
            memoryPuzzleSpawner.ShowSymbols();
        }
        else
        {
            Debug.LogError("Memory Puzzle Spawner is missing!");
        }

        Debug.Log("The room is now dark!");
    }

    public void TurnOnRoom()
    {
        StartCoroutine(TurnOnRoutine());
    }

    private IEnumerator TurnOnRoutine()
    {
        yield return new WaitForSeconds(returnDelay);

        foreach (GameObject fire in hiddenFires)
        {
            if (fire != null)
                fire.SetActive(true);
        }

        // Daw kayrje3 b chwiya b chwiya
        float[] targets = new float[turnedOffLights.Count];

        for (int i = 0; i < turnedOffLights.Count; i++)
        {
            if (turnedOffLights[i] == null) continue;

            targets[i] = turnedOffLights[i].intensity;
            turnedOffLights[i].intensity = 0f;
            turnedOffLights[i].enabled = true;
        }

        float time = 0f;

        while (time < returnTime)
        {
            time += Time.deltaTime;
            float progress = Mathf.Clamp01(time / returnTime);

            for (int i = 0; i < turnedOffLights.Count; i++)
            {
                if (turnedOffLights[i] != null)
                    turnedOffLights[i].intensity = targets[i] * progress;
            }

            yield return null;
        }

        for (int i = 0; i < turnedOffLights.Count; i++)
        {
            if (turnedOffLights[i] != null)
                turnedOffLights[i].intensity = targets[i];
        }

        turnedOffLights.Clear();
        hiddenFires.Clear();

        Debug.Log("The light is back!");
    }
}