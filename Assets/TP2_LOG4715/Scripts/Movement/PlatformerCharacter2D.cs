using FMODUnity;
using System;
using UnityEngine;
using UnityEngine.InputSystem;
public class PlatformerCharacter2D : MonoBehaviour
{

    [SerializeField] private Animator sphereAnim;
    [SerializeField] private float m_MaxSpeed = 10f;
    public float MaxSpeed { get { return m_MaxSpeed; } }
    [SerializeField] public float m_JumpForce = 400f;
    [SerializeField] public Collider2D m_headCollider;
    [SerializeField] public Collider2D m_feetCollider;
    [SerializeField] public float m_Deceleration;
    [SerializeField] public float m_AirDeceleration;
    [SerializeField] public float m_Acceleration;

    [SerializeField] private StudioEventEmitter _moveSound;
    private StudioEventEmitter _fallingSound;


    private bool _hasGlider;
    private bool m_Grounded;
    private Rigidbody2D m_Rigidbody2D;
    public Rigidbody2D Rigidbody { get { return m_Rigidbody2D; } }

    [HideInInspector] public bool m_FacingRight = true;

    private bool m_IsJumping = false;

    private float m_MoveDirection = 0f;

    [HideInInspector] public bool m_IsMoveDisabled = false;

    [SerializeField] private NoGlider _noGlider;
    private AbsGlider _gliderMechanic;
    public AbsGlider GliderMechanic { get { return _gliderMechanic; } }

    private void Awake()
    {
        m_Rigidbody2D = GetComponent<Rigidbody2D>();
        _gliderMechanic = _noGlider;
        _gliderMechanic.Init(this);
        _moveSound.Preload = true;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.otherCollider == m_feetCollider && collision.gameObject.CompareTag("Ground"))
        {
            PlayLandingSound();
            StopFallingSound();
            m_Grounded = true;
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.otherCollider == m_feetCollider && collision.gameObject.CompareTag("Ground"))
        {
            JumpGlider.JumpCount = 0;
            m_Grounded = true;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.otherCollider == m_feetCollider && collision.gameObject.CompareTag("Ground"))
        {
            m_Grounded = false;
        }
    }

    private void FixedUpdate()
    {
        _gliderMechanic.FixedUpdateStrategy();

        if (IsGrounded)
        {
            StopFallingSound();
            GliderHands.canWallGrab = true;
        } else {
            PlayFallingSound();
        }

        Move(m_MoveDirection);
        Jump();
    }

    public void RunDeathAnim()
    {
        sphereAnim.SetTrigger("die");
        SoundControl.Instance.SetLowPass(2);
        _moveSound.Stop();
        PlayDieSound();
    }
    public void RunRespawnAnim()
    {
        SoundControl.Instance.SetLowPass(0);
        sphereAnim.SetTrigger("respawn");
    }


    public bool IsGrounded
    {
        get => m_Grounded;
    }

    public void OnMove(InputAction.CallbackContext input)
    {
        m_MoveDirection = input.ReadValue<Vector2>().x;
    }
    public void Move(float direction)
    {
        if (m_IsMoveDisabled)
        {
            _moveSound.Stop();
            return;
        }

        _gliderMechanic.MoveStrategy(direction);

        if (direction != 0)
        {
            sphereAnim.SetBool("isWalking", true);
            if (m_Grounded)
            {
                if (!_moveSound.IsPlaying()) _moveSound.Play();
                float targetVelocityX = direction * m_MaxSpeed;
                m_Rigidbody2D.linearVelocityX = Mathf.MoveTowards(m_Rigidbody2D.linearVelocityX, targetVelocityX, m_Acceleration * Time.deltaTime);
            }
            else
            {
                _moveSound.Stop();
                float targetVelocityX = direction * m_MaxSpeed;
                m_Rigidbody2D.linearVelocityX = Mathf.MoveTowards(m_Rigidbody2D.linearVelocityX, targetVelocityX, m_Acceleration * Time.deltaTime);
            }

            if ((direction < 0) == m_FacingRight)
            {
                Flip();
            }
        }
        else if (direction == 0 && !m_Grounded && _gliderMechanic.PerformAirDirectionCheckStrategy())
        {
            _moveSound.Stop();
            sphereAnim.SetBool("isWalking", false);
            m_Rigidbody2D.linearVelocityX *= (float)Math.Exp(-m_AirDeceleration * Time.deltaTime);

            if (Mathf.Abs(m_Rigidbody2D.linearVelocityX) < 0.05f)
            {
                m_Rigidbody2D.linearVelocityX = 0f;
            }
        }
        else if (direction == 0 && m_Grounded)
        {
            _moveSound.Stop();
            sphereAnim.SetBool("isWalking", false);
            m_Rigidbody2D.linearVelocityX *= (float)Math.Exp(-m_Deceleration * Time.deltaTime);

            if (Mathf.Abs(m_Rigidbody2D.linearVelocityX) < 0.05f)
            {
                m_Rigidbody2D.linearVelocityX = 0f;
            }
        }
    }
    private void Jump()
    {
        if (m_IsJumping)
        {
            if (m_Grounded)
            {
                PlayJumpSound();
                float gliderMult = _gliderMechanic.jumpForceMultiplier;
                m_Rigidbody2D.linearVelocityY = m_JumpForce * gliderMult;
            }
        }
    }

    public void OnJump(InputAction.CallbackContext input)
    {
        if (input.performed)
        {
            m_IsJumping = true;
           _gliderMechanic.JumpStrategy(IsGrounded);
        }
        else if (input.canceled)
        {
            m_IsJumping = false;
        }
    }

    private void Flip()
    {
        m_FacingRight = !m_FacingRight;
        Vector3 theScale = transform.localScale;
        theScale.x *= -1;
        transform.localScale = theScale;
    }

    public void PlayJumpSound(int jumpNumber = 0) {
        StudioEventEmitter sound = gameObject.AddComponent<StudioEventEmitter>();
        sound.EventReference = RuntimeManager.PathToEventReference("event:/Robot/Jump");
        sound.Play();
        sound.SetParameter("jumpNumber", jumpNumber);
        Destroy(sound);
    }

    public void PlaySoundEvent(string eventName){
        StudioEventEmitter sound = gameObject.AddComponent<StudioEventEmitter>();
        sound.EventReference = RuntimeManager.PathToEventReference(eventName);
        sound.Play();
        Destroy(sound);
    }

    public StudioEventEmitter CreateSoundEvent(string eventName) {
        StudioEventEmitter sound = gameObject.AddComponent<StudioEventEmitter>();
        sound.EventReference = RuntimeManager.PathToEventReference(eventName);
        return sound;
    }

    private void PlayFallingSound() {
        if(_fallingSound == null) {
            _fallingSound = gameObject.AddComponent<StudioEventEmitter>();
            _fallingSound.EventReference = RuntimeManager.PathToEventReference("event:/Robot/Falling");
        }
        if(!_fallingSound.IsPlaying()) _fallingSound.Play();
    }

    public void StopFallingSound() {
        if (_fallingSound != null && _fallingSound.IsPlaying()) {
            _fallingSound.Stop();
        }
    }

    private void PlayLandingSound() {
        StudioEventEmitter sound = gameObject.AddComponent<StudioEventEmitter>();
        sound.EventReference = RuntimeManager.PathToEventReference("event:/Robot/Landing");
        sound.Play();
        Destroy(sound);
    }

    private void PlayEnableSound() {
        StudioEventEmitter sound = gameObject.AddComponent<StudioEventEmitter>();
        sound.EventReference = RuntimeManager.PathToEventReference("event:/Robot/Enable");
        sound.Play();
        Destroy(sound);
    }

    private void PlayDisableSound() {
        StudioEventEmitter sound = gameObject.AddComponent<StudioEventEmitter>();
        sound.EventReference = RuntimeManager.PathToEventReference("event:/Robot/Disable");
        sound.Play();
        Destroy(sound);
    }

    private void PlayDieSound() {
        StudioEventEmitter sound = gameObject.AddComponent<StudioEventEmitter>();
        sound.EventReference = RuntimeManager.PathToEventReference("event:/Robot/Die");
        sound.Play();
        Destroy(sound);
    }

    private void OpenGlider()
    {
        
        if (!_hasGlider)
        {
            return;
        }

        _gliderMechanic = GetComponent<GliderSelector>().GetCurrentGlider();
        
        _gliderMechanic.gameObject.SetActive(true);
        _gliderMechanic.isGliding = true;
        PlayEnableSound();
    }

    private void CloseGlider()
    {
        _gliderMechanic.gameObject.SetActive(false);
        _gliderMechanic.isGliding = false;
        _gliderMechanic = _noGlider;
        PlayDisableSound();
    }

    public void OnGlide(InputAction.CallbackContext input)
    {
        if (input.performed)
        {
            if (!_gliderMechanic.gameObject.activeSelf)
            {
                OpenGlider();
            }
            else
            {
                CloseGlider();
            }
        }
    }

    public void SwitchGlider(AbsGlider gliderMechanic)
    {
        gliderMechanic.Init(this);
        _hasGlider = true;
        bool wasActive = _gliderMechanic != _noGlider;
        _gliderMechanic.gameObject.SetActive(false);
        if (wasActive)
        {
            OpenGlider();
        }
    }
}
