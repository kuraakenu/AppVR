
using UnityEngine;

public class FloatingMarker : MonoBehaviour
{
    public float rotationSpeed = 30f;
    public float floatAmplitude = 0.15f;
    public float floatSpeed = 1.5f;

    private Vector3 startPosition;
    private Quaternion startRotation;

    void Start()
    {
        startPosition = transform.localPosition;
        startRotation = transform.localRotation;
    }

    void Update()
    {
        transform.localPosition = startPosition +
            Vector3.up * Mathf.Sin(Time.time * floatSpeed)
            * floatAmplitude;

        transform.localRotation =
            Quaternion.Euler(0, Time.time * rotationSpeed, 0)
            * startRotation;
    }
}
