using UnityEngine;

using Unity.Netcode;
using UnityEngine.InputSystem;
using Unity.Collections;
using TMPro;
using UnityEditor;

public class Player : NetworkBehaviour
{
    private NetworkVariable<FixedString32Bytes> playerName = new NetworkVariable<FixedString32Bytes>();

    [SerializeField] private Material playerMaterial;
    [SerializeField] private Material enemyMaterial;
    [SerializeField] private float speed;

    private Rigidbody rb;

    [SerializeField] private TextMeshPro text;

    [SerializeField] private GameObject bulletPrefab;

    [SerializeField] private MeshRenderer meshRenderer;
    private Vector3 shootDirection;
    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void Start()
    {
        if (IsOwner)
        {
            meshRenderer.material = playerMaterial;
        }
        else
        {
            meshRenderer.material = enemyMaterial;
        }
    }

    public override void OnNetworkSpawn()
    {
        text.text = playerName.Value.ToString();
        playerName.OnValueChanged += (oldName, newName) =>
        {
            text.text = newName.Value.ToString();
        };
    }

    public void Setname(string name)
    {
        if (IsOwner)
        {
            SendNameToServerRpc(name);
        }
    }

    [Rpc(SendTo.Server)]
    private void SendNameToServerRpc(string pName)
    {
        playerName.Value = pName;
        SendNameToClientRpc(pName);
    }

    [Rpc(SendTo.ClientsAndHost)]
    private void SendNameToClientRpc(string pName)
    {
        text.text = pName;
    }

    private void Update()
    {
        if (IsOwner)
        {
            Vector3 direction = Vector3.zero;

            if (Keyboard.current.wKey.isPressed)
            {
                direction.z += 1;
            }
            if (Keyboard.current.sKey.isPressed)
            {
                direction.z -= 1;
            }
            if (Keyboard.current.aKey.isPressed)
            {
                direction.x -= 1;
            }
            if (Keyboard.current.dKey.isPressed)
            {
                direction.x += 1;
            }

            rb.linearVelocity = direction.normalized * speed;
            if (direction.magnitude > 0)
            {
                shootDirection = direction.normalized;
            }
            if (Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                ShootRpc(shootDirection, transform.position);
            }
        }
    }

    [Rpc(SendTo.Server)]
    private void ShootRpc(Vector3 direction, Vector3 position)
    {
        GameObject obj = Instantiate(bulletPrefab);
        obj.transform.position = position;
        obj.GetComponent<Bullet>().Init(direction, OwnerClientId);
        obj.GetComponent<NetworkObject>().Spawn();
    }
}