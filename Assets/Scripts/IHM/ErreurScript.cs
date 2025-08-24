using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class ErreurScript : MonoBehaviour
{
    public Button revenirButton;
    void Start()
    {
        revenirButton = GameObject.Find("Revenir").GetComponent<Button>();

        revenirButton.onClick.AddListener(revenirButtonClick);
    }

    void revenirButtonClick()
    {
        SceneManager.LoadScene("Accueil");
    }
}
