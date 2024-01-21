using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR;

public class SpaceshipCanon : MonoBehaviour
{
    private GameObject _target;
    private Transform _tf;

    public LaserCollider _laserPrefab;

    public float _attackDelay = 0.5f;

    public float _damage = 1.0f;

    public InputActionProperty _leftTriggerAction;
    public InputActionProperty _rightTriggerAction;
    public Animator _handAnimator;

    private bool _attacking = false;

    public void StopAttacking()
    {
        _attacking = false;
        StopCoroutine(Attack());
    }

    public void StartAttacking()
    {
        _attacking = true;
        StartCoroutine(Attack());
    }

    public IEnumerator Attack()
    {
        while (_attacking == true)
        {
            float _leftTriggerValue = _leftTriggerAction.action.ReadValue<float>();
            float _rightTriggerValue = _rightTriggerAction.action.ReadValue<float>();

            // if (Input.GetKey(KeyCode.Space))
            if (_leftTriggerValue > 0 || _rightTriggerValue > 0)
            {
                LaserCollider laserbeam;

                laserbeam = Instantiate(_laserPrefab, _tf.position, _tf.rotation, _tf.parent);
                laserbeam.Init(gameObject, _damage);

                Debug.Log(gameObject.name + "a fait feu !!");

                yield return new WaitForSeconds(_attackDelay);
            }

            yield return new WaitForSeconds(0);
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        _attacking = false;

        _tf = GetComponent<Transform>();

        _target = gameObject;

        //StartCoroutine(Attack());
    }

    // Update is called once per frame
    void Update()
    {

    }
}
