using UnityEngine;

public class RotateObject : MonoBehaviour
{
    // Швидкість обертання в градусах за секунду
    public Vector3 rotationSpeed = new Vector3(0f, 30f, 0f);

    void Update()
    {
        transform.Rotate(rotationSpeed * Time.deltaTime);
    }
}
