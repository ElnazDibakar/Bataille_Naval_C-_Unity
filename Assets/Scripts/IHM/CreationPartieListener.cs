using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using System.Text.RegularExpressions;

public class CreationPartieListener : MonoBehaviour
{
    public Button validerButton, revenirButton;
    public TMP_InputField nomPartieInput, passInput;
    public TextMeshProUGUI message;
    
    void Start()
    {
        // Récupérer le bouton à partir de la scène
        validerButton = GameObject.Find("Valider").GetComponent<Button>();
        nomPartieInput = GameObject.Find("NomPartie").GetComponent<TMP_InputField>();
        passInput = GameObject.Find("MotDePasse").GetComponent<TMP_InputField>();
        revenirButton = GameObject.Find("Revenir").GetComponent<Button>();
        message = GameObject.Find("Message").GetComponent<TextMeshProUGUI>();

        // Ajouter des écouteurs d'événements aux boutons
        validerButton.onClick.AddListener(validerButtonClick);
        revenirButton.onClick.AddListener(revenirButtonClick);
    }

    void revenirButtonClick()
    {
        // Charger la scène "ChoixPartie" lorsque le bouton "Revenir" est cliqué
        SceneManager.LoadScene("ChoixPartie");
    }

    void validerButtonClick()
    {
        
        if (!string.IsNullOrEmpty(nomPartieInput.text)){
            // Charger le plateau de jeu lorsque le bouton "Valider" est cliqué
            SceneManager.LoadScene("Plateau");
        } else {
            message.text = "Veuillez choisir un nom de partie";
            message.color = Color.red;
        }

        if(!Regex.IsMatch(passInput.text, @"^[a-zA-Z0-9]+$")){
            return;
        }
    }
}
