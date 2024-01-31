using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class choisir : MonoBehaviour
{
    public TMP_Text texteTotalKiloOr;
    public TMP_Text texteTotalKiloOr2;
    public TMP_Text texteTotalKiloOr1;
    private int totalKiloOr;
    private int solde;
    

    // Méthode appelée lorsqu'un bouton d'achat est cliqué
    public void OnBoutonAchatClique(int kiloOrAchat)
    {
        // Mettez à jour le total des kilos d'or
        totalKiloOr += kiloOrAchat;

        // Mettez à jour le texte affichant le total
        
        texteTotalKiloOr.text = "Total : " + totalKiloOr + " kg";
        solde = 100000 - totalKiloOr;
        
        texteTotalKiloOr2.text = "solde : " +  solde + " kg";
        texteTotalKiloOr1.text = "solde : " + solde + " kg";
    }
}
