using Unity.Netcode;
using UnityEngine;

public class PlayerMovement : NetworkBehaviour
{
    public override void OnNetworkSpawn()
    {

        if (IsOwner)
        {
            transform.position = new Vector3(OwnerClientId * 2, 1, 0);
        }
    }

    void Update()
    {

        if (!IsOwner) return;

        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");
        Vector3 move = new Vector3(moveX, 0, moveZ);
        transform.position += move * Time.deltaTime * 5f;
    }
}