using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using Assets.Scripts;

public class TestShip
{
    [Test]
    //getLengthBoatValidNameReturnsLength() vérifie si la fonction getLengthBoat retourne la longueur correcte d'un bateau
    public void getLengthBoatValidNameReturnsLength()
    {
        Ship ship = new Ship();
        string name = "Croiseur 4";
        int length = ship.getLengthBoat(name);

        Assert.AreEqual(4, length); //vérifier que length est égal à 4
    }

    [Test]
    // getLengthBoatEmptyNameReturnsZero() vérifie si la fonction getLengthBoat retourne 0 pour un nom de bateau vide
    public void getLengthBoatEmptyNameReturnsZero()
    {
        Ship ship = new Ship();
        string emptyName = "";
        int length = ship.getLengthBoat(emptyName);

        Assert.AreEqual(0, length);
    }

    [Test]
    //getLengthBoatNoDigitsInNameReturnsZero() vérifie que la fonction getLengthBoat si le nom de bateau est incorrect
    public void getLengthBoatNoDigitsInNameReturnsZero()
    {
        Ship ship = new Ship();
        string name = "Porte-avions";
        int length = ship.getLengthBoat(name);

        Assert.AreEqual(0, length);
    }

    [Test]
    public void changeDirectionCorrectly()
    {
        GameObject shipObject = new GameObject();
        Ship ship = shipObject.AddComponent<Ship>();

        //rotation de 90 degrs (Up -> Right)
        shipObject.transform.eulerAngles = new Vector3(0, 90, 0);
        ship.changeDirection();
        Assert.AreEqual(Ship.Directions.Right, ship.direction);

        //rotation de 180 degres (Up -> Down)
        shipObject.transform.eulerAngles = new Vector3(0, 180, 0);
        ship.changeDirection();
        Assert.AreEqual(Ship.Directions.Down, ship.direction);

        //rotation de 270 degres degrs (Up -> Left)
        shipObject.transform.eulerAngles = new Vector3(0, 270, 0);
        ship.changeDirection();
        Assert.AreEqual(Ship.Directions.Left, ship.direction);
    }


    [Test]
    public void determinePivotCorrectly()
    {
        GameObject shipObject = new GameObject();
        Ship ship = shipObject.AddComponent<Ship>();
 

        GameObject gameM = new GameObject();
        GameManager gameManager = gameM.AddComponent<GameManager>();

        gameManager.ships = new Dictionary<Ship, List<Tile>>();

        // Creer les tuiles qui representent les tuiles occupees par le bateau
        ship.name = "SousMarin 3";
        GameObject tile1Object = new GameObject();
        List<Tile> tiles = new List<Tile>();
        Tile tile1 = tile1Object.AddComponent<Tile>();
        
        tile1Object.name = "Tile 5 5";
        tiles.Add(tile1);

        GameObject tile2Object = new GameObject();
        Tile tile2 = tile2Object.AddComponent<Tile>();
        tile2Object.name = "Tile 5 4";
        tiles.Add(tile2);

        GameObject tile3Object = new GameObject();
        Tile tile3 = tile3Object.AddComponent<Tile>();
        tile3Object.name = "Tile 5 3";
        tiles.Add(tile3);
        gameManager.ships.Add(ship, tiles);
        ship.gameManager = gameManager;

        // Tester pour chaque direction
        testDirection(ship, Ship.Directions.Up, new Vector3(5, 0, 3));
        testDirection(ship, Ship.Directions.Right, new Vector3(5, 0, 3));
        testDirection(ship, Ship.Directions.Down, new Vector3(5, 0, 5));
        testDirection(ship, Ship.Directions.Left, new Vector3(5, 0, 5));

    }

    // Methode pour tester une direction specifique
    private void testDirection(Ship ship, Ship.Directions direction, Vector3 expectedPivot)
    {
        ship.direction = direction;
        ship.determinePivotPosition();
        Debug.Log("Pivot position for " + direction + " : " + ship.pivotPosition);
        Assert.AreEqual(expectedPivot, ship.pivotPosition);
    }

    [Test]
    public void hitShipTest()
    {
        GameObject shipObject = new GameObject();
        Ship ship = shipObject.AddComponent<Ship>();
        ship.name = "SousMarin 3";
        ship.size = ship.getLengthBoat(ship.name);
        ship.shipParts= new int[ship.size];

        //initialisation du tableau shipParts
        for(int i=0; i<ship.size; i++)
        {
            ship.shipParts[i] = 0;
        }

        for(int i=0; i<ship.size; i++)
        {
            ship.hit();
            Assert.AreEqual(ship.shipParts[i], 1);
        }
    }

    [Test]
    public void checkIfSunkTest()
    {
        GameObject shipObject = new GameObject();
        Ship ship = shipObject.AddComponent<Ship>();
        ship.name = "SousMarin 3";
        ship.size = ship.getLengthBoat(ship.name);
        ship.shipParts= new int[ship.size];
        int length = ship.size;

        //initialisation : aucune tuile du bateau touchée
        for(int i=0; i<length; i++)
        {
            ship.shipParts[i] = 0;
        }

        bool isSunk = ship.checkIfSunk();
        Assert.AreEqual(isSunk, false);

        //toutes les tuiles sauf la dernière sont touchées
        for(int i=0; i<length-1; i++)
        {
            ship.hit();
        }
        isSunk = ship.checkIfSunk();
        Assert.AreEqual(isSunk, false);

        //on touche sa dernière tuile
        ship.hit();
        isSunk = ship.checkIfSunk();
        Assert.AreEqual(isSunk, true);
    }    
}
