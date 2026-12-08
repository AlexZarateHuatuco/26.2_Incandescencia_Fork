using UnityEngine;

public class DoorDiscard : MonoBehaviour
{
    public PlayerPickupCollector collector;

    /*
    public void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Puerta"))
        {
            ConsumeKey();
        }
    }
    */

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.gameObject.CompareTag("Puerta"))
            ConsumeKey();
    }

    public void ConsumeKey()
    {
        if (collector.Consume())
            Debug.Log("==================== PIEZA DESCARTADA ====================");
        else
            Debug.Log("================ NO SE CONSUMIÓ NADA ================");
    }
}