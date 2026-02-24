using UnityEngine;
using UnityEngine.SceneManagement;

[DefaultExecutionOrder(-1)]
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public int world { get; private set; } = 1;
    public int stage { get; private set; } = 1;
    public int lives { get; private set; } = 3;
    public int coins { get; private set; } = 0;

    public Vector3 respawnPosition;   // ✅ Checkpoint Position

    private void Awake()
    {
        if (Instance != null) {
            DestroyImmediate(gameObject);
        } else {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }

    private void OnDestroy()
    {
        if (Instance == this) {
            Instance = null;
        }
    }

    private void Start()
    {
        Application.targetFrameRate = 60;
        NewGame();
    }

    public void NewGame()
    {
        lives = 3;
        coins = 0;
        LoadLevel(1, 1);
    }

    public void GameOver()
    {
        NewGame();
    }

    public void LoadLevel(int world, int stage)
    {
        this.world = world;
        this.stage = stage;
        SceneManager.LoadScene($"{world}-{stage}");
    }

    public void NextLevel()
    {
        LoadLevel(world, stage + 1);
    }

    public void ResetLevel(float delay)
    {
        CancelInvoke(nameof(ResetLevel));
        Invoke(nameof(ResetLevel), delay);
    }

    // ✅ MODIFIED
    public void ResetLevel()
    {
        lives--;

        if (lives > 0)
        {
            RespawnPlayer();   // 🔁 Respawn instead of Reload
        }
        else
        {
            GameOver();
        }
    }

  public void RespawnPlayer()
{
    GameObject player = GameObject.FindGameObjectWithTag("Player");

    if (player != null)
    {
        player.transform.position = respawnPosition + Vector3.up * 1f;

        Player p = player.GetComponent<Player>();
        if (p != null)
        {
            p.Respawn();
        }

        SideScrollingCamera cam = FindObjectOfType<SideScrollingCamera>();
        if (cam != null)
        {
            cam.SetTarget(player.transform);
        }
    }
}
    public void AddCoin()
    {
        coins++;

        if (coins == 100)
        {
            coins = 0;
            AddLife();
        }
    }

    public void AddLife()
    {
        lives++;
    }
}