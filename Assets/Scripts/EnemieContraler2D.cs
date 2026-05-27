using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Health))]
public class EnemieContraler : EnemyBase
{
    private void FixedUpdate()
    {
        if (target == null)
        {
            FindTarget();
        }

        MoveHorizontalTowardTarget();
    }
}
