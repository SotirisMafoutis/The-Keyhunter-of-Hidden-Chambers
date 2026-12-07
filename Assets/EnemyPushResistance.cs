using UnityEngine;
using UnityEngine.AI;

public class EnemyPushResistance: MonoBehaviour
{
    private NavMeshAgent agent;
    private Vector3 lockedPosition;
    private bool isLocked = false;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Κλειδωνει τη θεση οταν ο player αγγιζει
            lockedPosition = transform.position;
            isLocked = true;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isLocked = false;
        }
    }

    void LateUpdate()
    {
        if (isLocked && agent != null)
        {
            // Επιστρεφει στη κλειδωμενη θεση καθε frame
            agent.Warp(lockedPosition);
        }
    }
}