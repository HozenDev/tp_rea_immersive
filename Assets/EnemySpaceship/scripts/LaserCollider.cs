using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LaserCollider : MonoBehaviour
{
    private GameObject _source;
    private GameObject _target;

    private Transform _tf;
    private Transform _sourceTf;
    private Transform _targetTf;

    private Vector3 _targetPosition;
    private Vector3 _randomTargetDirection;

    public float _speed = 500f;
    public float _maxDistance = 500f;

    private bool _enabled = false;

    private void OnTriggerEnter(Collider collision)
    {
        if (collision.gameObject.name == _target.name)
        {
            // Détruire le laser
            Debug.Log("Cible touchée");

            // Infliger les dommages

            Destroy(gameObject);
        }
    }

    private void UpdateState()
    {
        _targetPosition = new Vector3(_targetTf.position.x, _targetTf.position.y, _targetTf.position.z);
        _targetPosition += _randomTargetDirection;

        if (Vector3.Distance(_tf.position, _sourceTf.position) > _maxDistance)
        {
            Debug.Log("Cible NON touchée");
            Destroy(gameObject);
        }
    }

    private void UpdatePosition()
    {
        float step = _speed * Time.deltaTime;
        _tf.Translate(0, step, 0);

        //_tf.position = Vector3.MoveTowards(_tf.position, _targetPosition, step);
    }

    public void Init(GameObject parent, GameObject target)
    {
        _tf = GetComponent<Transform>();

        _source = GameObject.Find(parent.name);
        _target = GameObject.Find(target.name);

        _source.TryGetComponent<Transform>(out _sourceTf);
        _targetTf = _target.GetComponent<Transform>();

        // move target a little to not being 100% precision hit

        _targetPosition = new Vector3(_targetTf.position.x, _targetTf.position.y, _targetTf.position.z);
        _randomTargetDirection = new Vector3(Random.Range(-50, 50), Random.Range(-10, 10), Random.Range(-50, 50));

        _targetPosition += _randomTargetDirection;

        _tf.LookAt(_targetPosition);
        _tf.Rotate(new Vector3(90, 0, 0));

        _maxDistance = 1.2f * Vector3.Distance(_tf.position, _targetTf.position);
        
        _enabled = true;
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (_enabled)
        {
            UpdateState();
            UpdatePosition();
        }
    }
}
