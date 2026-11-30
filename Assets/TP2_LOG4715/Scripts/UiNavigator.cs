using UnityEngine;

public class UiNavigator : MonoBehaviour
{
    [SerializeField] private GameObject _optionsMenu;
    public void ToggleOptions()
    {
        _optionsMenu.SetActive(!_optionsMenu.activeInHierarchy);
    }
}
