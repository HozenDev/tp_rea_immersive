using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LaserCollider : MonoBehaviour
{
    public GameObject _spaceship;

    private void OnTriggerEnter(Collider collision)
    {
        //Debug.Log("Cible touchée");

        if (collision.gameObject.name == _spaceship.name)
        {
            // Détruire le laser
            Debug.Log("Cible touchée");

            Destroy(gameObject);
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        // do nothing
    }

    // Update is called once per frame
    void Update()
    {
        // do nothing
    }
}
