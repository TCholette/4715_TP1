using FMODUnity;
using UnityEngine;

public class MoveSoundPlayer : MonoBehaviour
{
    [SerializeField] private StudioEventEmitter _moveSound;

    public void PlayMoveSound() {
        _moveSound.EventReference = RuntimeManager.PathToEventReference("event:/Robot/Move");
        _moveSound.Play();
    }
}
