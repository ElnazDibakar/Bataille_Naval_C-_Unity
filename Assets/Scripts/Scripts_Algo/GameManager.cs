using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Assets.Scripts;
using System;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine.UIElements;
using static UnityEngine.UIElements.UxmlAttributeDescription;
public class GameManager : MonoBehaviour
{
    public Player player1;
    public Player player2;
    public Player currentPlayer;
    public GridManager gridManager;
    public List<Ship> shipList; 
    public Dictionary<Ship, List<Tile>> ships;
    public Dock dock; 

    void Start()
    {
        gridManager = FindObjectOfType<GridManager>();
        Grille grilleJoueur = gridManager.getGrid();
        Grille grilleAdverse = gridManager.getAdverseGrid();
        shipList = new List<Ship>(GameObject.FindObjectsOfType<Ship>()); 
        dock = GameObject.FindObjectOfType<Dock>();
        setShips(); 
        player1 = gameObject.AddComponent<Player>();
        player1.init("player1");
        player2 = gameObject.AddComponent<Player>();
        player2.init("player2"); 
    }

    void setShips()
    {
        ships = new Dictionary<Ship, List<Tile>>();

        foreach(Ship ship in shipList)
        {
            ships.Add(ship, new List<Tile>());
        }
    }

    /// <summary>
    /// Initialise la grille du joueur en plaçant des "1" dans la matrice aux emplacements des bateaux
    /// </summary>
    public void initgridPlayer()
    {
        foreach (Ship ship in player1.playerShips)
        {
            foreach(Tile tile in ships[ship])
            {
                gridManager.getGrid().setValueMatrice(1,tile.coordTile());
            }            
        }
        //gridManager.getGrid().affichageGrille() ;
    }

    /// <summary>
    /// Décide aléatoirement du joueur qui commence
    /// </summary>
    public void decideStartingPlayer()
    {
        int randomNum = UnityEngine.Random.Range(0, 2);
        currentPlayer = (randomNum == 0) ? player1 : player2;
        Debug.Log("Le joueur qui commence en premier est : " + currentPlayer.name);
    }

    /// <summary>
    /// Change le joueur actuel pour passer à l'autre joueur dans le tour de jeu
    /// </summary>
    public void switchCurrentPlayer()
    {
        currentPlayer = (currentPlayer == player1) ? player2 : player1;
    }

    /// <summary>
    /// Renvoie le joueur adverse 
    /// </summary>
    public Player getOpponentPlayer()
    {
        return (currentPlayer == player1) ? player2 : player1;
    }

    /// <summary>
    /// Place le bateau sur la grille en fonction de sa position et de sa direction
    /// </summary>
    /// <param name="ship">Le bateau à placer</param>
    public void placeShip(Ship ship)
    {
        int length = ship.getLengthBoat(ship.name) ; 
        Vector3 position = ship.transform.position ; 
        float x ,z ; 
        z = (float)Math.Round(position.z);
        x = (float)Math.Round(position.x);
        float arrangement ; 
        arrangement = length%2 == 0 ? 3 : 8 ; 
        arrangement = length == 2 ? 3 : arrangement ;  
        if (ship.direction == Ship.Directions.Up)
        {
            z = (float)Math.Round(position.z) - (transform.localScale.z)/arrangement;
        }
        else if (ship.direction == Ship.Directions.Down)
        {
            z = (float)Math.Round(position.z) + (transform.localScale.z / arrangement);
        }
        else if (ship.direction == Ship.Directions.Right)
        {
            x = (float)Math.Round(position.x) - (transform.localScale.x)/arrangement; 
        }
        else
        {
            x = (float)Math.Round(position.x) + (transform.localScale.x)/arrangement; //la
        }
        ship.isPlaced = true ;
        Vector3 position2 = new Vector3(x, position.y , z) ; 
        ship.place(position2) ; 
    }

    /// <summary>
    /// Fait pivoter le bateau  de 90 degrés autour de sa tuile de pivot
    /// </summary>
    /// <param name="ship">Le bateau à faire pivoter</param>
    public void rotate(Ship ship)
    {
        float alpha = 90f;
        //ship.determinePivotPosition() ;
        ship.transform.RotateAround(ship.pivotPosition, Vector3.up, alpha); // Effectue une rotation de 90
        ship.changeDirection() ;
        placeShip(ship) ;
    }

    public void setOriginalPosition(Ship ship)
    {
        ship.transform.position = ship.initPosition;
        ship.pivotPosition = ship.initPosition;
        ship.transform.rotation = Quaternion.Euler(0, 0, 0) ; 
        ship.direction = Ship.Directions.Up ; 
    }

    public void checkPosition(Ship ship)
    {
        if (isOutOfPosition(ship))
        {
            setOriginalPosition(ship);
            ship.isPlaced = false;
        }
    }

    public bool isOutOfPosition(Ship ship)
    {    
        return (ship.currentPotision.x < 0 || ship.currentPotision.z < 0 || ship.currentPotision.x > 10 || ship.currentPotision.z > 10);
    }

    public void isOverlapWithOtherBoats(Ship ship)
    {
        List<Ship> listOverlap = new List<Ship>();
        List<Ship> listNotOverlap = new List<Ship>();
        var playerShips = FindObjectsOfType<Ship>().ToList();
        var listTilesAllShips = playerShips.Where(ps => ps.name != ship.name).SelectMany(ps => ships[ps]).ToList();
        var overlap = ships[ship].Any(lts => listTilesAllShips.Any(otherTile => Vector2.Distance(lts.coordTile(), otherTile.coordTile()) == 0));

        foreach (var pair in playerShips)
        {
            var AllBoatsExceptHimself = playerShips.Where(ps => ps.name != pair.name).SelectMany(ps => ships[ps]).ToList();
            var overlap2 = ships[pair].Any(lts => AllBoatsExceptHimself.Any(otherTile => Vector2.Distance(lts.coordTile(), otherTile.coordTile()) == 0));
            if (overlap2)
            {
                listOverlap.Add(pair);
            }
            else
            {
                listNotOverlap.Add(pair);
            }
        }

        if (overlap)
        {
            foreach (var kv in listOverlap)
            {
                changeColor(Color.red, kv);
            }
        }
        foreach (var kv in listNotOverlap)
        {
            changeColor(new Color(1f, 1f, 1f, 0f), kv);
        }
    }

    public void changeColor(Color color, Ship ship)
    {
        if (color == null)
        {
            return;
        }

        foreach (Renderer renderer in ship.renderers)
        {
            // Change la couleur du matériel de ce composant Renderer
            Material[] materials = renderer.materials;
            foreach (Material material in materials)
            {
                material.color = color;
            }
        }

        if (color == Color.red || ship.transform.position == ship.initPosition){
            ship.isPlaced = false ;         
        }
        else{
            ship.isPlaced = true ;
        }
    }

    public bool allShipsPlaced()
    {
        foreach(Ship ship in player1.playerShips)
        {
            if (!ship.isPlaced)
            {
                return false ;
            }
        }
        return true ;
    }


    public bool checkGameOver()
    {
        if(player1.intactShips.Count == 0)
        {
            Debug.Log(player2.name + " a gagné !");
            return true;
        }
        else if(player2.intactShips.Count == 0)
        {
            Debug.Log(player1.name + " a gagné !");
            return true;
        }
        return false;
    }

    public void gestionvisiblility(Ship ship, bool visible)
    {
        if (ship == null)
        {
            return;
        }

        foreach (Renderer renderer in ship.renderers)
        {
            renderer.enabled = visible;
        }
    }
    
    /// <summary>
    /// Effectue le tir sur la tuile et met à jour la matrice
    /// </summary>
    public void fire(Vector2 coordTile)
    {
        string tileName = "Tile " + coordTile.x + " " + coordTile.y + " 15 ";
        Tile tile = GameObject.Find(tileName).GetComponent<Tile>();

        Vector3 coordonneesXYZ = tile.transform.position + new Vector3(0, 0, -0.5f);
        tile.checkBoat();
        Vector2 coordonneesXY = tile.coordTile() - new Vector2(0, 1);

        if(tile.indicetir == 0) //on n'a pas touché de bateau
        {
            Debug.Log("Plouf");

            //marquer la tuile avec une croix
            tile.prefabCroix.SetActive(true) ;            
            var spawnedCroix = Instantiate(tile.croix2, coordonneesXYZ, Quaternion.Euler(90, 0, 0));
            tile.meshRenderer.material.color = tile.cibleColor;

            //mise à jour de la matrice -> plouf dans l'eau = 3
            tile.gridManager.getAdverseGrid().setValueMatrice(3, coordonneesXY);
            //gridManager.getAdverseGrid().affichageGrille();
            
            //c'est au tour de l'autre joueur
            switchCurrentPlayer();
        }
        else //on a touché un bateau
        {
            //marquer la tuile avec un cercle
            var spawnedCercle = Instantiate(tile.prefabCercle, coordonneesXYZ, Quaternion.Euler(90, 0, 0));

            //mise à jour du tableau shipPart du bateau touché
            Ship ship = getShipFromTile(tile);
            ship.hit();

            // +1 point au joueur courant
            currentPlayer.increaseScore(1);

            //mise à jour de la matrice -> touché = 2
            tile.gridManager.getAdverseGrid().setValueMatrice(2, coordonneesXY);
            //gridManager.getAdverseGrid().affichageGrille();

            //si le joueur a coulé un bateau adverse, c'est au tour de l'adversaire
            Player opponentPlayer = getOpponentPlayer();
            int beforeShootCount = opponentPlayer.sunkShips.Count;
            opponentPlayer.updateListsShips();
            int afterShootCount = opponentPlayer.sunkShips.Count;
            if(afterShootCount == beforeShootCount + 1)
            {
                currentPlayer.increaseScore(3);
                Debug.Log("score : " + currentPlayer.getScore() + " point(s) pour " + currentPlayer.name + " et " + opponentPlayer.getScore() + " point(s) pour " + opponentPlayer.name);
                
                //vérifier si la partie est terminée
                if(checkGameOver())
                {
                    Debug.Log("La partie est terminée !");
                }
                else
                {
                    Debug.Log(currentPlayer.name + " a coulé un bateau, c'est au tour de " + opponentPlayer.name);
                    switchCurrentPlayer();
                } 
            }
            else
            {
                Debug.Log(currentPlayer.name + " a touché un bateau, il peut rejouer");
            }
        }
        tile.resetGrid() ;
    }

    /// <summary>
    /// Récupère le bateau se trouvant sur la tuile spécifiée
    /// </summary>
    /// <param name="tile">La tuile pour laquelle trouver le bateau associé</param>
    /// <returns>Le bateau associé à la tuile spécifiée</returns>
    public Ship getShipFromTile(Tile tile)
    {
        // Récupérer les coordonnées x et y de la tuile passée en paramètre
        string[] tileNameParts = tile.name.Split(' ');
        string tileNameXY = tileNameParts[0] + " " + tileNameParts[1];

        //parcourir le dictionnaire pour trouver le bateau se trouvant sur la tuile cliquée
        foreach (var pair in ships)
        {
            if(pair.Value.Any(t => t.name.StartsWith(tileNameXY)))
            {
                return pair.Key;
            }
        }
        return null;
    }
}
