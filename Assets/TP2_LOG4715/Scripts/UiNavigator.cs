using UnityEngine;

public class UiNavigator : MonoBehaviour
{
    [SerializeField] private GameObject _optionsMenu;
    public void ToggleOptions()
    {
        _optionsMenu.SetActive(!_optionsMenu.activeInHierarchy);
        if (_optionsMenu.activeInHierarchy) SoundControl.Instance.SetLowPass(3);
        else SoundControl.Instance.SetLowPass(0);
    }
}
