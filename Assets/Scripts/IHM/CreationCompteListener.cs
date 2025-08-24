using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using System.Text.RegularExpressions;

public class CreationCompteListener : MonoBehaviour
{
    public Button creerButton, revenirButton;
    public GameObject panelMail;
    public TMP_InputField nomUtilisateurInputField, emailInputField, motDePasseInputField, confirmMdPInputField ;
    public TextMeshProUGUI  messageErreurText;

    //pour gerer l'envoie de mail de confirmation
    public Button connectButton, renvoyerButton;
    public TMP_InputField codeInputField;
    public TextMeshProUGUI codeText;

    void Start()
    {
        // Récupérer les elements à partir de la scène
        creerButton = GameObject.Find("CreerCompte").GetComponent<Button>();
        panelMail = GameObject.Find("PanelCodeEmail");
        revenirButton = GameObject.Find("Revenir").GetComponent<Button>();
        
        // Par default, le panel n'est pas visible
        panelMail.SetActive(false);

        nomUtilisateurInputField = GameObject.Find("NomUtilisateur").GetComponent<TMP_InputField>();
        emailInputField = GameObject.Find("Email").GetComponent<TMP_InputField>();
        motDePasseInputField = GameObject.Find("MotDePasse").GetComponent<TMP_InputField>();
        confirmMdPInputField = GameObject.Find("MdpConfirm").GetComponent<TMP_InputField>();
        messageErreurText = GameObject.Find("MessageErreur").GetComponent<TextMeshProUGUI >();

        connectButton = panelMail.transform.Find("SeConnecter").GetComponent<Button>();
        codeInputField = panelMail.transform.Find("InputCodeConfirm").GetComponent<TMP_InputField>();
        renvoyerButton = panelMail.transform.Find("RenvoyerCode").GetComponent<Button>();
        codeText = panelMail.transform.Find("TextCode").GetComponent<TextMeshProUGUI>();
        
        // Ajouter des écouteurs d'événements aux boutons
        creerButton.onClick.AddListener(creerButtonClick);
        revenirButton.onClick.AddListener(revenirButtonClick);

        connectButton.onClick.AddListener(connectButtonClick);
        renvoyerButton.onClick.AddListener(renvoyerButtonClick);
    }

    bool validEmail(string email)
    {
        // Expression régulière pour valider le format de l'email
        string pattern = @"^[a-zA-Z0-9._-]+@[a-zA-Z0-9._-]+\.[a-zA-Z]{2,}$";
        Regex regex = new Regex(pattern);
        return regex.IsMatch(email);
    }

    bool validPass(string password)
    {
        // Expression régulière pour valider le format du mot de passe
        string pattern = @"^(?=.*[A-Za-z])(?=.*\d)(?=.*[^A-Za-z0-9]).{8,}$";
        Regex regex = new Regex(pattern);
        return regex.IsMatch(password);
    }

    void creerButtonClick()
    {
        string nomUtilisateur = nomUtilisateurInputField.text;
        string email = emailInputField.text;
        string motDePasse = motDePasseInputField.text;
        string confirm = confirmMdPInputField.text;

        if (string.IsNullOrEmpty(nomUtilisateur) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(motDePasse) || string.IsNullOrEmpty(confirm))
        {
            // Afficher un message d'erreur si un champ est vide
            messageErreurText.text = "Veuillez remplir tous les champs.";
        }
        else if (!validEmail(email)){
            messageErreurText.text = "L'email n'est pas au bon format.";
        }
        else if (!validPass(motDePasse)){
            // Afficher un message d'erreur si le format du mot de passe est invalide
            messageErreurText.text = "Le mot de passe doit contenir au moins une lettre, un chiffre, un caractère spécial.";
        }
        else if (motDePasse != confirm){
             messageErreurText.text = "Les mots de passe ne correspondent pas.";
        }
        else if (motDePasse.Length < 8){
            // Afficher un message d'erreur si le mot de passe est trop court
            messageErreurText.text = "Le mot de passe doit avoir une longueur minimale de 8 caractères.";
        }
        else{
            // Rendre le panel visible
            panelMail.SetActive(true);
            messageErreurText.text = "";

            nomUtilisateurInputField.gameObject.SetActive(false);
            emailInputField.gameObject.SetActive(false);
            motDePasseInputField.gameObject.SetActive(false);
            confirmMdPInputField.gameObject.SetActive(false);
            creerButton.gameObject.SetActive(false);
        }
    }

    void revenirButtonClick()
    {
        // Charger la scène "Accueil" lorsque le bouton "Revenir" est cliqué
        SceneManager.LoadScene("Accueil");
    }

    void connectButtonClick()
    {
        if (!string.IsNullOrEmpty(codeInputField.text) && codeInputField.text.Length == 4) {
            // Charger la scène "ChoixPartie" lorsque le bouton "Se connecter" est cliqué
            SceneManager.LoadScene("ChoixPartie");
        } 
        else {
            codeText.text = "Code invalide.";
        }
    }

    void renvoyerButtonClick()
    {

    }
}
