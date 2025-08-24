using System;
using System.Diagnostics;
using System.Linq;

using System.Text;
using System.Threading.Tasks;
using Unity.VisualScripting;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace Assets.Scripts
{
    public class Grille
    {
        private int row { get; set; }
        private int col { get; set; }
        public float[,] matrice { get; private set; }

        public int rowCount { get; set; } = 0;
        public int colCount { get; set; } = 0;

        public Tile[,] TilesMatrix { get; set; }

        //init matrix
        // get tiles
        // set tiles
        // generate grid with tiles
       
        public Grille(int row, int col)
        {
            matrice = new float[row, col];
            this.row = row;
            this.col = col;
        }


        public void initValue(int val)
        {
            for (int i = 0; i < row; i++)
            {
                for (int j = 0; j < col; j++)
                {
                    matrice[i, j] = val;
                }
            }
        }

        public void affichageGrille()
        {
            for (int y = col - 1; y >= 0; y--)
            {
                string lgn = "";
                for (int x = 0; x<row; x++)
                {
                    float value = matrice[x, y];                    
                    lgn += value.ToString() + " ";
                }
                Debug.Log(lgn);
            }
        }

        public void setValueMatrice(float val, Vector2 vector)
        {
            matrice[(int)vector.x, (int)vector.y] = val;
        }


        public bool IsBoat(int x , int y)
        {
            return matrice[x,y] == 1 ; 
        }
        
        /// <summary>
        /// isGameOver détermine si la partie est terminée, c'est-à-dire si tous les bateaux 
        /// ont été coulé ( = il n'y a plus de 1 dans la matrice)
        /// </summary>
        /// <returns>
        ///   <c>true</c> si tous les bateaux ont été coulés, sinon <c>false</c>.
        /// </returns>
        public bool isGameOver()
        {
            for (int i = 0; i < row; i++)
            {
                for (int j = 0; j < col; j++)
                {
                    if(matrice[i, j] == 1)
                    {
                        return false;
                    }
                }
            }
            return true;
        }
    }
}
