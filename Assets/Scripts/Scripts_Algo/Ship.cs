using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using System.Linq;
using Unity.VisualScripting;
using Assets.Scripts;
using UnityEngine.UIElements;
using static UnityEngine.UIElements.UxmlAttributeDescription;

public class Ship : MonoBehaviour
{
    [SerializeField] private Color baseColor;

    public Vector3 initPosition;
    public int[] shipParts; 
    private MeshRenderer meshRenderer;
    public int length;
    public GameManager gameManager ;
    public Renderer[] renderers;
    public Directions direction;
    public Vector3 pivotPosition ; 
    public int size { get; set; }
    public bool isPlaced = false;
    public Vector3 currentPotision {  get; set; }

    public enum Directions
    {
        Up,
        Down,
        Left,
        Right
    }
    void Start()
    {
        meshRenderer = GetComponent<MeshRenderer>();
        gameManager = GameObject.FindObjectOfType<GameManager>() ;
        renderers = GetComponentsInChildren<Renderer>();

        if (meshRenderer == null)
        {
            // Ajoutez un composant MeshRenderer s'il n'en a pas encore un
            meshRenderer = gameObject.AddComponent<MeshRenderer>();
        }

        initPosition = transform.position;
        size = getLengthBoat(gameObject.name);

        shipParts= new int[size];
        for(int i=0; i<size; i++)
        {
            shipParts[i] = 0;
        }
    }

    public int getLengthBoat(string name)
    {
        int length = 0;
        if (string.IsNullOrEmpty(name))
        {
            Debug.Log("Erreur : Le nom du bateau est vide ou nul.");
            return length;
        }
        foreach (char i in name.Trim())
        {
            if (char.IsDigit(i))
            {
                return (int)char.GetNumericValue(i);
            }
        }
        return length;
    }

    public void place(Vector3 position)
    {
        transform.position = position ;
        currentPotision = position;
    }

    public void changeDirection()
    {
        // Récupère la rotation en degrés autour de l'axe Y de l'objet
        float rotationY = gameObject.transform.eulerAngles.y;

        // Normalise la rotation pour qu'elle soit dans la plage [0, 360) degrés
        float normalizedRotation = rotationY % 360f;

        // Utilise une instruction switch pour déterminer la direction en fonction de la rotation
        switch (normalizedRotation)
        {
            case 0:
                direction = Directions.Up; // Si la rotation est de 0 degrés, la direction est vers le haut
                break;
            case 90:
                direction = Directions.Right; // Si la rotation est de 90 degrés, la direction est vers la droite
                break;
            case 180:
                direction = Directions.Down; // Si la rotation est de 180 degrés, la direction est vers le bas
                break;
            case 270:
                direction = Directions.Left; // Si la rotation est de 270 degrés, la direction est vers la gauche
                break;
            default:
                Debug.Log("Direction inconnue"); // Si la rotation ne correspond à aucune des valeurs attendues, affiche un message d'erreur
                break;
        }
    }

    public void determinePivotPosition()
    {
        Vector2 CoordPivot = Vector2.zero;
        //// Crée une copie temporaire des tuiles occupées par le bateau
        //Dictionary<string, List<Tile>> listTemp = new Dictionary<string, List<Tile>>();
        //updateTile(listTemp);

        if (direction == Directions.Up || direction == Directions.Right)
        {
            CoordPivot = gameManager.ships[this].Select(tile => tile.coordTile()).Aggregate((min, next) =>
            {
                // Calcule les coordonnées minimales des tuiles
                return new Vector2(Mathf.Min(min.x, next.x), Mathf.Min(min.y, next.y));
            });


            pivotPosition = new Vector3(CoordPivot.x, gameObject.transform.position.y, CoordPivot.y);
        }
        else if (direction == Directions.Down || direction == Directions.Left)
        {
            // Calcule les coordonnées maximales des tuiles
            CoordPivot = gameManager.ships[this].Select(tile => tile.coordTile()).Aggregate((max, next) =>
            {
                return new Vector2(Mathf.Max(max.x, next.x), Mathf.Max(max.y, next.y));
            });
        }
        pivotPosition = new Vector3(CoordPivot.x, gameObject.transform.position.y, CoordPivot.y);
    }

    ///<summary>
    /// Enregistre un tir sur le bateau en marquant la première partie non touchée comme touchée
    ///</summary>
    public void hit()
    {
        for(int i=0; i<size; i++)
        {
            if(shipParts[i] == 0)
            {
                shipParts[i] = 1;
                break;
            }
        }
    }

    public void affichageShipParts()
    {
        string shipPartsContent = "Ship Parts: ";
        for (int i = 0; i < shipParts.Length; i++)
        {
            shipPartsContent += shipParts[i] + " ";
        }
        Debug.Log(shipPartsContent);
    }

    /// <summary>
    /// Vérifie si le bateau est coulé en vérifiant si toutes ses parties ont été touchées
    /// </summary>
    /// <returns>Retourne true si le bateau est coulé, sinon false</returns>
    public bool checkIfSunk()
    {
        for (int i = 0; i<getLengthBoat(gameObject.name); i++)
        {
            if(shipParts[i] != 1)
            {
                //Debug.Log("pas touché" + i);
                return false ;
            }
        }
        return true ; 
    }
}