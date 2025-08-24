using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class ChoixPartieListener : MonoBehaviour
{
    public Button rejoindreButton;
    public Button creerPartieButton;
    public Button deconnectButton;


    void Start()
    {
        // Récupérer les boutons à partir de la scène
        rejoindreButton = GameObject.Find("Rejoindre").GetComponent<Button>();
        creerPartieButton = GameObject.Find("CreerPartie").GetComponent<Button>();
        deconnectButton = GameObject.Find("SeDeconnecter").GetComponent<Button>();

        // Ajouter des écouteurs d'événements aux boutons
        rejoindreButton.onClick.AddListener(rejoindreButtonClick);
        creerPartieButton.onClick.AddListener(creerPartieButtonClick);
        deconnectButton.onClick.AddListener(deconnectButtonClick);
    }

    void rejoindreButtonClick()
    {
        // Charger la scène "PartiesJoinables" lorsque le bouton "Rejoindre une partie" est cliqué
        SceneManager.LoadScene("PartiesJoignables");
    }

    void creerPartieButtonClick()
    {
        // Charger la scène "CreerPartie" lorsque le bouton "Créer une partie" est cliqué
        SceneManager.LoadScene("CreerPartie");
    }

    void deconnectButtonClick()
    {
        // Charger la scène "Accueil" lorsque le bouton "Se déconnecter" est cliqué
        SceneManager.LoadScene("Deconnexion");
    }
}
