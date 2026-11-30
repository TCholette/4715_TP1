using UnityEngine;

public class UiNavigator : MonoBehaviour
{
    [SerializeField] private GameObject _optionsMenu;
    public void ToggleOptions()
    {
        _optionsMenu.SetActive(!_optionsMenu.activeInHierarchy);
        if (_optionsMenu.activeInHierarchy) MusicControl.Instance.SetLowPass(3);
        else MusicControl.Instance.SetLowPass(0);
    }
}
