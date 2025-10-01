using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    private int enemiesKilled = 0;

    [Header("UI References")]
    [SerializeField] private TextMeshProUGUI killCounterText;
    [SerializeField] private Slider healthBar;
    [SerializeField] private TextMeshProUGUI healthText;

    [Header("Level Progression")]
    [SerializeField] private int killsToNextLevel = 2;
    [SerializeField] private string nextSceneName = "Nivel2";

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        UpdateUI();
    }

    public void AddKill()
    {
        enemiesKilled++;
        UpdateUI();

        if (enemiesKilled >= killsToNextLevel)
            LoadNextLevel();
    }

    private void UpdateUI()
    {
        if (killCounterText != null)
            killCounterText.text = "Kills: " + enemiesKilled;
    }

    public void UpdateHealthUI(int currentHealth, int maxHealth)
    {
        if (healthBar != null)
        {
            healthBar.maxValue = maxHealth;
            healthBar.value = currentHealth;
        }

        if (healthText != null)
            healthText.text = "HP: " + currentHealth + "/" + maxHealth;
    }

    public void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private void LoadNextLevel()
    {
        SceneManager.LoadScene(nextSceneName);
    }
}


