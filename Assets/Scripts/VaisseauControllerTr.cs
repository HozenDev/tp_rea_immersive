using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VaisseauControllerTr : MonoBehaviour
{
    private Transform _tf;
    private Transform _spaceship;

    float _translation;

    // Start is called before the first frame update
    void Start()
    {
        _tf = GetComponent<Transform>();
        //_spaceship = GameObject.Find("spaceShip").GetComponent<Transform>();

        _translation = 0;

        //_persoTf.SetParent(_tf);
    }

    // Update is called once per frame
    void Update()
    {
        _tf.Translate(Vector3.forward * _translation, Space.World);
    }


    /// <summary>
    /// Gets the Y value of the joystick. Called by the <c>XRJoystick.OnValueChangeY</c> event.
    /// </summary>
    /// <param name="y">The joystick's Y value</param>
    public void OnJoystickValueChangeY(float y)
    {
        _translation = -y;
    }
}
