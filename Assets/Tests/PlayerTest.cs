using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class PlayerTest
{
    [Test]
    public void updateListsTest()
    {
        Player player = new Player();
        player.intactShips = new List<Ship>();
        player.sunkShips = new List<Ship>();

        //créer 3 bateaux et les mettre dans la liste des bateaux intacts
        string[] nameShip = {"ship 1", "ship 2", "ship 3"};
        GameObject shipObject;
        Ship ship;
        for(int i=0; i<3; i++)
        {
            shipObject = new GameObject();
            ship = shipObject.AddComponent<Ship>();
            ship.name = nameShip[i];
            ship.size = ship.getLengthBoat(ship.name);
            ship.shipParts= new int[ship.size];
        
            int length = ship.size;
            for(int j=0; j<length; j++)
            {
                ship.shipParts[j] = 0;
            }
            player.intactShips.Add(ship);
        }

        //faire couler le 2ème bateau
        Ship shipToSink = player.intactShips[1];

        for(int i=0; i<shipToSink.size; i++)
        {
            shipToSink.hit();
        }

        for (int i = 0; i < player.intactShips.Count; i++)
        {
            Debug.Log("Bateau avant udpate : " + player.intactShips[i].name);
        }

        player.updateListsShips();

        for(int i=0; i<player.intactShips.Count; i++)
        {
            Debug.Log("Bateau après udpate : " + player.intactShips[i].name);
        }

        //vérifier que le bateau touché a été retiré de la liste des bateaux intacts
        Assert.IsFalse(player.intactShips.Contains(shipToSink));

        //vérifier qu'il a été ajouté à la liste des bateaux coulés
        Assert.IsTrue(player.sunkShips.Contains(shipToSink));

        //vérifier que la taille de la liste des bateaux intacts a diminué de 1
        Assert.AreEqual(2, player.intactShips.Count);

        //vérifier que la taille de la liste des bateaux coulés a augmenté de 1
        Assert.AreEqual(1, player.sunkShips.Count);
    }
}
