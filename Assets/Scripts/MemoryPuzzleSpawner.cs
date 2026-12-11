
using UnityEngine;

public class MemoryPuzzleSpawner : MonoBehaviour
{
    [Header("Memory Puzzle Images")]
    [SerializeField] private Sprite[] symbolImages;

    [Header("Symbols Position")]
    [SerializeField] private Transform symbolsPoint;

    [Header("Puzzle Manager")]
    [SerializeField] private MemoryPuzzleManager puzzleManager;

    [Header("Layout Settings")]
    [SerializeField] private float spacing = 0.9f;
    [SerializeField] private float rowSpacing = 0.7f;

    private GameObject[] spawnedSymbols;

    private void Start()
    {
        if (symbolImages == null || symbolImages.Length != 8)
        {
            Debug.LogError("You must assign exactly 8 symbol images!");
            return;
        }

        if (symbolsPoint == null || puzzleManager == null)
        {
            Debug.LogError("Symbols Point or Puzzle Manager is missing!");
            return;
        }

        CreateSymbols();
    }

    private void CreateSymbols()
    {
        spawnedSymbols = new GameObject[8];

        for (int i = 0; i < 8; i++)
        {
            int column = i % 4;
            int row = i / 4;

            float x = (column - 1.5f) * spacing;
            float y = (0.5f - row) * rowSpacing;

            Vector3 localOffset = new Vector3(x, y, 0f);

            Vector3 position =
                symbolsPoint.TransformPoint(localOffset);

            GameObject symbol = new GameObject("MemorySymbol_" + i);

            symbol.transform.position = position;
            symbol.transform.rotation = symbolsPoint.rotation;

            symbol.AddComponent<SymbolFloat>();

            SpriteRenderer renderer =
                symbol.AddComponent<SpriteRenderer>();

            renderer.sprite = symbolImages[i];
            renderer.sortingOrder = 10;

            BoxCollider collider =
                symbol.AddComponent<BoxCollider>();

            collider.size = new Vector3(1f, 1f, 0.1f);

            MemorySymbol memorySymbol =
                symbol.AddComponent<MemorySymbol>();

            memorySymbol.Setup(i, puzzleManager);

            symbol.SetActive(false);

            spawnedSymbols[i] = symbol;
        }

        Debug.Log("8 Memory Symbols are ready!");
    }

    public void ShowSymbols()
    {
        if (spawnedSymbols == null)
            return;

        foreach (GameObject symbol in spawnedSymbols)
        {
            symbol.SetActive(true);
        }
    }
}
