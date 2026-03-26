using Unity.Netcode;
using UnityEngine;
using TMPro;

public class ChatManager : NetworkBehaviour
{
    public static ChatManager Instance;

    public TMP_InputField inputField;
    public TMP_Text chatLog;

    private string fullLog = "";

    void Awake()
    {
        Instance = this;
    }

    void Update()
    {
        if (!IsSpawned) return;
        if (Input.GetKeyDown(KeyCode.Return) && inputField.text.Trim() != "")
        {
            string msg = inputField.text.Trim();
            inputField.text = "";
            SendChatServerRpc(NetworkManager.Singleton.LocalClientId, msg);
        }
    }

    [ServerRpc(RequireOwnership = false)]
    void SendChatServerRpc(ulong senderId, string message)
    {
        BroadcastChatClientRpc($"Player {senderId + 1}: {message}");
    }

    [ClientRpc]
    void BroadcastChatClientRpc(string message)
    {
        fullLog += message + "\n";
        chatLog.text = fullLog;
    }
}
