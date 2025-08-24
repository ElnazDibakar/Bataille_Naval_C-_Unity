using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Mirror;

namespace NSNetwork {
public enum LobbyType
{
    Private,
    Public
}

public struct ChangePortMessage : NetworkMessage 
{
    public int port;
}

public struct ReloadMessage : NetworkMessage
{
    public bool test; // Should always be true, else invalid packet 
}

public struct CreateRoomMessage : NetworkMessage 
{
    public LobbyType type;
    public string name; 

}

}