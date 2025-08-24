using System;
using System.Collections;
using System.Collections.Generic;
using kcp2k;
using UnityEngine;
using NSNetwork;

public class CustomKCP : KcpTransport
{
    protected override void Awake()
        {
            // logging
            //   Log.Info should use Debug.Log if enabled, or nothing otherwise
            //   (don't want to spam the console on headless servers)
            if (debugLog)
                Log.Info = Debug.Log;
            else
                Log.Info = _ => {};
            Log.Warning = Debug.LogWarning;
            Log.Error = Debug.LogError;
            Lobby lobby;
            
            String[] argv = Environment.GetCommandLineArgs();
            if(argv.Length == 2 ||argv.Length == 6 ){
            Debug.Log("Arg Port is : " + argv[1]);
            port = ushort.Parse(argv[1]);
            String name = (argv.Length == 2) ? "" : argv[2];
            String password = (argv.Length == 2) ? "" : argv[4];

            Debug.Log("Password is : " + password);
            lobby = GetComponent<Lobby>();
            lobby.Port = port;
            lobby.Name = name;
            lobby.Password = password;
            }
           // create config from serialized settings
            config = new KcpConfig(DualMode, RecvBufferSize, SendBufferSize, MTU, NoDelay, Interval, FastResend, CongestionWindow, SendWindowSize, ReceiveWindowSize, Timeout, MaxRetransmit);
            
            // client (NonAlloc version is not necessary anymore)
            client = new KcpClient(
                () => OnClientConnected.Invoke(),
                (message, channel) => OnClientDataReceived.Invoke(message, FromKcpChannel(channel)),
                () => OnClientDisconnected?.Invoke(), // may be null in StopHost(): https://github.com/MirrorNetworking/Mirror/issues/3708
                (error, reason) => OnClientError.Invoke(ToTransportError(error), reason),
                config
            );

            // server
            server = new KcpServer(
                (connectionId) => OnServerConnected.Invoke(connectionId),
                (connectionId, message, channel) => OnServerDataReceived.Invoke(connectionId, message, FromKcpChannel(channel)),
                (connectionId) => OnServerDisconnected.Invoke(connectionId),
                (connectionId, error, reason) => OnServerError.Invoke(connectionId, ToTransportError(error), reason),
                config
            );

            if (statisticsLog)
                InvokeRepeating(nameof(OnLogStatistics), 1, 1);

            Log.Info("KcpTransport initialized!");
        }
}
