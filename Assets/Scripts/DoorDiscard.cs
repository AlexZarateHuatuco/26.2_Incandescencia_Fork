using UnityEngine;

public class DoorDiscard : MonoBehaviour
{
    public PlayerPickupCollector collector;

    public void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Puerta"))
        {
            ConsumeKey();
        }
    }

    public void ConsumeKey()
    {
        Debug.Log("Llave descartada");
        collector.Consume();
    }
}