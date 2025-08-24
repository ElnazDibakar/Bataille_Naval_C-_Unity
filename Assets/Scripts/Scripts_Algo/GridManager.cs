using Assets.Scripts;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using UnityEngine;

/*Classe GridManager qui me sert a generer la grille du joueur.
 *On pourra dupliquer le generateGrid pour la deuxieme grille par joueur 
 */

public class GridManager : MonoBehaviour
{
    //Variables pour la longueur hauteur et profondeur
    [SerializeField] private int width, height, depth;
    //Tile prefab est la tile de base qu'on utilise
    [SerializeField] private Tile tilePrefab;
    //On utlise cam pour bouger la cam au dessus du plateau
    [SerializeField] private Transform cam1,cam2;
    private Grille grille { get; set; }
    private Grille adverse { get; set; }


    internal Grille getGrid() => grille;
    internal Grille getAdverseGrid() => adverse;

    public GameObject grilleJoueur;
    public GameObject grilleAdverse;

    public int startX;
    public int startY;

    internal void setAdverse(Grille g)
    {
        this.adverse = g ; 
    }

    [SerializeField] private GameObject prefabCroix, prefabCercle;

    void Start()
    {
        //Je desactive la camera 2 qui sera utile pour la phase 2
        cam2.gameObject.SetActive(false);
        generateGrid();
        GameObject tileGameObject2 = new GameObject("Tile");
        Tile tileError = tileGameObject2.AddComponent<Tile>(); 
        tileError.name = $"Tile -1 -1 "; 
    }

    void generateGrid()
    {
        grille = new Grille(width, depth);
        grille.initValue(0);
        //On fait apparaitre la grille pour positionner les bateaux
        for (int z = 0; z < depth; z++)
        {
            for (int x = 0; x < width; x++)
            {
                var spawnedTile = Instantiate(tilePrefab, new Vector3(x, 0, z), Quaternion.identity);

                //Utiliser pour regrouper tous les tiles dans un seul gameObject
                spawnedTile.transform.parent = grilleJoueur.transform;

                spawnedTile.name = $"Tile {x} {z} ";
            }
        }

        //On fait apparaitre la grille pour le jeu 
        for (int y = startY; y < height+startY; y++)
        {
            for (int x = 0; x < width; x++)
            {
                var spawnedTile = Instantiate(tilePrefab, new Vector3(x,y,15), Quaternion.identity);

                //Utiliser pour regrouper tous les tiles dans un seul gameObject
                spawnedTile.transform.parent = grilleAdverse.transform;
                //J'assigne les prefabs aux Tiles
                spawnedTile.prefabCroix = prefabCroix; 
                spawnedTile.prefabCercle = prefabCercle;

                spawnedTile.name = $"Tile {x} {y} 15 ";
            }
        }
        //ces 2 lignes servent a positioner la camera
        cam1.transform.position = new Vector3((float)width / 2 - 0.5f, 10, (float)depth / 2 - 0.5f);
        cam1.transform.rotation = Quaternion.Euler(90, 0, 0);
    }
}