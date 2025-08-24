using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class DeconnexionListener : MonoBehaviour
{
    public Button ouiButton;
    public Button nonButton;
    void Start()
    {
        // Récupérer les boutons à partir de la scène
        ouiButton = GameObject.Find("OUI").GetComponent<Button>();
        nonButton = GameObject.Find("NON").GetComponent<Button>();

        // Ajouter des écouteurs d'événements aux boutons
        ouiButton.onClick.AddListener(ouiButtonClick);
        nonButton.onClick.AddListener(nonButtonClick);
    }

    void ouiButtonClick()
    {
        // Charger la scène "Accueil" lorsque le bouton "OUI" est cliqué
        SceneManager.LoadScene("Accueil");
    }

    void nonButtonClick()
    {
        // Charger la scène "ChoixPartie" lorsque le bouton "NON" est cliqué
        SceneManager.LoadScene("ChoixPartie");
    }
}
