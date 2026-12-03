using UnityEngine;

public class UiNavigator : MonoBehaviour
{
    [SerializeField] private GameObject _optionsMenu;
    public void ToggleOptions()
    {
        if (_optionsMenu.activeInHierarchy)
        {
            _optionsMenu.SetActive(false);
            PlayerEventManager.Instance.ReactivatePlayer();
        }
        else
        {
            _optionsMenu.SetActive(true);
            PlayerEventManager.Instance.DeactivatePlayer();
        }
        if (_optionsMenu.activeInHierarchy) SoundControl.Instance.SetLowPass(3);
        else SoundControl.Instance.SetLowPass(0);
    }
}
