using UnityEngine;

public class RotateObstacle : MonoBehaviour
{
    public float rotateSpeed = 20.0f;

    // Gira o obstáculo a cada quadro.
    void Update()
    {
        transform.Rotate(Vector3.up, Time.deltaTime * rotateSpeed * 10);
    }
}
