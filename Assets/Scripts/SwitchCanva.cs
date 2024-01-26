using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SwitchCanva : MonoBehaviour
{

    public GameObject canvas1; 
    public GameObject canvas2; 

    // Méthode appelée lorsqu'on clique sur le bouton
    public void OnButtonClick()
    {
        // Cacher le premier canvas
        
            canvas1.SetActive(false);
        

        // Faire apparaître le deuxième canvas
        
            canvas2.SetActive(true);
        Debug.Log("coucouc");
        
    }
    public Text texteTotalKiloOr;
    private int totalKiloOr;

    public void OnBoutonAchatClique(int kiloOrAchat)
    {
        // Mettez à jour le total des kilos d'or
        totalKiloOr += kiloOrAchat;

        // Mettez à jour le texte affichant le total
        texteTotalKiloOr.text = "Total : " + totalKiloOr + " kg";
    }


}
