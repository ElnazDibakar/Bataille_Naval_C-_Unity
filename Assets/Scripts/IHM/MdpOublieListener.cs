using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using System.Text.RegularExpressions;

public class MdpOublieListener : MonoBehaviour
{
    public Button retourConnexionButton, reinitButton;
    public TMP_InputField emailInput;
    public TextMeshProUGUI messageText;
    
    void Start()
    {
        // Récupérer les boutons à partir de la scène
        retourConnexionButton = GameObject.Find("Revenir").GetComponent<Button>();
        reinitButton = GameObject.Find("Reinitialiser").GetComponent<Button>();
        emailInput = GameObject.Find("Email").GetComponent<TMP_InputField>();
        messageText = GameObject.Find("TextEmail").GetComponent<TextMeshProUGUI>();

        // Ajouter des écouteurs d'événements aux boutons
        retourConnexionButton.onClick.AddListener(retourConnexionButtonClick);
        reinitButton.onClick.AddListener(reinitButtonClick);
    }

    bool validEmail(string email)
    {
        // Expression régulière pour valider le format de l'email
        string pattern = @"^[a-zA-Z0-9._-]+@[a-zA-Z0-9._-]+\.[a-zA-Z]{2,}$";
        Regex regex = new Regex(pattern);
        return regex.IsMatch(email);
    }

    void retourConnexionButtonClick()
    {
        // Charger la scène "Accueil" lorsque le bouton "Revenir" est cliqué
        SceneManager.LoadScene("Accueil");
    }

    void reinitButtonClick(){
        if(!validEmail(emailInput.text)){
            Color rouge = Color.red;
            messageText.color = rouge;
        } 
        // else {

        // }
    }

}
