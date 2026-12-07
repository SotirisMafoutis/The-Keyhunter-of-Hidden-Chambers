using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public int health = 100;
    public int xpReward = 25;

    public void TakeDamage(int amount)
    {
        health -= amount;

        // Οταν χτυπηθει, επιτιθεται αμεσα
        Enemy e = GetComponent<Enemy>();
        if (e != null && health > 0)
        {
            if (e.stateMachine != null && !(e.stateMachine.activeState is AttackState))
            {
                e.stateMachine.ChangeState(new AttackState());

                // Ενημερωνει μουσικη
                if (!e.wasAwareOfPlayer && MusicManager.Instance != null)
                {
                    e.wasAwareOfPlayer = true;
                    MusicManager.Instance.EnemySpottedPlayer();
                }
            }
        }

        if (health <= 0)
        {
            LevelManager lm = FindObjectOfType<LevelManager>();
            if (e != null && MusicManager.Instance != null && e.wasAwareOfPlayer)
                MusicManager.Instance.EnemyLostPlayer();

            if (lm != null && e != null)
            {
                if (e.isSecretRoomEnemy)
                    lm.SecretEnemyKilled();
                else
                    lm.NormalEnemyKilled();
            }

            WeaponSystem ws = GameObject.FindGameObjectWithTag("Player")?.GetComponent<WeaponSystem>();
            if (ws != null) ws.AddXP(xpReward);

            Destroy(gameObject);
        }
    }
}