using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public int defenseScore = 20;
    public float remainingTime = 180f;
    public bool isGameOver = false;
    public bool isWin = false;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Update()
    {
        if (isGameOver)
        {
            if (Input.GetKeyDown(KeyCode.R))
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            }
            return;
        }

        remainingTime -= Time.deltaTime;
        if (remainingTime <= 0f)
        {
            remainingTime = 0f;
            isGameOver = true;
            isWin = true;
        }
    }

    public void OnZombieBreached()
    {
        if (isGameOver) return;

        defenseScore -= 5;
        if (defenseScore <= 0)
        {
            defenseScore = 0;
            isGameOver = true;
            isWin = false;
        }
    }

    public void RepairDefense(int amount)
    {
        if (isGameOver) return;

        defenseScore += amount;
        if (defenseScore > 20)
        {
            defenseScore = 20;
        }
    }

    void OnGUI()
    {
        GUI.Box(new Rect(80, 15, 260, 135), "ZOMBIE LINE DEFENSE");
        GUI.Label(new Rect(90, 40, 240, 20), "Defense Score: " + defenseScore + " / 20");

        int minutes = Mathf.FloorToInt(remainingTime / 60f);
        int seconds = Mathf.FloorToInt(remainingTime % 60f);
        GUI.Label(new Rect(90, 60, 240, 20), string.Format("Time Left: {0:00}:{1:00}", minutes, seconds));

        if (WaveManager.Instance != null)
        {
            GUI.Label(new Rect(90, 80, 240, 20), "Wave: " + WaveManager.Instance.currentWave);
            if (WaveManager.Instance.isIntermission)
            {
                GUI.Label(new Rect(90, 100, 240, 20), "Status: Wave Cleared! Resting...");
            }
            else
            {
                GUI.Label(new Rect(90, 100, 240, 20), "Zombies Remaining: " + WaveManager.Instance.activeZombiesCount);
            }
        }

        if (isGameOver)
        {
            GUI.Box(new Rect(Screen.width / 2 - 150, Screen.height / 2 - 60, 300, 120), "GAME RESULT");
            string resultText = isWin ? "VICTORY! YOU DEFENDED THE CITY!" : "DEFEAT! WALL BREACHED!";
            GUI.Label(new Rect(Screen.width / 2 - 110, Screen.height / 2 - 20, 260, 30), resultText);
            GUI.Label(new Rect(Screen.width / 2 - 95, Screen.height / 2 + 15, 220, 30), "Press 'R' to Restart");
        }

        if (PlayerController.FindFirstObjectByType<PlayerController>() != null)
        {
            int hp = PlayerController.FindFirstObjectByType<PlayerController>().currentHealth;
            GUI.Label(new Rect(90, 120, 240, 20), "Player HP: " + hp + " / 50");
        }
    }
}

