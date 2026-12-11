
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class FallingBook : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private Vector3 slideOffset =
        new Vector3(0.5f, 0f, 0f);

    [SerializeField] private float slideTime = 0.5f;

    [Header("Testing")]
    [SerializeField] private bool testOnPlay = false;

    private Rigidbody rb;
    private Vector3 startPosition;
    private bool released = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        startPosition = transform.position;
        rb.isKinematic = true;
        rb.collisionDetectionMode =
            CollisionDetectionMode.Continuous;
    }

    private void Start()
    {
        if (testOnPlay)
        {
            Release();
        }
    }

    public void Release()
    {
        if (released)
            return;

        released = true;
        StartCoroutine(SlideAndFall());
    }

    private IEnumerator SlideAndFall()
    {
        Vector3 targetPosition = startPosition + slideOffset;
        float elapsed = 0f;

        while (elapsed < slideTime)
        {
            transform.position = Vector3.Lerp(
                startPosition,
                targetPosition,
                elapsed / slideTime
            );

            elapsed += Time.deltaTime;
            yield return null;
        }

        transform.position = targetPosition;
        rb.isKinematic = false;
    }
}
