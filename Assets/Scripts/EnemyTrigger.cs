
using UnityEngine;

public class EnemyTrigger : MonoBehaviour
{
    [SerializeField] EnemyMovement enemy;

    private bool hasTriggered = false;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !hasTriggered)
        {
            hasTriggered = true;
            enemy.StartWalking();

            Debug.Log("Enemy walking triggered!");
        }
    }
}
