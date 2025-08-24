using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class FermerPourStatistiques : MonoBehaviour
{
    public Button fermerButton;
    void Start()
    {
        fermerButton = GameObject.Find("Fermer").GetComponent<Button>();

        fermerButton.onClick.AddListener(fermerButtonClick);
    }

    void fermerButtonClick()
    {
         SceneManager.LoadScene("ChoixPartie");
    }
}
