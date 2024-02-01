using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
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



    public GameObject _glodStorage;
    public GameObject _totalButton;

    public int _prixTeteChercheuse = 3;
    public int _prixPlusDegats = 7;
    public int _prixMieuxMinage = 10;
    public int _prixActiveRadar = 20;

    int[] _buyable;
    

    // Start is called before the first frame update
    void Start()
    {
        _buyable = new int[4];
        for(int i = 0; i < 4; i++)
        {
            _buyable[i] = 0;
        }
    }

    // Update is called once per frame
    void Update()
    {

    }

    // Méthode appelée lorsqu'un bouton d'achat est cliqué
    public void OnBoutonAchatClique(int whatBuy)
    {
        _buyable[whatBuy]++;
        // Mettez à jour le total des kilos d'or
        switch (whatBuy)
        {
            case 0: totalKiloOr += _prixTeteChercheuse; break;
            case 1: totalKiloOr += _prixPlusDegats; break;
            case 2: totalKiloOr += _prixMieuxMinage; break;
            case 3: totalKiloOr += _prixActiveRadar; break;
            default: break;

        }
        

        // Mettez à jour le texte affichant le total
        
        texteTotalKiloOr.text = "Total : " + totalKiloOr + " kg";

        if(_glodStorage.GetComponent<GoldGestion>().GetGold() < totalKiloOr)
        {
            _totalButton.GetComponent<Image>().color = new Color(255, 255, 255);
        }
        else
        {
            _totalButton.GetComponent<Image>().color = new Color(255, 130, 130);
        }
    
        //solde = 100000 - totalKiloOr;
        
        //texteTotalKiloOr2.text = "solde : " +  solde + " kg";
        //texteTotalKiloOr1.text = "solde : " + solde + " kg";
    }
}
