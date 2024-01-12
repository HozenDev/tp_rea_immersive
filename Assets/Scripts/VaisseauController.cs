using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VaisseauController : MonoBehaviour
{
    Transform _tf;
    float _rotation;
    float _translation;
    //bool _moving;
    Transform _tfSpaceship;

    // Start is called before the first frame update
    void Start()
    {
        _tf = GetComponent<Transform>();
        _tfSpaceship = GameObject.Find("spaceShip").GetComponent<Transform>();

        _rotation = 0;
        _translation = 0;

        //_persoTf.SetParent(_tf);
    }

    // Update is called once per frame
    void Update()
    {
       // _tf.RotateAround(_translation, Vector3.up, _rotation);
        _tf.Translate(_tfSpaceship.forward * _translation);
    }

    /// <summary>
    /// Gets the X value of the joystick. Called by the <c>XRJoystick.OnValueChangeX</c> event.
    /// </summary>
    /// <param name="x">The joystick's X value</param>
    public void OnJoystickValueChangeX(float x)
    {
        _rotation = x;
    }

    /// <summary>
    /// Gets the Y value of the joystick. Called by the <c>XRJoystick.OnValueChangeY</c> event.
    /// </summary>
    /// <param name="y">The joystick's Y value</param>
    public void OnJoystickValueChangeY(float y)
    {
        _translation = y;
    }
}
