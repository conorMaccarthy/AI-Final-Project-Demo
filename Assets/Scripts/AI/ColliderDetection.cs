using UnityEngine;

public class ColliderDetection : MonoBehaviour
{
    public SeekerBrain brain;
    public string thisCollider;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) brain.ColliderEntered(thisCollider, other.transform);
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player")) brain.ColliderExited(thisCollider, other.transform);
    }
}
