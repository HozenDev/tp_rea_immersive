using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpaceshipGenerator : MonoBehaviour
{
    public EnemySpaceship _enemySpaceship;
    private Transform _generatorTransform;
    
    public GameObject _target;
    private Transform _targetTransform;

    private List<EnemySpaceship> _listOfEnemies;
    private int _currentNumberOfSpaceship = 0;
    public int _maxEnemies = 10;

    public float _destroyDelay = 1.0f;
    public float _createDelay = 1.0f;

    public float _distanceFromMainSpaceship = 1000.0f;

    public void CreateAnEnemySpaceship()
    {
        if (_currentNumberOfSpaceship < _maxEnemies) // verify to create an ennemy spaceship
        {
            EnemySpaceship es = Instantiate(_enemySpaceship, _generatorTransform);
            Transform es_t = es.GetComponent<Transform>();
            es_t.Translate(Random.Range(-200, 200), Random.Range(0, 200), -_distanceFromMainSpaceship + Random.Range(1, 10));
            es_t.LookAt(_targetTransform);
            es._target = GameObject.Find(_target.name);
            _listOfEnemies.Add(es);
            _currentNumberOfSpaceship++;
        }
    }

    public void DestroyEnemySpaceship()
    {
        foreach(EnemySpaceship es in _listOfEnemies)
        {
            if (es.isDead())
            {
                _listOfEnemies.Remove(es);
                _currentNumberOfSpaceship--;
            }
        }
    }

    IEnumerator SpaceshipCreator()
    {
        while (true)
        {
            yield return new WaitForSeconds(_createDelay);

            //Debug.Log("Coroutine: SpaceshipCreator treatment");
            CreateAnEnemySpaceship();
        }
    }

    IEnumerator SpaceshipDestructor()
    {
        while (true)
        {
            yield return new WaitForSeconds(_destroyDelay);

            //Debug.Log("Coroutine: SpaceshipDestructor treatment");
            DestroyEnemySpaceship();
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        _generatorTransform = GetComponent<Transform>();
        _listOfEnemies = new List<EnemySpaceship>(_maxEnemies);
        _targetTransform = _target.GetComponent<Transform>();

        StartCoroutine(SpaceshipCreator());
        StartCoroutine(SpaceshipDestructor());
    }

    // Update is called once per frame
    void Update()
    {
    }
}
