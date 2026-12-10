using FMODUnity;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class Rubberband : MonoBehaviour
{
    [SerializeField] private float rubberbandForce = 50;
    [HideInInspector] public bool isInRubberband = false;
    private bool jumped = false;
    [SerializeField] private float maxTimeSec = 1;
    [SerializeField] private float minJumpMod = 0.5f;
    [SerializeField] private float horizontalExtraForce = 1.5f;

    [SerializeField] PlatformerCharacter2D _character;
    private StudioEventEmitter _rubberSound;

    private InputAction _aim;

    private bool _isJumping = false;

    private Coroutine stretchRoutine;

    [SerializeField] private LineRenderer timer;

    private void Awake() {
        _rubberSound = _character.CreateSoundEvent("event:/Interactions/RepulsorCharge");
        _aim = InputSystem.actions.FindAction("Look");
    }

    public void OnTriggerEnter2D(Collider2D col)
    {
        if (col.gameObject.layer == LayerMask.NameToLayer("rubberband"))
        {
            JumpGlider.JumpCount = 0;
            if (_isJumping)
            {
                if (stretchRoutine != null)
                {
                    StopCoroutine(stretchRoutine);
                    _rubberSound.Stop();
                    _character.PlaySoundEvent("event:/Interactions/RepulsorEject");
                }
                StartCoroutine(Timer());
            }
            isInRubberband = true;
            jumped = false;
        }
    }

    public void OnTriggerStay2D(Collider2D col)
    {
        if (!jumped && col.gameObject.layer == LayerMask.NameToLayer("rubberband"))
        {
            transform.position = col.transform.position;
            GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
        }
    }

    public void OnTriggerExit2D(Collider2D col)
    {
        if (col.gameObject.layer == LayerMask.NameToLayer("rubberband"))
        {
            isInRubberband = false;
            _rubberSound.Stop();
        }
    }

    public void OnJump(InputAction.CallbackContext input)
    {

        if (input.performed)
        {
            _isJumping = true;
            if (isInRubberband)
            {
                if (stretchRoutine != null)
                {
                    _rubberSound.Stop();
                    StopCoroutine(stretchRoutine);
                }
                StartCoroutine(Timer());
            }
        }

        if (input.canceled)
        {
            _isJumping = false;
            if (isInRubberband)
            {
                if (stretchRoutine != null)
                {
                    StopCoroutine(stretchRoutine);
                }

                timer.gameObject.SetActive(false);

                var durationRatio = (float)input.duration / maxTimeSec;
                var forceMod = Mathf.Clamp(durationRatio, minJumpMod, 1);
                var rigid = GetComponent<Rigidbody2D>();
                Vector3 sendDirection;
                if (_aim.activeControl.device is Mouse) {
                    sendDirection = GetDirectionFromMousePosition(_aim.ReadValue<Vector2>());
                } else {
                    sendDirection = _aim.ReadValue<Vector2>();
                }

                    rigid.AddForce(forceMod * rubberbandForce * new Vector3(sendDirection.normalized.x * horizontalExtraForce, sendDirection.normalized.y), ForceMode2D.Impulse);
                jumped = true;
                _rubberSound.Stop();
                _character.PlaySoundEvent("event:/Interactions/RepulsorEject");
            }
        }
    }

    private Vector3 GetDirectionFromMousePosition(Vector2 mousePosition) {
        Vector3 mousePos = mousePosition;
        mousePos.z = 10f;
        return Camera.main.ScreenToWorldPoint(mousePos) - transform.position;
    }


    private IEnumerator Timer()
    {
        float time = 0;
        timer.gameObject.SetActive(true);
        _rubberSound.Play();
        while (time < maxTimeSec)
        {
            time += Time.deltaTime;

            float maxDelta = 1;
            float delta = Mathf.Lerp(0, maxDelta, time / maxTimeSec);
            _rubberSound.SetParameter("RepulsorCharge", delta);

            timer.SetPosition(0, new Vector3(transform.position.x - delta, timer.transform.position.y + 2, transform.position.z));
            timer.SetPosition(1, new Vector3(transform.position.x + delta, timer.transform.position.y + 2, transform.position.z));
            yield return null;
        }
    }
}
