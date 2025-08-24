using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Assets.Scripts;

public class Player : MonoBehaviour
{
    public string name;
    private int score; //touché = 1 point, coulé = 3 points
    public List<Ship> playerShips;
    public List<Ship> intactShips;
    public List<Ship> sunkShips;

    public Grille[] PlayerGrids { get; set; }
    public bool IsWinner { get; set; }

    void Start()
    {
        playerShips = new List<Ship>(GameObject.FindObjectsOfType<Ship>());
    }

    public void init(string name)
    {
        this.name = name;
        score = 0;

        intactShips = new List<Ship>();
        sunkShips = new List<Ship>();
        intactShips.Add(GameObject.Find("Bateau 2").GetComponent<Ship>());
        intactShips.Add(GameObject.Find("SousMarin 3").GetComponent<Ship>());
        intactShips.Add(GameObject.Find("ContreTorpilleur 3").GetComponent<Ship>());
        intactShips.Add(GameObject.Find("Croiseur 4").GetComponent<Ship>());
        intactShips.Add(GameObject.Find("PorteAvion 5").GetComponent<Ship>());    
    }

    /// <summary>
    /// Augmente le score du joueur du nombre de point(s) spécifié
    /// </summary>
    /// <param name = "point"> Nombre de points à ajouter au score </param>
    public void increaseScore(int point)
    {
        score += point;
    }

    public int getScore()
    {
        return score;
    }

    /// <summary>
    /// Met à jour les listes de bateaux du joueur en supprimant les ceux qui ont coulé de la liste
    /// des bateaux intacts et en les ajoutant à la liste des bateaux coulés
    /// </summary>
    public void updateListsShips()
    {
        foreach (Ship ship in intactShips.ToArray())
        {
            if(ship.checkIfSunk())
            {
                intactShips.Remove(ship);
                sunkShips.Add(ship);
            }
        }
    }

    /// <summary>
    /// Affiche les bateaux coulés et non coulés du joueur
    /// </summary>
    public void affichageListes()
    {
        Debug.Log("Bateaux non coulés du joueur " + name + ":");
        foreach (Ship ship in intactShips)
        {
            Debug.Log(ship.name);
        }

        Debug.Log("Bateaux coulés du joueur " + name + ":");
        foreach (Ship ship in sunkShips)
        {
            Debug.Log(ship.name);
        }
    }

    /// <summary>
    /// Méthode utilisée pour vérifier si un joueur a fait couler un bateau. 
    /// </summary>
    /// <param name = "count"> La taille de la liste avant que le joueur ait tirer sur une tuile </param>
    /// <returns> True si la taille de liste a augmenté de 1 après le tir du joueur (indique qu'il a coulé un bateau), false sinon </returns>
    public bool checkSunkShipListSize(int count)
    {
        return sunkShips.Count == count + 1;
    }
}
