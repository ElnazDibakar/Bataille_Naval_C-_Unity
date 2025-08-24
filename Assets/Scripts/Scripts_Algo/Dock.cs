using System.Collections;
using System.Collections.Generic;
using UnityEngine;


/* Classe Dock que j'utilise seulement pour changer la couleur du dock.
 * On utilisera ensuite une asset pour définir le lieu où seront générés nos bateaux.
 */

public class Dock : MonoBehaviour
{
    [SerializeField] private Color baseColor;
    private MeshRenderer meshRenderer;


    void Start()
    {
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

    public void init()
    {
        // Obtenez ou ajoutez un composant MeshRenderer (au cas où il serait nul à ce stade)
        if (meshRenderer == null)
        {
            meshRenderer = GetComponent<MeshRenderer>();
            if (meshRenderer == null)
            {
                // Ajoutez un composant MeshRenderer s'il n'en a pas encore un
                meshRenderer = gameObject.AddComponent<MeshRenderer>();
            }
        }

        // Vérifiez si le composant MeshRenderer a été trouvé
        if (meshRenderer != null)
        {
            // Utilisez material.color pour définir la couleur du MeshRenderer
            meshRenderer.material.color = baseColor;
        }
        else
        {
            Debug.LogError("MeshRenderer is null in Tile.Init. Make sure it's properly initialized.");
        }
        
    }

}
