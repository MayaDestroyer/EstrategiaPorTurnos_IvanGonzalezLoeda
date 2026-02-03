using UnityEngine;

public class DestinationMarker : MonoBehaviour
{
    public float bobSpeed = 2f;
    public float bobHeight = 0.1f;

    Vector3 basePos;
    void Start() { basePos = transform.position; }
    void Update()
    {
        transform.position = basePos + Vector3.up * (Mathf.Sin(Time.time * bobSpeed) * bobHeight);
        transform.Rotate(Vector3.up, 90f * Time.deltaTime, Space.World);
    }
}
