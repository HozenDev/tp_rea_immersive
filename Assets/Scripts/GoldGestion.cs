using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GoldGestion : MonoBehaviour
{
    private int _goldValue;

    // Start is called before the first frame update
    void Start()
    {
        _goldValue = 0;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public bool TryRemoveGold(int val)
    {
        if(val < _goldValue)
        {
            RemoveGold(val);
            return true;
        }
        else
        {
            return false;
        }
    }

    private void RemoveGold(int gv)
    {
        _goldValue -= gv;
    }

    public void AddGolds(int nb)
    {
        _goldValue += nb;
    }

    public void AddGold()
    {
        _goldValue++;
    }

    public int GetGold()
    {
        return _goldValue;
    }
}
