using System.IO;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Diagnostics;
using System;

public class MasterServer : MonoBehaviour
{
    [SerializeField]private TMP_InputField text;
    public static int count = 10001;

    // Server Path en fonction de l'env
    private static String path = ((Application.isEditor) ? Application.dataPath+@"\..\Build" : Directory.GetCurrentDirectory() + @"\..") + @"\ServerBuild\Server.exe"; 
    private Button button;
    public MasterServer() {
    }

    void Start() {
        button = GetComponent<Button>();
        button.onClick.AddListener(() => {
            int port = int.Parse(text.text);
            UnityEngine.Debug.Log("Starting server on port : " + port);
            int currentCount = count;
            count = port;
            spawnServer();
            count = currentCount;
        });
    }

    public static bool spawnServer() {
        try {
            System.Diagnostics.Process newServer = new System.Diagnostics.Process();
            newServer.StartInfo.FileName = path;
            newServer.StartInfo.Arguments = count.ToString(); 
            newServer.StartInfo.UseShellExecute = true;
            newServer.Start();
            count++;
            return true;
        } catch (Exception e) {
            UnityEngine.Debug.Log(e);
            return false;
        }
    }
}
