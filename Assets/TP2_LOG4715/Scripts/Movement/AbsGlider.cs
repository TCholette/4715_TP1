using FMODUnity;
using System;
using Unity.Properties;
using UnityEngine;

public abstract class AbsGlider : MonoBehaviour
{
    [HideInInspector] public bool isGliding = false;
    public float jumpForceMultiplier = 1f;
    //protected static float _jumpCount = 0;
    [SerializeField] public Animator anim;

    protected PlatformerCharacter2D _character;

    protected StudioEventEmitter _windSound;

    [SerializeField] private float stabilisationSpeed = 2f;
    [SerializeField] protected float _gliderMaxDescentSpeed = 100;
    public void Init(PlatformerCharacter2D character) {
        if (_character == null) {
            _character = character;
        }
    }

    virtual public void PlayWindSound() {
        if (_character != null && _windSound == null) {
            _windSound = _character.CreateSoundEvent("event:/Interactions/WindGliding");
        }
        if(!_windSound.IsPlaying())_windSound.Play();
    }

    public void StopWindSound() {
        if (_windSound != null) {
            _windSound.Stop();
        }
    }


    protected void TryGlide() {
        if (isGliding && !_character.IsGrounded && _character.Rigidbody.linearVelocityY < -_gliderMaxDescentSpeed) {
            _character.Rigidbody.linearVelocityY = Mathf.Lerp(_character.Rigidbody.linearVelocityY, -_gliderMaxDescentSpeed, stabilisationSpeed / -_character.Rigidbody.linearVelocityY);
        }
    }

    abstract public void FixedUpdateStrategy();

    abstract public void MoveStrategy(float direction);

    abstract public void JumpStrategy(bool isGrounded);

    abstract public bool PerformAirDirectionCheckStrategy();
}
