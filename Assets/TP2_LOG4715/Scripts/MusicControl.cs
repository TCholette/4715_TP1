using FMODUnity;
using UnityEngine;
using UnityEngine.InputSystem;

public class MusicControl : MonoBehaviour
{
    [SerializeField] private StudioEventEmitter _sound;
    public static MusicControl Instance;

    private void Awake() {
        if (Instance == null) {
            Instance = this;
        }
    }

    public void SetVolume(float volume)
    {
        _sound.EventInstance.setVolume(volume);
    }

    public void SetLowPass(int lowPass)
    {
        RuntimeManager.StudioSystem.setParameterByName("lowpass", lowPass);
    }

    public void StartMusic() {
        _sound.Play();
    }
}
