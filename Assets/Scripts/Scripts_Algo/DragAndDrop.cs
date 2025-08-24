﻿using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEngine.EventSystems;
using System.Linq;
using System.Text;
using UnityEngine.UIElements;

/* --------------------------------------------------------------------------------
 * La fonction pour le Drag&Drop est ecrite dans ce fichier.
 * J'ai ensuite mis ce fichier dans les game objects des bateaux pour qu'il puisse l'utiliser.
 * Pour l'instant on peut deplacer les bateaux partout. Il faudra par la suite bloquer le deplacement sur la grille
 *
 *Dans cette methode le deplacement est possible uniquement sur l'axe x et z, l'axe y etant bloque.
 * ------------------------------------------------------------------------------------
 */


public class DragAndDrop : MonoBehaviour
{
    public bool isDraggable = true;
    public GameManager gameManager;
    private Vector3 mousePosition;
    private Camera mainCamera;
    private Ship ShipObjet;
    private bool collided = false;
    private bool OnmouseUp = false;

    private void Start()
    {
        this.isDraggable = true;
        mainCamera = Camera.main;
        ShipObjet = gameObject.transform.GetComponent<Ship>();
        gameManager = GameObject.FindObjectOfType<GameManager>();
    }

    private Vector3 GetMousePos()
    {
        if (isDraggable)
        {
            return mainCamera.WorldToScreenPoint(transform.position);
        }
        else return Vector3.zero;
    }

    private void OnMouseDrag()
    {
        if (isDraggable)
        {
            Vector3 currentPosition = mainCamera.ScreenToWorldPoint(Input.mousePosition - mousePosition);
            currentPosition.y = transform.position.y;
            transform.position = currentPosition;
        }
    }

    private void OnMouseDown()
    {
        if (isDraggable)
        {
            gameManager.placeShip(ShipObjet);
            ShipObjet.isPlaced = false; ;
            gameManager.ships[ShipObjet ].Clear();
            mousePosition = Input.mousePosition - GetMousePos();
            //en cas de drag on as pas besoin de verifier les collisions 
            collided = false;
        }
    }
    private void OnMouseUp()
    {
        if (ShipObjet != null && isDraggable)
        {
            gameManager.ships[ShipObjet].Clear();
            gameManager.placeShip(ShipObjet);
            //en cas de drop on as besoin de verifier les collisions 
            collided = true;
            //cette variable utilise lorsque le bateau est positioné entre le grille et dock 
            OnmouseUp = true;
            gameManager.checkPosition(ShipObjet);
        }
    }

    private void OnMouseOver()
    {
        if (gameManager.ships[ShipObjet].Count <= 0)
        {
            return;
        }
        if (Input.GetMouseButtonDown(1))
        {
            gameManager.ships[ShipObjet].Clear();
            gameManager.gestionvisiblility(ShipObjet, false);
            transform.RotateAround(ShipObjet.pivotPosition, Vector3.up, 90f);
            ShipObjet.changeDirection();
            gameManager.placeShip(ShipObjet);
            collided = true;
            OnmouseUp = false;
        }
    }

    /// <summary>
    /// on utilise cette fonction pour mettre à jour les case occupées par chaque bateaux en temps réel.
    /// la base de cette fonction est impelmenter par deux variables collided et OnmouseUp qui conduissent 
    /// le déroelement de la collision entre les bateaux et le plateau
    /// </summary>
    /// <param name="other" représente le collider avec lequel le collider attaché></param>
    void OnTriggerStay(Collider other)
    {
         
        if (!other.gameObject.name.StartsWith("Tile"))
        {
            collided = false;
            return;
        }
        //si collision, on ajoute les cases touchées au bateau
        if (collided)
        {
            gameManager.ships[ShipObjet].Add(other.GetComponent<Tile>());
        }

        if (gameManager.ships[ShipObjet].Count == ShipObjet.size && collided)
        {
            //getion de collision pour les objets hors de plateau
            var tilesOutOfPosition = gameManager.ships[ShipObjet].GroupBy(st => st).Where(i => i.Count() > 1);
            //lorsque le bateau est positioné entre le grille et dock  
            if (tilesOutOfPosition.Count() > 0 && OnmouseUp)
            {
                collided = false;
                gameManager.setOriginalPosition(ShipObjet);
                return;
            }
            //Lorsque le bateau est hors du plateau pendant la rotation, il va tourner jusqu'à ce qu'il soit positionné dans la grille 
            if (tilesOutOfPosition.Count() > 0)
            {
                gameManager.ships[ShipObjet].Clear();
                transform.RotateAround(ShipObjet.pivotPosition, Vector3.up, 90f);
                ShipObjet.changeDirection();
                gameManager.placeShip(ShipObjet);
                collided = true;
            }
            else
            {
                gameManager.gestionvisiblility(ShipObjet, true);
                ShipObjet.determinePivotPosition();
                collided = false;
            }
            gameManager.isOverlapWithOtherBoats(ShipObjet);
            /*
            foreach (Tile tile in gameManager.ships[ShipObjet])
            {
                Debug.Log($"{tile.GetComponent<Tile>().coordTile()} ") ;
            }
            */
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        gameManager.ships[ShipObjet].Clear();
    }

    private void OnTriggerExit(Collider other)
    {
        gameManager.ships[ShipObjet].Clear();
    }
}