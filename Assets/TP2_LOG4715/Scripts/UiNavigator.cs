using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UiNavigator : MonoBehaviour
{
    [SerializeField] private GameObject _optionsMenu;
    [SerializeField] private GameObject _navigationMenu;
    [SerializeField] private Selectable slider;
    public void EnableOptions()
    {
        _optionsMenu.SetActive(true);
        PlayerEventManager.Instance.DeactivatePlayer();
        Time.timeScale = 0;
        EventSystem.current.SetSelectedGameObject(slider.gameObject);
        if (_optionsMenu.activeInHierarchy) SoundControl.Instance.SetLowPass(3);
        else SoundControl.Instance.SetLowPass(0);
    }


    public void DisableOptions() {
        Time.timeScale = 1;
        if (_optionsMenu.activeInHierarchy) {
            _optionsMenu.SetActive(false);
            PlayerEventManager.Instance.ReactivatePlayer();
            if (_navigationMenu != null) {
                EventSystem.current.SetSelectedGameObject(_navigationMenu);
            }
        }
    }

    public void ToggleMenu() {
        if (_optionsMenu.activeInHierarchy) {
            DisableOptions();
        } else EnableOptions();
    }

}
