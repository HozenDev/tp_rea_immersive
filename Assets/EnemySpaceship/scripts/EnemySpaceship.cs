using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpaceship : MonoBehaviour
{
    private Transform _spaceshipTransform;
    private GameObject _spaceship;

    public GameObject _target;
    private Transform _targetTransform;

    [SerializeField]
    [Tooltip("The projectile that's created")]
    public GameObject m_ProjectilePrefab = null;

    [Tooltip("The point that the project is created")]
    private Transform m_StartPoint = null;

    [SerializeField]
    [Tooltip("The speed at which the projectile is launched")]
    public float m_LaunchSpeed = 300.0f;

    public int _life;
    public int _damage;

    private GameObject _laserbeam;
    private Transform _laserbeamTransform;

    public int _probaAttack = 1; // pourcentage de chance d'attaquer

    public float _moveSpeed = 1.0f;

    public bool isDead()
    {
        return (_life == 0);
    }

    public void Move(Vector3 direction)
    {
        // move the spaceship to a direction
    }

    IEnumerator Attack()
    {
        if (_laserbeam == null)
        {
            int rand = Random.Range(0, 100);
            if (rand < _probaAttack)
            {
                Debug.Log("Attack(): " + rand);
                _laserbeam = Instantiate(m_ProjectilePrefab, m_StartPoint.position, m_StartPoint.rotation, null);
                _laserbeamTransform = _laserbeam.GetComponent<Transform>();
                _laserbeamTransform.LookAt(_targetTransform);
                _laserbeamTransform.Rotate(new Vector3(90, 0, 0));
                //_laserbeamTransform.rotation = Quaternion.LookRotation(_targetTransform.TransformPoint(_targetTransform.position) - _laserbeamTransform.TransformPoint(_laserbeamTransform.position),Vector3.up);
                yield return new WaitForSeconds(3);
            }
        }
        
    }

    public void Destroy()
    {
        // destroy this spaceship from the scene
    }

    public void Create()
    {
        // create the spaceship and appear in the scene
    }

    public void Move()
    {
        // move the spaceship
        transform.LookAt(_targetTransform);

        transform.Translate(_moveSpeed*Time.deltaTime, 0, 0);
    }

    // Start is called before the first frame update
    void Start()
    {
        _life = 100;
        _damage = 5;
        _spaceship = GetComponent<GameObject>();
        _spaceshipTransform = GetComponent<Transform>();

        m_StartPoint = transform;

        _target.TryGetComponent<Transform>(out _targetTransform);
    }

    void UpdateLaserBeam()
    {
        if (_laserbeam != null) {
            float step = m_LaunchSpeed * Time.deltaTime;
            _laserbeamTransform.position = Vector3.MoveTowards(_laserbeamTransform.position, _targetTransform.position, step);
        }
    }

    // Update is called once per frame
    void Update()
    {
        Move();
        StartCoroutine(Attack());
        UpdateLaserBeam();
    }
}
