using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class asteroideMining : MonoBehaviour
{
    public float _tempsDeMinageDeLingot = 5.0f;

    private GameObject[] _enteredAste;
    private int _minabeAste = 0;
    private float _timeBeforeNext = -1.0f;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(_minabeAste > 0)
        {
            if(_timeBeforeNext-Time.deltaTime < 0)
            {
                _timeBeforeNext = _tempsDeMinageDeLingot;
                Debug.Log("minage+1  " + _minabeAste);
            }
            _timeBeforeNext -= Time.deltaTime;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Minable"))
        {
            if (_minabeAste == 0)
            {
                _timeBeforeNext = _tempsDeMinageDeLingot;
            }
            Debug.Log("Un entre");
            _minabeAste++;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Minable"))
        {
            _minabeAste--;
            Debug.Log("Un sort");
        }
    }
}
