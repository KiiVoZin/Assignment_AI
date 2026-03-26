using Unity.Netcode;
using UnityEngine;

public class PlayerMovement : NetworkBehaviour
{
    public float speed = 5f;

    void Update()
    {
        if (!IsOwner) return;

        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        Vector3 mouseWorld = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mouseWorld.z = 0;
        Vector3 dir = mouseWorld - transform.position;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - 90f;

        MoveServerRpc(new Vector2(h, v), angle);
    }

    [ServerRpc]
    void MoveServerRpc(Vector2 input, float rotationZ)
    {
        Vector3 pos = transform.position + new Vector3(input.x, input.y, 0) * speed * Time.deltaTime;

        if (Camera.main != null)
        {
            Vector3 min = Camera.main.ViewportToWorldPoint(Vector3.zero);
            Vector3 max = Camera.main.ViewportToWorldPoint(Vector3.one);
            pos.x = Mathf.Clamp(pos.x, min.x + 0.5f, max.x - 0.5f);
            pos.y = Mathf.Clamp(pos.y, min.y + 0.5f, max.y - 0.5f);
        }

        transform.position = pos;
        transform.rotation = Quaternion.Euler(0, 0, rotationZ);
    }
}
