using FMODUnity;
using UnityEngine;
using UnityEngine.InputSystem;

public class MusicVolumeControl : MonoBehaviour
{
    [SerializeField] private StudioEventEmitter _sound;

    public void SetVolume(float volume)
    {
        _sound.EventInstance.setVolume(volume);
    }
}
