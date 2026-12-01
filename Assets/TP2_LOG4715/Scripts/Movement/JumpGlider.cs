using UnityEngine;

public class JumpGlider : AbsGlider
{
    [SerializeField] private float _maxJumpCount = 0;
    public static int JumpCount = 0;
    [SerializeField] private Sprite inflated;
    [SerializeField] private Sprite popped;
    [SerializeField] private SpriteRenderer sprite;
    public override void FixedUpdateStrategy() {
        TryGlide();
        if (JumpCount == 0)
        {
            sprite.sprite = inflated;
        }
        else
        {
            sprite.sprite = popped;
        }
    }

    public override void JumpStrategy(bool isGrounded) {
        if (_maxJumpCount > JumpCount /*&& !_character.GetComponent<Rubberband>().isInRubberband*/) {
            if (!isGrounded)
            {
                JumpCount++;
                _character.PlayJumpSound(JumpCount);
            }
            _character.Rigidbody.linearVelocity = new Vector2(_character.Rigidbody.linearVelocityX, _character.m_JumpForce);
        }
    }

    public override void MoveStrategy(float direction) {
        return;
    }

    public override bool PerformAirDirectionCheckStrategy() {
        return !isGliding;
    }
}
