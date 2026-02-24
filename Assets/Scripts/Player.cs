using UnityEngine;

[RequireComponent(typeof(PlayerMovement))]
[RequireComponent(typeof(DeathAnimation))]
public class Player : MonoBehaviour
{
    public PlayerMovement movement { get; private set; }
    private DeathAnimation deathAnimation;

    public bool starpower { get; private set; }

    private void Awake()
    {
        movement = GetComponent<PlayerMovement>();
        deathAnimation = GetComponent<DeathAnimation>();
        deathAnimation.enabled = false;
    }

    public void Hit()
    {
        if (!starpower)
        {
            Die();
        }
    }

    public void Die()
    {
        movement.enabled = false;
        deathAnimation.enabled = true;
    }

    public void Respawn()
    {
        movement.enabled = true;
        deathAnimation.enabled = false;
    }

    public void Grow()
    {
        movement.Grow();
    }

    public void Shrink()
    {
        movement.Shrink();
    }

    public void Starpower(float duration)
    {
        StartCoroutine(StarpowerRoutine(duration));
    }

    private System.Collections.IEnumerator StarpowerRoutine(float duration)
    {
        starpower = true;
        yield return new WaitForSeconds(duration);
        starpower = false;
    }
}