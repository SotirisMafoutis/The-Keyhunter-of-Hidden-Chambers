using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PatrolState : BaseState
{
    public int waypointIndex;
    private float rotationSpeed = 5f;

    public override void Enter()
    {
        if (enemy == null || enemy.path == null) return;
        enemy.Agent.updateRotation = false;
        enemy.Agent.SetDestination(enemy.path.waypoints[waypointIndex].position);
    }

    public override void Perform()
    {
        if (enemy == null) return;

        // Τσέκαρε ΠΡΩΤΑ αν βλέπει τον player
        if (enemy.CanSeePlayer())
        {
            stateMachine.ChangeState(new AttackState());
            return; // ← σταμάτα αμέσως
        }

        PatrolCycle();
        FaceMovementDirection();
    }

    public override void Exit()
    {
        if (enemy == null) return;
        enemy.Agent.updateRotation = true;
    }

    public void PatrolCycle()
    {
        if (enemy == null || enemy.path == null) return;
        if (enemy.Agent.remainingDistance < 0.2f)
        {
            if (waypointIndex < enemy.path.waypoints.Count - 1)
                waypointIndex++;
            else
                waypointIndex = 0;

            enemy.Agent.SetDestination(enemy.path.waypoints[waypointIndex].position);
        }
    }

    private void FaceMovementDirection()
    {
        if (enemy == null) return;
        if (enemy.Agent.velocity.sqrMagnitude > 0.1f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(enemy.Agent.velocity.normalized);
            enemy.transform.rotation = Quaternion.Slerp(
                enemy.transform.rotation,
                targetRotation,
                Time.deltaTime * rotationSpeed
            );
        }
    }
}