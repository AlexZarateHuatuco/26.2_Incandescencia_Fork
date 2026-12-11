using Unity.Netcode;
using UnityEngine;

public class Bullet : NetworkBehaviour
{
    private Vector3 direction;
    private Rigidbody rb;

    [SerializeField] private float speed;

    private ulong ownerId;

    public void Init(Vector3 direction, ulong ownerId)
    {
        this.direction = direction;
        this.ownerId = ownerId;
    }

    private void Start()
    {
        if (!HasAuthority)
        {
            return;
        }

        rb = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        if (!HasAuthority)
        {
            return;
        }
        rb.linearVelocity = direction * speed;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!HasAuthority)
        {
            return;
        }
        if (other.gameObject.CompareTag("Player") && other.gameObject.GetComponent<NetworkObject>().OwnerClientId != ownerId)
        {
            NetworkObject.Despawn();
        }
    }
}