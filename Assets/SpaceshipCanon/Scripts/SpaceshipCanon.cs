using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;

public class SpaceshipCanon : MonoBehaviour
{
    private GameObject _target;
    private Transform _tf;

    public LaserCollider _laserPrefab;

    public float _attackDelay = 0.5f;

    public float _damage = 1.0f;

    IEnumerator Attack()
    {
        while (true)
        {
            if (Input.GetKey(KeyCode.Space))
            {
                LaserCollider laserbeam;

                laserbeam = Instantiate(_laserPrefab, _tf.position, _tf.rotation, _tf.parent);
                laserbeam.Init(gameObject, _damage);

                Debug.Log("FEU !!");

                yield return new WaitForSeconds(_attackDelay);
            }

            yield return new WaitForSeconds(0);
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        _tf = GetComponent<Transform>();

        _target = gameObject;

        StartCoroutine(Attack());
    }

    // Update is called once per frame
    void Update()
    {

    }
}
