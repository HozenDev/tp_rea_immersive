using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpaceshipTarget : MonoBehaviour, IDestructable
{
    public int _life = 100;

    public void IDestroy()
    {
        if (_life <= 0)
        {
            Debug.Log("Fin de la partie");
        }
    }

    public void IHit(float damage)
    {
        _life -= (int) damage;
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
