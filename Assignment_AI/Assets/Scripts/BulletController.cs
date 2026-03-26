using Unity.Netcode;
using UnityEngine;

public class BulletController : NetworkBehaviour
{
    public float speed = 12f;
    public ulong shooterClientId;

    void Update()
    {
        transform.position += transform.up * speed * Time.deltaTime;

        if (!IsServer) return;

        Vector3 pos = transform.position;
        Vector3 min = Camera.main.ViewportToWorldPoint(new Vector3(0, 0, 0));
        Vector3 max = Camera.main.ViewportToWorldPoint(new Vector3(1, 1, 0));

        if (pos.x < min.x || pos.x > max.x || pos.y < min.y || pos.y > max.y)
        {
            GetComponent<NetworkObject>().Despawn();
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!IsServer) return;

        if (other.CompareTag("Player"))
        {
            var hit = other.GetComponent<NetworkObject>();
            if (hit != null && hit.OwnerClientId != shooterClientId)
            {
                GameManager.Instance.AddScore(shooterClientId);
                GetComponent<NetworkObject>().Despawn();
            }
        }
    }
}
