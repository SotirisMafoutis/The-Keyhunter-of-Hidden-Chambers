using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AttackState : BaseState
{
    private float moveTimer;
    private float losePlayerTimer;
    private float shotTimer;

    public override void Enter()
    {
        enemy.agent.SetDestination(enemy.Player.transform.position);
    }

    public override void Exit()
    {

    }

    public override void Perform()
    {
        if (enemy.CanSeePlayer())
        {
            losePlayerTimer = 0;
            moveTimer += Time.deltaTime;
            shotTimer += Time.deltaTime;

            // Περιστροφή μόνο στον Y άξονα
            Vector3 dir = enemy.Player.transform.position - enemy.transform.position;
            dir.y = 0;
            if (dir != Vector3.zero)
                enemy.transform.rotation = Quaternion.LookRotation(dir);

            if (shotTimer > enemy.fireRate)
            {
                Shoot();
            }

            if (moveTimer > Random.Range(3, 7))
            {
                Vector2 randomCircle = Random.insideUnitCircle * 5;
                Vector3 randomPos = enemy.transform.position + new Vector3(randomCircle.x, 0, randomCircle.y);
                enemy.Agent.SetDestination(randomPos);
                moveTimer = 0;
            }
        }
        else
        {
            losePlayerTimer += Time.deltaTime;

            if (losePlayerTimer > 8 && !enemy.CanSeePlayer())
            {
                stateMachine.ChangeState(new PatrolState());
            }
        }
    }

    public void Shoot()
    {
        Transform gunbarrel = enemy.gunBarrel;

        Vector3 shootDirection = (enemy.Player.transform.position - gunbarrel.position).normalized;

        GameObject bullet = GameObject.Instantiate(
            Resources.Load("Prefabs/Bullet") as GameObject,
            gunbarrel.position,
            Quaternion.FromToRotation(Vector3.up, shootDirection)
        );

        bullet.GetComponent<Rigidbody>().velocity = shootDirection * 40;

        Bullet b = bullet.GetComponent<Bullet>();
        if (b != null)
        {
            b.damage = enemy.bulletDamage;
            b.ownerTag = "Enemy";
        }

        Debug.Log("Shoot");
        shotTimer = 0;
    }

    void Start() { }
    void Update() { }
}