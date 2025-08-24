using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PartiesJoinablesListener : MonoBehaviour
{
    public Button retourButton, priveeButton, publiqueButton;
    public GameObject buttonPanel;
    public List<Button> publicButtons = new List<Button>();
    public List<Button> privateButtons = new List<Button>();
    void Start()
    {
        // Récupérer les elements à partir de la scène
        retourButton = GameObject.Find("RetourConnexion").GetComponent<Button>();
        priveeButton = GameObject.Find("ButtonPrivee").GetComponent<Button>();
        publiqueButton = GameObject.Find("ButtonPublique").GetComponent<Button>();
        buttonPanel = GameObject.Find("PanelParties");

        // Parcourir tous les enfants du panel de boutons
        foreach (Transform child in buttonPanel.transform)
        {
            Button button = child.GetComponent<Button>();

            if (button != null)
            {
                // Vérifier l'image du bouton
                Transform buttonTransform = button.transform;
                Image buttonImage = buttonTransform.GetChild(0).GetComponent<Image>();

                if (buttonImage != null)
                {
                    // Vérifier le nom de l'image
                    if (buttonImage.sprite.name == "cadenas_rouge")
                    {
                        // Si cadenas rouge, ajouter le bouton à la liste des boutons privés
                        privateButtons.Add(button);
                    }
                    else if (buttonImage.sprite.name == "cadenas_vert")
                    {
                        // Si cadenas vert, ajouter le bouton à la liste des boutons publics
                        publicButtons.Add(button);
                    }
                }
            }
        }

        // Ajouter des écouteurs d'événements aux boutons
        retourButton.onClick.AddListener(retourButtonClick);
        publiqueButton.onClick.AddListener(showPublicButtons);
        priveeButton.onClick.AddListener(showPrivateButtons);
    }

     public void showPublicButtons()
    {
        foreach (var button in publicButtons)
        {
            button.gameObject.SetActive(true);
        }

        foreach (var button in privateButtons)
        {
            button.gameObject.SetActive(false);
        }

    }

    public void showPrivateButtons()
    {
        foreach (var button in publicButtons)
        {
            button.gameObject.SetActive(false);
        }

        foreach (var button in privateButtons)
        {
            button.gameObject.SetActive(true);
        }
    }

    void retourButtonClick()
    {
        // Charger la scène "ChoixPartie" lorsque le bouton "Retourner" est cliqué
        SceneManager.LoadScene("ChoixPartie");
    }
}

