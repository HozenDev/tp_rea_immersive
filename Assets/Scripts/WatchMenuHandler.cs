using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace UnityEngine.XR.Content.Interaction
{

    public class WatchMenuHandler : MonoBehaviour
    {
        LocomotionManager _locManager;
        float _globalVolume;
        public Slider _soundSlider; 

        // Start is called before the first frame update
        void Start()
        {
            _locManager = GetComponent<LocomotionManager>();
            _soundSlider.normalizedValue = AudioListener.volume;
        }

        // Update is called once per frame
        void Update()
        {

        }

        public void toggleSnapTurn(bool snap)
        {
            _locManager.rightHandTurnStyle = snap ? LocomotionManager.TurnStyle.Snap : LocomotionManager.TurnStyle.Smooth;
        }

        public void toggleComfortMode(bool comfort)
        {
            _locManager.enableComfortMode = comfort;
        }

        public void QuitGame()
        {
            SceneManager.LoadScene("StartScene");
            _soundSlider.normalizedValue = AudioListener.volume;
        }

        public void RestartGame()
        {
            SceneManager.LoadScene("Main_scene");
            _soundSlider.normalizedValue = AudioListener.volume;
        }

        public void AdjustVolume(float volume)
        {
            AudioListener.volume = volume;
            _globalVolume = volume;
        }
    }
}