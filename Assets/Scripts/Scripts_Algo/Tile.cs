using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using Org.BouncyCastle.Asn1.Ocsp;
using System.Linq;

/*Dans la classe Tile on a deja plusieurs methodes
 * Methode init pour initialiser le materiau comme dans dock et boat.
 * Methode CoordTile pour afficher les coordonnées des que l'on clique sur une case
 * Les methodes OnMouse... sont des methodes qui interagissent avec la souris.
 */
public class Tile : MonoBehaviour
{
    [SerializeField] public Color baseColor,secondColor, onMouseColor,cibleColor, tamponColor;
    [SerializeField] private GameObject highlight;
    [SerializeField] public GameObject prefabCroix, prefabCercle;
    public GameObject croix2 ; 
    public int indicetir = 0;
    bool tileToFire ;
    public bool ShootDone ; 
    public GridManager gridManager ; 
    public GameManager gameManager;
     
    public MeshRenderer meshRenderer;

    void Start()
    {
        ShootDone = false ; 
        tileToFire = false ; 
        // Obtenez ou ajoutez un composant MeshRenderer
        meshRenderer = GetComponent<MeshRenderer>();
        if (meshRenderer == null)
        {
            // Ajoutez un composant MeshRenderer s'il n'en a pas encore un
            meshRenderer = gameObject.AddComponent<MeshRenderer>();
        }

        // Initialiser la couleur en fonction de la condition
        init();
    }

    void Update()
    {
        gridManager = FindObjectOfType<GridManager>();
        gameManager = FindObjectOfType<GameManager>();
    }

    public void init()
    {

        croix2 = GameObject.Find("CroixDef"); 

        // Obtenez ou ajoutez un composant MeshRenderer (au cas ou il serait nul a ce stade)
        if (meshRenderer == null)
        {
            meshRenderer = GetComponent<MeshRenderer>();
            if (meshRenderer == null)
            {
                // Ajoutez un composant MeshRenderer s'il n'en a pas encore un
                meshRenderer = gameObject.AddComponent<MeshRenderer>();
            }
        }

        // Vérifiez si le composant MeshRenderer a ete trouve
        if (meshRenderer != null)
        {

            // Vérifie si la tuile appartient à la grille adverse
            if (transform.parent != null && transform.parent.name == "GrilleAdverse")
            {
                meshRenderer.material.color = secondColor;
            }
            else
            {
                meshRenderer.material.color = baseColor;
            }
        }
        else
        {
            Debug.LogError("MeshRenderer is null in Tile.Init. Make sure it's properly initialized.");
        }
    }

    /// <summary>
    /// Méthode appelée lorsque la souris entre dans la zone d'une tuile et met la couleur de la tuile en surbrillance
    /// </summary>
    void OnMouseEnter()
    {
        if(!ShootDone)
        {
            //On met en tampon la couleur de base bleu
            tamponColor = meshRenderer.material.color;
            //On met en couleur noire 
            meshRenderer.material.color = onMouseColor;
        }
    }

    /// <summary>
    /// Méthode appelée lorsque la souris quitte la zone de la tuile. Elle restaure la couleur de la tuile à 
    /// sa couleur initiale
    /// </summary>
    void OnMouseExit()
    {
        if (meshRenderer.material.color != cibleColor)
        {
            meshRenderer.material.color = tamponColor;
        }
       
    }

    /// <summary>
    /// Méthode appelée lorsqu'un clic de souris est detecté sur une tuile
    /// Si le clic est sur la grille de l'adversaire et que la tuile n'a pas déjà été tiré, on effectue le tir
    /// </summary>
    void OnMouseDown()
    {
        //on ne pas retirer sur une tuile déjà touchée
        if(ShootDone)
        {
            return ;
        }
        resetGrid() ; 
        //Si on est sur la grille 2
        if (transform.parent != null && transform.parent.name == "GrilleAdverse")
        {
            ShootDone = true;
            //On remplace la couleur par le rouge 
            gestionTir();
        }
    }

    void gestionTir()
    { 
        //Debug.Log(transform.position);
        Vector3 coordonees = transform.position + new Vector3(0, 0, -0.5f);

        //boutonTir.onClick.AddListener(() => buttonTirClicked(coordonees));

        this.prefabCroix.SetActive(true) ;            
        var spawnedCroix = Instantiate(prefabCroix, coordonees, Quaternion.Euler(90, 0, 0));
        meshRenderer.material.color = cibleColor;
        tileToFire = true ; 
    }

    /*
    int buttonTirClicked (Vector3 coordonees)
    {
        //On envoie les coord au serveur quand le bouton est cliqué
        //

        //En fonction de la réponse serveur au modifie l'indice tir
        //

        return indicetir;
    }
    */

    public Vector2 coordTile()
    {
        // Récupérer les coordonnées du nom de la tuile
        string[] nameParts = gameObject.name.Split(' ');

        if (nameParts.Length >= 3)
        {
            // Récupérer les coordonnées x, y,
            float x = float.Parse(nameParts[1]);
            float y = float.Parse(nameParts[2]);

            // Les coordonnées de la tuile sur laquelle vous avez cliqué
            Vector2 tileCoordinates = new Vector2(x, y);

            // Faites ce que vous devez faire avec les coordonnées de la tuile
            //Debug.Log("Coordonnées de la tuile : " + tileCoordinates);
            return tileCoordinates;
        }
        else
        {
            return new Vector2(float.NaN, float.NaN);
        }
    }

    public void checkBoat()
    {
        string[] nameParts = gameObject.name.Split(' ');
        // Récupérer les coordonnées x, y,
        int x = (int)float.Parse(nameParts[1]);
        int y = ((int)float.Parse(nameParts[2])-1);

        if (gridManager.getGrid().IsBoat(x,y))
        {
            indicetir = 1 ; 
        }
        var tilePositionShip = GameObject.Find("Tile " + x + " " + y + " ").GetComponent<Tile>();
        tilePositionShip.ShootDone = true;
    }

    public void resetGrid()
    {
        GameObject grille = GameObject.Find("GrilleAdverse");
        foreach (Transform child in grille.transform)
        {
           Tile tileOpp = child.GetComponent<Tile>() ; 
           tileOpp.prefabCroix.SetActive(false) ;
           tileOpp.meshRenderer.material.color = secondColor ; 
           tileOpp.tileToFire = false ; 
        }
        GameObject croix = GameObject.Find("Croix(Clone)");
       if (croix != null){ Destroy(croix) ; }
       // Destroy(croix) ; 
    }
}
