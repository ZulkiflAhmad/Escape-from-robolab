using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;


public class GameManager : MonoBehaviour
{
    public int totalKeys = 3;
    public int collectedKeys = 0;

    public float timeRemaining = 60f;

    public TMP_Text keyText;
    public TMP_Text timerText;

    public TMP_Text exitUnlockedText;
    public TMP_Text mainMessage;

    public GameObject exitGlow;

    private bool gameEnded = false;

    void Start()
    {
        collectedKeys = 0;

        UpdateUI();

        // Hide messages at start
        if (exitUnlockedText != null)
            exitUnlockedText.enabled = false;

        if (mainMessage != null)
            mainMessage.text = "";

        // Portal glow OFF
        if (exitGlow != null)
            exitGlow.SetActive(false);

        Time.timeScale = 1f;
    }

    void Update()
{
    // RESTART ALWAYS WORKS
    if (gameEnded && Input.GetKeyDown(KeyCode.R))
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    

    // STOP TIMER IF GAME ENDED
    if (gameEnded)
        return;

    // TIMER
    timeRemaining -= Time.deltaTime;

    if (timerText != null)
        timerText.text = "Time: " + Mathf.Ceil(timeRemaining).ToString();

    // FAIL IF TIME RUNS OUT
    if (timeRemaining <= 0)
    {
        FailGame();
    }
}

    public void CollectKey()
    {
        collectedKeys++;

        UpdateUI();

        // ALL KEYS COLLECTED
        if (collectedKeys >= totalKeys)
        {
            if (exitUnlockedText != null)
                exitUnlockedText.enabled = true;

            if (exitGlow != null)
                exitGlow.SetActive(true);
        }
    }

    void UpdateUI()
    {
        if (keyText != null)
        {
            keyText.text =
                "Keys: " + collectedKeys + " / " + totalKeys;
        }
    }

    public void WinGame()
    {
        if (gameEnded) return;

        gameEnded = true;

        if (mainMessage != null)
        {
            mainMessage.text =
                "YOU ESCAPED!\n\nPRESS R TO RESTART";
        }

        Time.timeScale = 0f;
    }

    public void FailGame()
    {
        if (gameEnded) return;

        gameEnded = true;

        if (mainMessage != null)
        {
            mainMessage.text =
                "YOU FAILED!\n\nPRESS R TO RESTART";
        }

        Time.timeScale = 0f;
    }
}