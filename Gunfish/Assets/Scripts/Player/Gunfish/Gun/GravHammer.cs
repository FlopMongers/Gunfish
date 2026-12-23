using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GravHammer : Sword
{
    public float HammerTorque = 10;

    protected override void _Fire() {
        base._Fire();
        // apply angular impulse based on current angular momentum
        // if Movement is set, apply in that direction
        // otherwise use angular momentum of middle segment
        gunfish.RotateMovement(
            (Vector2.SqrMagnitude(gunfish.movement) > float.Epsilon)
                ? gunfish.movement
                : new Vector2(gunfish.MiddleSegment.GetComponent<Rigidbody2D>().angularVelocity, 0),
            gunfish.MiddleSegmentIndex, HammerTorque, ForceMode2D.Impulse);
    
    }
}
