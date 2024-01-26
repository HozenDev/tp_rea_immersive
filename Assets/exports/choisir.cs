using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class choisir : MonoBehaviour
{
    public TMP_Text texteTotalKiloOr;
    private int totalKiloOr;

    // Méthode appelée lorsqu'un bouton d'achat est cliqué
    public void OnBoutonAchatClique(int kiloOrAchat)
    {
        // Mettez à jour le total des kilos d'or
        totalKiloOr += kiloOrAchat;

        // Mettez à jour le texte affichant le total
        texteTotalKiloOr.text = "Total : " + totalKiloOr + " kg";
    }
}
