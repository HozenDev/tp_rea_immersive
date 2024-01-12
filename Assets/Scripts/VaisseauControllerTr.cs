using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VaisseauControllerTr : MonoBehaviour
{
    Transform _tf;
    float _translation;

    // Start is called before the first frame update
    void Start()
    {
        _tf = GetComponent<Transform>();

        _translation = 0;

        //_persoTf.SetParent(_tf);
    }

    // Update is called once per frame
    void Update()
    {
        _tf.Translate(_tf.forward * _translation);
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
