using Unity.Netcode;
using UnityEngine;

public class GameManager : NetworkBehaviour
{
    public static GameManager Instance;

    public NetworkVariable<int> player1Score = new NetworkVariable<int>(
        0, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

    public NetworkVariable<int> player2Score = new NetworkVariable<int>(
        0, NetworkVariableReadPermission.Everyone, NetworkVariableWritePermission.Server);

    void Awake()
    {
        Instance = this;
    }

    public void AddScore(ulong scoringClientId)
    {
        if (!IsServer) return;

        var clients = NetworkManager.Singleton.ConnectedClientsIds;
        if (clients.Count < 2) return;

        if (scoringClientId == clients[0])
            player1Score.Value++;
        else
            player2Score.Value++;
    }
}
