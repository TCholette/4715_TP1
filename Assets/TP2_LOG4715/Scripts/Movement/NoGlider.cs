using System;
using Unity.Properties;
using UnityEngine;

public class NoGlider : AbsGlider
{
    override public void PlayWindSound() {
        StopWindSound();
    }
    override public void FixedUpdateStrategy() {
    }

    override public void MoveStrategy(float direction)
    {
    }

    override public void JumpStrategy(bool isGrounded)
    {
    }

    override public bool PerformAirDirectionCheckStrategy()
    {
        return true;
    }
}
