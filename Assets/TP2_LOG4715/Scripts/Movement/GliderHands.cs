using FMODUnity;
using System.Collections;
using UnityEngine;
public class GliderHands : AbsGlider
{

    [SerializeField] private float _wallDurationSeconds = 0;
    [SerializeField] private float _wallSpeedMultiplier = 0.25f;
    [SerializeField] private float _wallFallMultiplier = 0.25f;
    [SerializeField] private float _wallJumpHorizontalForce = 400f;
    [SerializeField] public float m_WallJumpMoveDisableTime;
    [SerializeField] public float m_WallGrabRegenCooldownTime = 0.5f;
    [SerializeField] private Collider2D _collider;
    private const float GRAB_GRAVITY_COMPENSATION = 10f;

    private StudioEventEmitter _slidingSound;

    private bool _isTryingGrab = false;
    private bool _isWallGrabbing = false;
    private Coroutine _wallGrabRoutine;
    private Coroutine inputDisableRoutine;
    private float _wallDirection = 0;
    private float _lastWallDirection = 0;

    private float _wallTime = 0;

    public static bool canWallGrab = false;

    private void Awake() {
        _slidingSound = _character.CreateSoundEvent("event:/Robot/Sliding");
    }

    public override void FixedUpdateStrategy() {
        if (_character.IsGrounded)
        {
            _character.m_IsMoveDisabled = false;
            canWallGrab = true;
        }
        if (_isWallGrabbing) {
            _character.Rigidbody.linearVelocityX += _wallDirection * 0.25f;
            _character.Rigidbody.AddForceY(GRAB_GRAVITY_COMPENSATION * _character.Rigidbody.gravityScale);
        }
        else {
            _character.Rigidbody.linearVelocityX -= _wallDirection * 0.25f;
        }

        TryGlide();
    }

    public void OnCollisionEnter2D(Collision2D collision) {
        _isTryingGrab = true;
        if (collision.gameObject.CompareTag("Ground"))
        {
            JumpGlider.JumpCount = 0;
            float wallPosition = (collision.GetContact(0).point.x - transform.position.x);
            _wallDirection = wallPosition / Mathf.Abs(wallPosition);
            if (canWallGrab || _wallDirection != _lastWallDirection) _wallTime = 0;
            if (_wallGrabRoutine != null) {
                StopCoroutine(_wallGrabRoutine);
            }
            _wallGrabRoutine = StartCoroutine(WallGrabTimerRoutine());
        }
    }

    public void OnCollisionStay2D(Collision2D collision) {
        if (collision.gameObject.CompareTag("Ground")) {
            if (!_isWallGrabbing && _character.IsGrounded) {
                if (_wallGrabRoutine != null) {
                    StopCoroutine(_wallGrabRoutine);
                }
                _wallGrabRoutine = _character.StartCoroutine(WallGrabTimerRoutine());
                if (_slidingSound.IsPlaying()) _slidingSound.Stop();
            }

        }
    }

    public void OnCollisionExit2D(Collision2D collision) {
        _isTryingGrab = false;
        if (collision.gameObject.CompareTag("Ground")) {
            _lastWallDirection = _wallDirection;
            _isWallGrabbing = false;
            _character.StartCoroutine(WallGrabStopRoutine());
        }
    }

    public override void MoveStrategy(float direction) {
        if (_isWallGrabbing && direction * _wallDirection > 0) {
            _collider.sharedMaterial.friction = 0f;
            _character.Rigidbody.linearVelocityY = Mathf.Abs(direction) * _character.MaxSpeed * _wallSpeedMultiplier;
            _character.Rigidbody.linearVelocityX = 0;
            anim.SetTrigger("isClimbing");
            if (_slidingSound.IsPlaying()) _slidingSound.Stop();
            _character.StopFallingSound();
        }
        else if (_isTryingGrab) {
            _character.Rigidbody.linearVelocityY = Mathf.Abs(direction) * _character.MaxSpeed * _wallFallMultiplier;
            anim.SetTrigger("isGrabbing");
            if(!_slidingSound.IsPlaying()) _slidingSound.Play();
            _character.StopFallingSound();
        }
        else {
            anim.SetTrigger("isIdle");
            if(_slidingSound.IsPlaying()) _slidingSound.Stop();
        }
    }

    public void PlayClimbingSound() {
        _character.PlaySoundEvent("event:/Robot/Climbing");
    }

    public override void JumpStrategy(bool isGrounded) {
        if (_wallDirection != 0) {
            if (inputDisableRoutine != null) {
                _character.StopCoroutine(inputDisableRoutine);
            }
            _character.m_IsMoveDisabled = true;
            inputDisableRoutine = _character.StartCoroutine(WallJumpTimer());
            _character.Rigidbody.linearVelocityY = 0f;
            if (_wallDirection > 0) {
                Vector3 theScale = _character.transform.localScale;
                theScale.x = -Mathf.Abs(theScale.x);
                _character.transform.localScale = theScale;
                _character.m_FacingRight = false;
                _character.Rigidbody.AddForce(new Vector2(-_wallJumpHorizontalForce, _wallJumpHorizontalForce), ForceMode2D.Impulse);
                _character.PlayJumpSound();
            }
            else {
                Vector3 theScale = _character.transform.localScale;
                theScale.x = Mathf.Abs(theScale.x);
                _character.transform.localScale = theScale;
                _character.m_FacingRight = true;
                _character.Rigidbody.AddForce(new Vector2(_wallJumpHorizontalForce, _wallJumpHorizontalForce), ForceMode2D.Impulse);
                _character.PlayJumpSound();
            }
        }
    }

    public override bool PerformAirDirectionCheckStrategy() {
        return !isGliding && !_isWallGrabbing;
    }

    private IEnumerator WallGrabTimerRoutine() {
        _isWallGrabbing = true;
        while (_wallTime < _wallDurationSeconds) {
            _wallTime += Time.deltaTime;
            yield return new WaitForFixedUpdate();
        }
        _isWallGrabbing = false;
    }

    private IEnumerator WallGrabStopRoutine()
    {
        yield return new WaitForSeconds(0.05f);
        _wallDirection = 0;
        canWallGrab = false;
        yield return new WaitForSeconds(m_WallGrabRegenCooldownTime);
        canWallGrab = true;
    }

    private IEnumerator WallJumpTimer() {
        yield return new WaitForSeconds(m_WallJumpMoveDisableTime);
        _character.m_IsMoveDisabled = false;
    }
}
