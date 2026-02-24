using UnityEngine;

public class PlayerSpawner : MonoBehaviour
{
    public GameObject marioPrefab;

    void Start()
    {
        GameObject newPlayer =
        Instantiate(marioPrefab, transform.position, Quaternion.identity);

        // 🔴 THIS SETS START RESPAWN POSITION
        GameManager.Instance.respawnPosition = transform.position;

        SideScrollingCamera cam = FindObjectOfType<SideScrollingCamera>();
        if (cam != null)
        {
            cam.SetTarget(newPlayer.transform);
        }
    }
}