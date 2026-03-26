using Unity.Netcode;
using UnityEngine;

public class PlayerShooting : NetworkBehaviour
{
    public GameObject bulletPrefab;
    public float fireRate = 0.3f;

    private float nextFireTime;

    void Update()
    {
        if (!IsOwner) return;

        if (Input.GetMouseButton(0) && Time.time >= nextFireTime)
        {
            nextFireTime = Time.time + fireRate;
            ShootServerRpc(transform.position, transform.rotation);
        }
    }

    [ServerRpc]
    void ShootServerRpc(Vector3 position, Quaternion rotation)
    {
        GameObject bullet = Instantiate(bulletPrefab, position, rotation);
        var bulletNet = bullet.GetComponent<NetworkObject>();
        bulletNet.Spawn();
        bullet.GetComponent<BulletController>().shooterClientId = OwnerClientId;
    }
}
