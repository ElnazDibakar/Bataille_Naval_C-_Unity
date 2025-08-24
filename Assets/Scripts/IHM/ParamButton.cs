using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class ParamButton : MonoBehaviour
{
    public Button paramButton, exitButton;
    public GameObject paramPanel, backgroundPanel;

    void Start()
    {
        // Récupérer les elements à partir de la scène
        paramButton = GameObject.Find("Settings").GetComponent<Button>();
        paramPanel = GameObject.Find("PanelSettings");
        backgroundPanel = GameObject.Find("Panel");
        exitButton = paramPanel.transform.Find("Exit").GetComponent<Button>();

        paramPanel.SetActive(false);
        backgroundPanel.SetActive(false);

        // Ajouter d'écouteurs d'événements aux boutons
        paramButton.onClick.AddListener(parametresButtonClick);
        exitButton.onClick.AddListener(exitButtonClick);
        
    }

    void parametresButtonClick()
    {
       paramPanel.SetActive(true);
       backgroundPanel.SetActive(true);
    }

    void exitButtonClick()
    {
        paramPanel.SetActive(false);
        backgroundPanel.SetActive(false);
    }

}
