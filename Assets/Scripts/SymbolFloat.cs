using UnityEngine;

public class SymbolFloat : MonoBehaviour
{
    [Header("Floating Animation")]
    [SerializeField] private float floatSpeed = 1f;
    [SerializeField] private float floatHeight = 0.12f;

    [Header("Rotation Animation")]
    [SerializeField] private float rotationSpeed = 15f;

    private Vector3 startPosition;

    private void Start()
    {
        startPosition = transform.position;
    }

    private void Update()
    {
        float newY = Mathf.Sin(Time.time * floatSpeed)
            * floatHeight;

        transform.position = startPosition
            + new Vector3(0f, newY, 0f);

        transform.Rotate(
            Vector3.up,
            rotationSpeed * Time.deltaTime,
            Space.World
        );
    }
}
