using FMOD.Studio;
using FMODUnity;
using UnityEngine;
using UnityEngine.InputSystem;

public class SoundControl : MonoBehaviour
{
    [SerializeField] private StudioEventEmitter _sound;
    public static SoundControl Instance;

    private void Awake() {
        if (Instance == null) {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        SetMusicVolume(0.5f);
        SetGameplayVolume(0.5f);
        SetEnvironmentVolume(0.5f);
        _sound.Play();
    }


    public void SetMusicVolume(float volume) {
        SetVolume("bus:/Music", volume);
    }
    public void SetEnvironmentVolume(float volume) {
        SetVolume("bus:/Environment", volume);
    }
    public void SetGameplayVolume(float volume) {
        SetVolume("bus:/Gameplay", volume);
    }
    public void SetVolume(string bus, float volume)
    {
        Bus foundBus = RuntimeManager.GetBus(bus);
        foundBus.setVolume(volume);
    }

    public float GetVolume(string bus)
    {
        Bus foundBus = RuntimeManager.GetBus(bus);
        float volume = 0f;
        foundBus.getVolume(out volume);
        return volume;
    }

    public void SetLowPass(int lowPass)
    {
        RuntimeManager.StudioSystem.setParameterByName("lowpass", lowPass);
    }

    public void StartMusic() {
        RuntimeManager.StudioSystem.setParameterByNameWithLabel("stage", "Start");
        _sound.Play();
    }

    public void StopMusic() {
        _sound.Stop();
    }
}
