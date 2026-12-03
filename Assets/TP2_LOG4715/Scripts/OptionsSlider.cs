using UnityEngine;
using UnityEngine.UI;

public class OptionsSlider : MonoBehaviour
{
    [SerializeField] private Slider slider;
    [SerializeField] private string bus;

    private void Awake()
    {
        GetGameplayVolume();
    }
    public void SetMusicVolume(float volume)
    {
        SoundControl.Instance.SetVolume("bus:/Music", volume);
    }
    public void SetEnvironmentVolume(float volume)
    {
        SoundControl.Instance.SetVolume("bus:/Environment", volume);
    }
    public void SetGameplayVolume(float volume)
    {
        SoundControl.Instance.SetVolume("bus:/Gameplay", volume);
    }

    public void GetGameplayVolume()
    {
        if (SoundControl.Instance != null)
        {
            slider.value = SoundControl.Instance.GetVolume(bus);
        }
    }
}
