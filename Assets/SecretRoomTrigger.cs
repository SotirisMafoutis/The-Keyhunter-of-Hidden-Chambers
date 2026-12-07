using UnityEngine;

public class SecretRoomTrigger : MonoBehaviour
{
    private LevelManager levelManager;

    void Start()
    {
        levelManager = FindObjectOfType<LevelManager>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (levelManager != null)
                levelManager.PlayerEnteredSecretRoom();
        }
    }
}