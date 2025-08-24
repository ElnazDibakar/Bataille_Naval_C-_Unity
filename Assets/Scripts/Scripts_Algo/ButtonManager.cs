using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;



public class ButtonManager : MonoBehaviour
{
    //definition des boutons et des differents elements utilises
    public Button rulesButton;
    public GridManager gridManager;
    public GameManager gameManager;

    public Button returnButton;
    public Button positionnementButton;
    public Button jeuButton;
    public Button checkButton;
    public Button shootButton;

    public GameObject canvasButton;

    
    public GameObject panel;
    public GameObject textRulesAccueil;
    public GameObject textRulesPosition;
    public GameObject textRulesGames;

    public GameObject PlaneCanvas;

    [SerializeField] private Transform cam1, cam2;
    private bool isPhase1 = true;
    //definition des bateaux 
    Ship bateau2;
    Ship bateau31;
    Ship bateau32;
    Ship bateau4;
    Ship bateau5;

    void Start()
    {
        //Je desactive la camera 2 qui sera utile pour la phase 2
        cam2.gameObject.SetActive(false);

        //initialisation des bateaux
        initShips();
        // Recuperer les boutons a partir de la scene
        rulesButton = GameObject.Find("ButtonRules").GetComponent<Button>();
        checkButton = GameObject.Find("ButtonCheck").GetComponent<Button>();

        //Boutons dans le panel des regles
        returnButton = GameObject.Find("ButtonReturn").GetComponent<Button>();
        positionnementButton = GameObject.Find("ButtonPositionnement").GetComponent<Button>();
        jeuButton = GameObject.Find("ButtonJeu").GetComponent<Button>();
        shootButton = GameObject.Find("ButtonTir").GetComponent<Button>();


        // Ajouter des ecouteurs d'evenements aux boutons
        rulesButton.onClick.AddListener(rulesButtononClick);
        checkButton.onClick.AddListener(checkButtononClick);

        returnButton.onClick.AddListener(returnButtononClick);
        positionnementButton.onClick.AddListener(positionnementButtononClick);
        jeuButton.onClick.AddListener(jeuButtononClick);
        shootButton.onClick.AddListener(shootButtononClick);

        panel.SetActive(false);
        PlaneCanvas.SetActive(false);
        shootButton.gameObject.SetActive(false);
        gameManager = FindObjectOfType<GameManager>();

    }

    //Methode appele au click sur le bouton regles
    void rulesButtononClick()
    {
        if (isPhase1)
        {
            offDraggable();
        }


        //On affiche le panel des regles des que l'on clique sur le bouton regle
        panel.SetActive(true);
        PlaneCanvas.SetActive(true);

        //Affichage des differentes regles
        textRulesPosition.SetActive(false);
        textRulesGames.SetActive(false);
        canvasButton.SetActive(false);
        //Affichage des regles d'accueil
        textRulesAccueil.SetActive(true);
    }

    //Methode appele au click sur le bouton Valider
    void checkButtononClick()
    {
        offDraggable();
        //Je desactive la camera 1 
        cam1.gameObject.SetActive(false);
        //J'active la camera 2 qui sera utile pour la phase 2
        cam2.gameObject.SetActive(true);
        isPhase1 = false;
        checkButton.gameObject.SetActive(false);
        shootButton.gameObject.SetActive(true);
        SetGrid() ; 
        gameManager.initgridPlayer() ;
        gameManager.decideStartingPlayer();
    }

    void SetGrid()
    {
       gridManager = FindObjectOfType<GridManager>();
       gridManager.setAdverse(gridManager.getGrid()) ;
       // gridManager.getGrid();
    }


    //Methode appele au click sur le bouton retour depuis le panneau regle
    void returnButtononClick()
    {
        if (isPhase1)
        {
            onDraggable();
        }
        //On ferme le panel 
        panel.SetActive(false);

        //On reactive les boutons desactives
        canvasButton.SetActive(true);

        //On enleve le plane
        PlaneCanvas.SetActive(false);
    }

    //Methode appelee au click sur la pancarte positionnement depuis le panneau regle
    void positionnementButtononClick()
    {
        textRulesAccueil.SetActive(false);
        textRulesGames.SetActive(false);

        textRulesPosition.SetActive(true);
   
    }

    //Methode appelee au click sur la pancarte Tour de jeu depuis le panneau regle
    void jeuButtononClick()
    {
        textRulesAccueil.SetActive(false);
        textRulesPosition.SetActive(false);
        textRulesGames.SetActive(true);
    }

    void shootButtononClick()
    {
        GameObject croix = GameObject.Find("Croix(Clone)") ; 
        Tile tile = GameObject.Find("Tile "+(int)croix.transform.position.x+" "+(int)croix.transform.position.y +" 15 ").GetComponent<Tile>() ;
        gameManager.fire(tile.coordTile()); 
    }

    //Initialisation des bateaux
    void initShips()
    {
        bateau2 = GameObject.Find("Bateau 2").GetComponent<Ship>();    
        bateau31 = GameObject.Find("SousMarin 3").GetComponent<Ship>();
        bateau32 = GameObject.Find("ContreTorpilleur 3").GetComponent<Ship>();
        bateau4 = GameObject.Find("Croiseur 4").GetComponent<Ship>();
        bateau5 = GameObject.Find("PorteAvion 5").GetComponent<Ship>();
    }

    //Bool qui teste si tous les ship sont places
    bool AllShipsPlaced()
    {
        return gameManager.allShipsPlaced() ;
    }

    //Methode qui active le Drag&Drop sur tous les bateaux 
    void onDraggable()
    {
        GameObject.Find("Bateau 2").GetComponent<DragAndDrop>().isDraggable = true;
        GameObject.Find("SousMarin 3").GetComponent<DragAndDrop>().isDraggable = true;
        GameObject.Find("ContreTorpilleur 3").GetComponent<DragAndDrop>().isDraggable = true;
        GameObject.Find("Croiseur 4").GetComponent<DragAndDrop>().isDraggable = true;
        GameObject.Find("PorteAvion 5").GetComponent<DragAndDrop>().isDraggable = true;
        
    }

    //Methode qui desactive le Drag&Drop sur tous les bateaux 
    void offDraggable()
    {
        GameObject.Find("Bateau 2").GetComponent<DragAndDrop>().isDraggable = false;
        GameObject.Find("SousMarin 3").GetComponent<DragAndDrop>().isDraggable = false;
        GameObject.Find("ContreTorpilleur 3").GetComponent<DragAndDrop>().isDraggable = false;
        GameObject.Find("Croiseur 4").GetComponent<DragAndDrop>().isDraggable = false;
        GameObject.Find("PorteAvion 5").GetComponent<DragAndDrop>().isDraggable = false;

    }

    //Methode Update qui teste si les bateaux sont bien places
    //Si oui elle affiche le bouton Valider sinon rien
    void Update()
    {
        if (isPhase1)
        {
            if (AllShipsPlaced())
            {
                ShowCheckButton();
            }
            else
            {
                HideCheckButton();
            }
        }
    }

    //Methode qui cache le bouton Valider
    void HideCheckButton()
    {
        checkButton.enabled = false;
        checkButton.gameObject.SetActive(false);
    }

    //Methode qui affiche le bouton Valider
    void ShowCheckButton()
    {
        checkButton.enabled = true;
        checkButton.gameObject.SetActive(true);
    }
}
