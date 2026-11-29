public class Glider : AbsGlider
{
    public override void FixedUpdateStrategy() {
        ResetJumps();
        TryGlide();
    }

    public override void JumpStrategy() {
        return;
    }

    public override void MoveStrategy(float direction) {
        return;
    }

    public override bool PerformAirDirectionCheckStrategy() {
        return !isGliding;
    }
}
