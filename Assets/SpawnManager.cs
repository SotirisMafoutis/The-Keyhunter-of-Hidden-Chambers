using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private GameObject playerPrefab;

    void Awake()
    {
        SpawnPlayer();
    }

    private void SpawnPlayer()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        Debug.Log($"Player found: {player?.name} PlayerLook: {player?.GetComponent<PlayerLook>() != null}");

       
        if (player == null && playerPrefab != null && spawnPoint != null)
        {
            Instantiate(playerPrefab, spawnPoint.position, spawnPoint.rotation);
            Debug.Log("Player instantiated from prefab!");
            return;
        }

        if (player == null || spawnPoint == null) return;

        CharacterController cc = player.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;
        player.transform.position = spawnPoint.position;
        player.transform.rotation = spawnPoint.rotation;
        if (cc != null) cc.enabled = true;

        Debug.Log($"Player spawned at {spawnPoint.position}");
    }
}