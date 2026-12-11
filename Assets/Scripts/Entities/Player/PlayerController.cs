using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private CinemachineCamera cmCamera;
    [SerializeField] private CinemachineInputAxisController cmiac;
    [SerializeField] private PlayerHealth healthManager;
    [SerializeField] private PlayerMovement movementManager;
    [SerializeField] private PlayerAim aimManager;
    [SerializeField] private PlayerSelfLight selfLight;

    private bool healthStatus;

    public bool IsAlive => healthManager.IsAlive;

    public bool MovementActive
    {
        get => movementManager.ControllerEnabled;
        set
        {
            movementManager.ControllerEnabled = value;
        }
    }

    public bool IsHeadLightOn => selfLight.IsOn;

    private void Awake()
    {
        healthStatus = healthManager.IsAlive;
    }

    private void Update()
    {
        if (healthStatus && !healthManager.IsAlive)
        {
            Debug.Log("Y... murió!");
            cmCamera.Follow = null;
            cmCamera.LookAt = null;
            cmiac.enabled = false;

            healthStatus = false;

            Destroy(gameObject);

            SceneManager.LoadScene("GameOver");
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        // Debug.Log($"Tag: {collision.gameObject.tag}");
        if (collision.gameObject.CompareTag("GiantMoth"))
        {
            healthManager.TakeDamage(1);
        }
    }

	private void OnTriggerEnter(Collider other)
	{
        // ...
        Debug.Log($"Tag: {other.tag}");
        if (other.CompareTag("GiantMoth"))
		{
			healthManager.TakeDamage(1);
		}
	}
}
