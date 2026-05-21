using UnityEngine;

public class FloatingKey : MonoBehaviour
{
    public float floatSpeed = 2f;
    public float floatHeight = 0.3f;
    public float rotateSpeed = 80f;

    private Vector3 startPos;

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        // Floating up/down
        float newY = Mathf.Sin(Time.time * floatSpeed) * floatHeight;
        transform.position = startPos + new Vector3(0, newY, 0);

        // Rotation
        transform.Rotate(Vector3.up * rotateSpeed * Time.deltaTime, Space.World);
    }
}