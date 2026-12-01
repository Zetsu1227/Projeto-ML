using System.Collections.Generic;
using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{

    [Header("Effect")]
    public GameObject particlePrefab;


    void OnCollisionEnter(Collision collision)
    {
        //Colis�o com o ch�o
        if (collision.gameObject.CompareTag("Ground"))
        {
            Destroy(gameObject);
            SpawnEffect(transform.position);
        }

        //Colis�o com o player
        if (collision.gameObject.CompareTag("Player"))
            Destroy(gameObject);

    }

    void SpawnEffect(Vector3 position)
    {
        // Instantiate the prefab at the target position
        if(particlePrefab != null)
            Instantiate(particlePrefab, position, Quaternion.identity);
    }
}
