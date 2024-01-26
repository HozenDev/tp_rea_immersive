using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VaisseauControllerRot : MonoBehaviour
{
    private Transform _tf;
    
    public Material _skb;

    private float _rotationX;
    private float _rotationZ;

    private float _rotatedX;
    private float _rotatedZ;

    // Start is called before the first frame update
    void Start()
    {
        _tf = GetComponent<Transform>();

        _rotatedX = 0f;
        _rotationX = 0;
    }

    // Update is called once per frame
    void Update()
    {
        _rotatedX += _rotationX;
        _rotatedZ += _rotationZ;

        _tf.Rotate(Vector3.up * _rotationX, Space.World);
        _tf.Rotate(Vector3.right * _rotationZ, Space.World);

        //_skb.SetFloat("_UVSec", _rotated);

        _skb.SetFloat("_RotationY", -_rotatedX);
        _skb.SetFloat("_RotationZ", -_rotatedZ);

        //Debug.Log(_rotationX + "  " + _rotatedX);
    }

    /// <summary>
    /// Gets the X value of the joystick. Called by the <c>XRJoystick.OnValueChangeX</c> event.
    /// </summary>
    /// <param name="x">The joystick's X value</param>
    public void OnJoystickValueChangeX(float x)
    {
        _rotationX = x;
    }

    public void OnJoystickValueChangeY(float y)
    {
        _rotationZ = -y;
    }
}
