public class Glider : AbsGlider
{
    public override void FixedUpdateStrategy() {
        TryGlide();
    }

    public override void JumpStrategy(bool isGrounded) {
        return;
    }

    public override void MoveStrategy(float direction) {
        return;
    }

    public override bool PerformAirDirectionCheckStrategy() {
        return !isGliding;
    }
}
