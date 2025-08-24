using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.TestTools;

public class GameManagerTest
{
    [Test]
    public void TestisOutOfPosition()
    {
        GameObject shipObject = new GameObject();
        Ship ship = shipObject.AddComponent<Ship>();
        GameObject gameM = new GameObject();
        GameManager gameManager = gameM.AddComponent<GameManager>();

        ship.currentPotision = new Vector3(-1, 0, 0);
        Assert.IsTrue(gameManager.isOutOfPosition(ship)); // La position est hors limites

        ship.currentPotision = new Vector3(0, 0, -1);
        Assert.IsTrue(gameManager.isOutOfPosition(ship)); // La position est hors limites

        ship.currentPotision = new Vector3(11, 0, 0);
        Assert.IsTrue(gameManager.isOutOfPosition(ship)); // La position est hors limites

        ship.currentPotision = new Vector3(0, 0, 11);
        Assert.IsTrue(gameManager.isOutOfPosition(ship)); // La position est hors limites

        ship.currentPotision = new Vector3(5, 0, 5);
        Assert.IsFalse(gameManager.isOutOfPosition(ship));
        gameManager.setOriginalPosition(ship);
    }

    [Test]
    public void CheckPosition_Test()
    {
        GameObject shipObject = new GameObject();
        Ship ship = shipObject.AddComponent<Ship>();
        GameObject gameM = new GameObject();
        GameManager gameManager = gameM.AddComponent<GameManager>();

        ship.currentPotision = new Vector3(-1, 0, 0);
        gameManager.checkPosition(ship);
        Assert.IsFalse(ship.isPlaced);

        ship.currentPotision = new Vector3(5, 0, 5);
        gameManager.checkPosition(ship);
        Assert.IsFalse(ship.isPlaced);
    }

    [Test]
    public void IsOutOfPosition_Test()
    {
        GameObject gameM = new GameObject();
        GameManager gameManager = gameM.AddComponent<GameManager>();
        GameObject shipObject = new GameObject();
        Ship ship = shipObject.AddComponent<Ship>();
        ship.currentPotision = new Vector3(5, 0, 5); 

        bool result = gameManager.isOutOfPosition(ship);

        Assert.IsFalse(result); 

        ship.currentPotision = new Vector3(11, 0, 5); 

        bool result1 = gameManager.isOutOfPosition(ship);

        Assert.IsTrue(result1); 
    }                                                                                                                                                                                                                  

    [Test]
    public void changeColor_Test()
    {
        LogAssert.Expect(LogType.Error, "Instantiating material due to calling renderer.material during edit mode." +
            " This will leak materials into the scene. You most likely want to use renderer.sharedMaterial instead.");
        GameObject shipObject = new GameObject();
        Ship ship = shipObject.AddComponent<Ship>();
        GameObject gameM = new GameObject();
        GameManager gameManager = gameM.AddComponent<GameManager>();

        ship.name = "SousMarin 3";
        ship.isPlaced = true;
        Renderer mockRenderer = shipObject.AddComponent<MeshRenderer>();
        ship.renderers = new Renderer[] { mockRenderer };
        gameManager.changeColor(Color.red, ship);

        Assert.AreEqual(Color.red, ship.renderers[0].material.color);
        Assert.IsFalse(ship.isPlaced);
    }

    [Test]
    public void checkGameOverTest()
    {
        GameManager gameManager = new GameObject().AddComponent<GameManager>();
        Player player1 = new Player();
        Player player2 = new Player();
        gameManager.player1 = player1;
        gameManager.player2 = player2;

        List<Ship> intactShips1 = new List<Ship>();
        List<Ship> intactShips2 = new List<Ship>();
        player1.intactShips = intactShips1;
        player2.intactShips = intactShips2;

        //remplir les 2 listes
        string[] names = { "SousMarin 3", "ContreTorpilleur 3", "Croiseur 4", "PorteAvion 5" };
        for(int i = 0; i < names.Length; i++)
        {
            GameObject shipObject = new GameObject();
            string shipName = "Ship " + i;
            Ship newShip = shipObject.AddComponent<Ship>();
            newShip.name = shipName;
            intactShips1.Add(newShip);
            intactShips2.Add(newShip);
        }
        Assert.AreEqual(gameManager.checkGameOver(), false);

        //supprimer 3 bateaux sur les 4
        intactShips1.RemoveRange(0, 3);
        Assert.AreEqual(gameManager.checkGameOver(), false);

        //enlever tous les bateaux de la 2ème liste
        intactShips2.Clear();
        Assert.AreEqual(gameManager.checkGameOver(), true);
    }

    [Test]
    public void switchCurrentPlayerTest()
    {
        GameManager gameManager = new GameObject().AddComponent<GameManager>();
        Player player1 = new Player();
        Player player2 = new Player();
        gameManager.player1 = player1;
        gameManager.player2 = player2;

        gameManager.currentPlayer = gameManager.player1;

        gameManager.switchCurrentPlayer();
        Assert.AreEqual(player2, gameManager.currentPlayer);
        gameManager.switchCurrentPlayer();
        Assert.AreEqual(player1, gameManager.currentPlayer);
    }

    [Test]
    public void getShipFromTileTest()
    {
        GameManager gameManager = new GameObject().AddComponent<GameManager>();

        GameObject shipObject = new GameObject();
        Ship ship = shipObject.AddComponent<Ship>();

        //créer les 2 tuiles sur lesquelles se trouve le bateau
        GameObject tileObject = new GameObject();
        Tile tile1 = tileObject.AddComponent<Tile>();
        tile1.name = "Tile 1 1";
        GameObject tileObject2 = new GameObject();
        Tile tile2 = tileObject2.AddComponent<Tile>();
        tile2.name = "Tile 1 2";

        //liste de tuiles du bateau
        List<Tile> tiles1 = new List<Tile>(); 
        tiles1.Add(tile1);
        tiles1.Add(tile2);

        Dictionary<Ship, List<Tile>> shipAndTile = new Dictionary<Ship, List<Tile>>();
        shipAndTile.Add(ship, tiles1);
        gameManager.ships = shipAndTile;

        Ship result = gameManager.getShipFromTile(tile1);
        Assert.AreEqual(ship, result);
        Ship result2 = gameManager.getShipFromTile(tile2);
        Assert.AreEqual(ship, result2);

        //appeler la méthode sur une tuile ne contenant aucun bateau
        GameObject tileObject3 = new GameObject();
        Tile tile = tileObject3.AddComponent<Tile>();
        tile.name = "Tile 3 3"; 
        Ship result3 = gameManager.getShipFromTile(tile);
        Assert.IsNull(result3);
    }
}

