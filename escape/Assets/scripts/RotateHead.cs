using UnityEngine;

public class RotateHead : MonoBehaviour
{
    public float rotationSpeed = 60f;
    public bool tersDon;

    void Update()
    {
        float direction = tersDon ? -1f : 1f;

        transform.Rotate(Vector3.right * rotationSpeed * direction * Time.deltaTime);
    }
}