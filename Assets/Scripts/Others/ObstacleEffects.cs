using UnityEngine;

public class ObstacleEffects : MonoBehaviour
{
    [Header("Effect")]
    public GameObject particlePrefab;

    private void OnCollisionEnter(Collision collision)
    {
        // Destrói o obstáculo e cria partículas ao colidir com o chão.
        if (collision.gameObject.CompareTag("Ground"))
        {
            Destroy(gameObject);
            SpawnEffect(transform.position);
        }

        // Destrói o obstáculo ao colidir com o jogador.
        if (collision.gameObject.CompareTag("Player"))
            Destroy(gameObject);
    }

    private void SpawnEffect(Vector3 position)
    {
        if (particlePrefab != null)
            Instantiate(particlePrefab, position, Quaternion.identity);
    }
}
