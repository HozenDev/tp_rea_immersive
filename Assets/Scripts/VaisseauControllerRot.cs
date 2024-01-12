using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VaisseauControllerRot : MonoBehaviour
{
    Transform _tf;
    float _rotation;
    public Material _skb;

    private float _rotated;

    // Start is called before the first frame update
    void Start()
    {
        _tf = GetComponent<Transform>();

        _rotated = 0f;
        _rotation = 0;
    }

    // Update is called once per frame
    void Update()
    {
        _rotated += _rotation;
        _tf.Rotate( _tf.up * _rotation);
        //_skb.SetFloat("_UVSec", _rotated);
        _skb.SetInt("_Rotation", -(int)_rotated);
        Debug.Log(_rotation + "  " + _rotated);
    }

    /// <summary>
    /// Gets the X value of the joystick. Called by the <c>XRJoystick.OnValueChangeX</c> event.
    /// </summary>
    /// <param name="x">The joystick's X value</param>
    public void OnJoystickValueChangeX(float x)
    {
        _rotation = x;
    }
}
