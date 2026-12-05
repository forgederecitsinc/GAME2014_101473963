using UnityEngine;

// Opossum-specific enemy that currently uses the base patrol behavior.
public class OpossumEnemy : EnemyBase
{
    // Keep the patrol override available for future opossum-specific behavior.
    protected override void Patrol()
    {
        base.Patrol();
    }
}
