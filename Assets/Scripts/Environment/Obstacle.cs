using UnityEngine;
using UnityEngine.Serialization;

public class Obstacle : MonoBehaviour
{
    [Header("Movement")]
    public float fallSpeed = 1.2f;

    [Header("Reward")]
    [FormerlySerializedAs("recompensa")]
    public int reward = 0;

    // Move o obstáculo para baixo a cada quadro.
    private void Update()
    {
        transform.Translate(Vector3.down * fallSpeed * Time.deltaTime);
    }

    public int GetReward()
    {
        return reward;
    }
}
