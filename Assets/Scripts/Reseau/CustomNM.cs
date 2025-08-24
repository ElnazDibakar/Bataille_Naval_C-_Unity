using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Mirror;
using UnityEngine.UI;
using NSNetwork;
using kcp2k;

public class CustomNM : NetworkRoomManager
{

    [SerializeField] Button button;
    public KcpTransport changeTransport;
    public override void OnStartClient()
    {
        base.OnStartClient();
        button.onClick.AddListener(() => {
            MasterNM.spawnTest();
        });
        NetworkClient.RegisterHandler<ChangePortMessage>(changePort);
    }

    public override void OnClientConnect()
    {
        base.OnClientConnect();
        Debug.Log("Connected");
    }

    public IEnumerator Wait() {
        yield return new WaitForSeconds(2);
        StartClient();
    }
    public override void OnClientDisconnect()
    {
        base.OnClientDisconnect();
        StartCoroutine(Wait());
    }

    void changePort(ChangePortMessage message) {
        StopClient();
        changeTransport = (KcpTransport)this.transport;
        changeTransport.port = (ushort)message.port;
        this.transport = changeTransport;
        StartCoroutine(Wait());
    }
}
