using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VaisseauController : MonoBehaviour
{
    Transform _tf;
    Vector3 _rotation;
    Vector3 _translation;
    //bool _moving;
    //Transform _persoTf;

    // Start is called before the first frame update
    void Start()
    {
        _tf = GetComponent<Transform>();
        //_persoTf = GameObject.Find("XR Origin Preconfigured").GetComponent<Transform>();

        _rotation = new Vector3(0, 0, 0);
        _translation = new Vector3(0, 0, 0);

        //_persoTf.SetParent(_tf);
    }

    // Update is called once per frame
    void Update()
    {
        _tf.Rotate(_rotation);
        _tf.position = _translation;
    }

    /// <summary>
    /// Gets the X value of the joystick. Called by the <c>XRJoystick.OnValueChangeX</c> event.
    /// </summary>
    /// <param name="x">The joystick's X value</param>
    public void OnJoystickValueChangeX(float x)
    {
        _rotation.y = x;
    }

    /// <summary>
    /// Gets the Y value of the joystick. Called by the <c>XRJoystick.OnValueChangeY</c> event.
    /// </summary>
    /// <param name="y">The joystick's Y value</param>
    public void OnJoystickValueChangeY(float y)
    {
        _translation.x += y;
    }
}
