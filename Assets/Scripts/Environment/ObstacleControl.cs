using UnityEngine;

public class Obstacle : MonoBehaviour
{
    [Header("Movement")]
    public float fallSpeed = 1.2f;

    [Header("Reward")]
    public int recompensa = 0;

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector3.down * fallSpeed * Time.deltaTime);
    }

    public int GetRecompensa()
    { return recompensa; }
}
