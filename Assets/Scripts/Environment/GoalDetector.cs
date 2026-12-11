using UnityEngine;
using UnityEngine.Events;

public class GoalDetector : MonoBehaviour
{
    public UnityEvent actionOnCollide;

    private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player"))
			actionOnCollide?.Invoke();
	}

    /*
    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.gameObject.CompareTag("Player"))
            actionOnCollide?.Invoke();
    }
    */
}
