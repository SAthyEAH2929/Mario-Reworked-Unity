using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class DeathBarrier : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Player player = other.GetComponent<Player>();

            if (player != null)
            {
                player.movement.enabled = false; // stop movement
            }

            GameManager.Instance.ResetLevel(1f); // respawn after 1 sec
        }
        else
        {
            Destroy(other.gameObject);
        }
    }
}