using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class InstagramFacebookButton : MonoBehaviour
{
    public Button instagramButton;
    public Button facebookButton;
    
    void Start()
    {
        // Récupérer les boutons à partir de la scène
        instagramButton = GameObject.Find("Instagram").GetComponent<Button>();
        facebookButton = GameObject.Find("Facebook").GetComponent<Button>();

        // Ajouter d'écouteurs d'événements aux boutons
        instagramButton.onClick.AddListener(instagramButtonClick);
        facebookButton.onClick.AddListener(facebookButtonClick);
        

    }

    void instagramButtonClick()
    {
        // Ouvrir le compte Instagram lorsque le bouton avec l'icône Instagram est cliqué
        Application.OpenURL("https://www.instagram.com/naval_skirmish?igsh=MW56NXFlY2E2eXpjaA==");
    }

    void facebookButtonClick()
    {
        // Ouvrir le compte Instagram lorsque le bouton avec l'icône Instagram est cliqué
        Application.OpenURL("https://www.facebook.com/profile.php?id=61557938510587");
    }

}
