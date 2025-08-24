using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class ScriptTemporaireSurAlpha : MonoBehaviour
{
    public Button plateauButton1, plateauButton2;
    void Start()
    {
        plateauButton1 = GameObject.Find("Partie1").GetComponent<Button>();

        plateauButton1.onClick.AddListener(plateauButtonClick);
    }

    void plateauButtonClick()
    {
        SceneManager.LoadScene("Plateau");
    }
}
