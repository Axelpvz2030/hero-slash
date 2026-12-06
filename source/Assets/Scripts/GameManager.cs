using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(AudioSource))]
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("References")]
    public DemonSpawner demonSpawner;

    [Header("UI Panels")]
    public GameObject mainMenuPanel;
    public GameObject difficultyPanel;
    public GameObject gameOverPanel;

    [Header("HUD & Text")]
    public TMP_Text timerText;
    public TMP_Text finalTimeText;

    [Header("Audio")]
    public AudioClip puffSound;
    public AudioClip gameOverSound;

    [Header("Game Over Settings")]
    public float gameOverDelay = 0.5f;

    private AudioSource sfxSource;
    private static bool isRestarting = false;
    private static float selectedMaxSpeedMultiplier = 2f; // Defaults to Normal (2)

    private bool isLoadingScene = false;
    private float survivalTime = 0f;
    private bool isPlaying = false;

    void Awake()
    {
        Instance = this;
        sfxSource = GetComponent<AudioSource>();
    }

    void Start()
    {
        ApplyDifficulty();

        if (isRestarting)
        {
            isRestarting = false;
            StartGame();
        }
        else
        {
            ShowMainMenu();
        }
    }

    void Update()
    {
        if (!isPlaying) return;

        survivalTime += Time.deltaTime;
        UpdateTimerUI();
    }

    private void ApplyDifficulty()
    {
        if (demonSpawner != null)
        {
            demonSpawner.maxSpeedMultiplier = selectedMaxSpeedMultiplier;
        }
    }

    private void HideAllUI()
    {
        if (mainMenuPanel != null) mainMenuPanel.SetActive(false);
        if (difficultyPanel != null) difficultyPanel.SetActive(false);
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        if (timerText != null) timerText.gameObject.SetActive(false);
    }

    public void ShowMainMenu()
    {
        isPlaying = false;
        HideAllUI();
        if (mainMenuPanel != null) mainMenuPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void OpenDifficultyMenu()
    {
        HideAllUI();
        if (difficultyPanel != null) difficultyPanel.SetActive(true);
    }

    // Wire Easy = 1, Normal = 2, Hard = 3 in the Button OnClick() inspector
    public void SetDifficulty(float maxSpeedMultiplier)
    {
        selectedMaxSpeedMultiplier = maxSpeedMultiplier;
        ApplyDifficulty();
        ShowMainMenu();
    }

    public void StartGame()
    {
        ApplyDifficulty();
        survivalTime = 0f;
        isPlaying = true;
        UpdateTimerUI();

        HideAllUI();
        if (timerText != null) timerText.gameObject.SetActive(true);
        Time.timeScale = 1f;
    }

    public void PlayPuffSound()
    {
        if (sfxSource != null && puffSound != null)
        {
            sfxSource.PlayOneShot(puffSound);
        }
    }

    private string FormatTime(float time)
    {
        int minutes = Mathf.FloorToInt(time / 60f);
        int seconds = Mathf.FloorToInt(time % 60f);
        return string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    private void UpdateTimerUI()
    {
        if (timerText == null) return;
        timerText.text = FormatTime(survivalTime);
    }

    public void TriggerGameOver()
    {
        isPlaying = false;
        HideAllUI();

        if (finalTimeText != null)
        {
            finalTimeText.text = "TIME SURVIVED: " + FormatTime(survivalTime);
        }

        StartCoroutine(ShowGameOverRoutine());
    }

    private IEnumerator ShowGameOverRoutine()
    {
        yield return new WaitForSeconds(gameOverDelay);

        if (gameOverPanel != null) gameOverPanel.SetActive(true);

        if (sfxSource != null && gameOverSound != null)
        {
            sfxSource.PlayOneShot(gameOverSound);
        }
    }

    public void RestartGame()
    {
        if (isLoadingScene) return;
        isLoadingScene = true;
        isRestarting = true;
        StartCoroutine(ReloadSceneRoutine());
    }

    public void ReturnToMainMenu()
    {
        if (isLoadingScene) return;
        isLoadingScene = true;
        isRestarting = false;
        StartCoroutine(ReloadSceneRoutine());
    }

    private IEnumerator ReloadSceneRoutine()
    {
        HideAllUI();

        if (EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
            EventSystem.current.enabled = false;
        }

        Time.timeScale = 1f;
        yield return null;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void QuitGame()
    {
        Debug.Log("Quitting game...");
        Application.Quit();
    }
}