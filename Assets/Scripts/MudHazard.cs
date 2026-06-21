using UnityEngine;

public class MudHazard : MonoBehaviour
{
    [Header("Mud Settings")]
    
    public float speedDivideFactor = 2f;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            var playerMove = other.GetComponent<PlayerMovement>(); 
            
            if (playerMove != null)
            {

                playerMove.forwardSpeed /= speedDivideFactor;
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            var playerMove = other.GetComponent<PlayerMovement>();
            
            if (playerMove != null)
            {

                playerMove.forwardSpeed *= speedDivideFactor;
            }
        }
    }
}