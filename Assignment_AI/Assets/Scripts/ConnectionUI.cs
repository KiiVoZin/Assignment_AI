using Unity.Netcode;
using UnityEngine;

public class ConnectionUI : MonoBehaviour
{
    public GameObject panel;

    public void StartHost()
    {
        NetworkManager.Singleton.StartHost();
        panel.SetActive(false);
    }

    public void StartClient()
    {
        NetworkManager.Singleton.StartClient();
        panel.SetActive(false);
    }
}
