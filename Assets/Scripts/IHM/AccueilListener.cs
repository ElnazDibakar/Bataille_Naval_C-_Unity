using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class AccueilListener : MonoBehaviour
{
    public Button mdpOublieButton, connectButton, creerCompteButton, paramButton;
    public TMP_InputField nomUtilisateurInputField;
    public TMP_InputField motDePasseInputField;
    public TextMeshProUGUI  messageErreurText;

    void Start()
    {
        // Récupérer les boutons à partir de la scène
        mdpOublieButton = GameObject.Find("MdpOublie").GetComponent<Button>();
        connectButton = GameObject.Find("SeConnecter").GetComponent<Button>();
        creerCompteButton = GameObject.Find("CreerCompte").GetComponent<Button>();
        paramButton = GameObject.Find("Settings").GetComponent<Button>();

        nomUtilisateurInputField = GameObject.Find("NomUtilisateur").GetComponent<TMP_InputField>(); 
        motDePasseInputField = GameObject.Find("MotDePasse").GetComponent<TMP_InputField>();
        messageErreurText = GameObject.Find("MessageErreur").GetComponent<TextMeshProUGUI >();

        // Ajouter des écouteurs d'événements aux boutons
        mdpOublieButton.onClick.AddListener(mdpOublieButtonClick);
        connectButton.onClick.AddListener(connectButtonClick);
        creerCompteButton.onClick.AddListener(CreerCompteButtonClick);
    }

    void mdpOublieButtonClick()
    {
        // Charger la scène "MdpOublie" lorsque le bouton est cliqué
        SceneManager.LoadScene("MdpOublie");
    }

    void connectButtonClick()
    {
        string nomUtilisateur = nomUtilisateurInputField.text;
        string motDePasse = motDePasseInputField.text;

        if (string.IsNullOrEmpty(nomUtilisateur) || string.IsNullOrEmpty(motDePasse))
        {
            // Afficher un message d'erreur si un champ est vide
            messageErreurText.text = "Veuillez remplir tous les champs.";
        }
        else
        {
            // Le reste de verifications (a venir) quand connecter avec la bdd
            
            // Charger la scène "ChoixPartie" lorsque le bouton "Se connecter" est cliqué
            SceneManager.LoadScene("ChoixPartie");
        }
    }

    void CreerCompteButtonClick()
    {
        // Charger la scène "CreerCompte" lorsque le bouton "Créer un compte" est cliqué
        SceneManager.LoadScene("CreationCompte");
    }
}


