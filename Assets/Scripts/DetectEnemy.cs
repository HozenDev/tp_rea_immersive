using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

public class DetectEnemy : MonoBehaviour
{
    private List<EnemySpaceship> _enemy;
    private int _numberOfEnemies = 0;

    private void OnTriggerEnter(Collider other)
    {
        EnemySpaceship es = other.GetComponent<EnemySpaceship>();
        if (es != null)
        {
            Debug.Log("Ennemi perçu");
            _enemy.Add(es);
            _numberOfEnemies++;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        EnemySpaceship es = other.GetComponent<EnemySpaceship>();
        if (es != null)
        {
            Debug.Log("Ennemi disparu");
            _enemy.Remove(es);
            _numberOfEnemies--;
        }
    }

    public EnemySpaceship GetEnemy()
    {
        if (_numberOfEnemies > 0)
        {
            return _enemy.First();
        }
        return null;
    }

    public void RemoveEnemy()
    {
        _enemy.Remove(_enemy.First());
    }

    // Start is called before the first frame update
    void Start()
    {
        _enemy = new List<EnemySpaceship>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
