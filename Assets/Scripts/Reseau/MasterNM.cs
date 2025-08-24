using UnityEngine;
using Mirror;
using System.Collections;
using UnityEngine.UI;
using NSNetwork;



public class MasterNM : NetworkManager
{
    [SerializeField] private Button button;
    public override void OnStartServer()
    {
        base.OnStartServer();
        NetworkServer.RegisterHandler<CreateRoomMessage>(createLobby);
    }

    public override void OnStartClient()
    {
        base.OnStartClient();
        button.onClick.AddListener(() => {
            spawnTest();
        });
    }

    public static void spawnTest() {
        CreateRoomMessage message = new CreateRoomMessage {type = LobbyType.Public,name = ""};
        NetworkClient.Send<CreateRoomMessage>(message);
    }
    void createLobby(NetworkConnectionToClient conn, CreateRoomMessage msg) {
        bool rtn  = MasterServer.spawnServer();
        Debug.Log(rtn);
        int newport = rtn ? MasterServer.count - 1: 10000 ;
        ChangePortMessage message = new() { port = newport};
        conn.Send<ChangePortMessage>(message);
        // Faire l'appel à la BDD 
    }
    
}