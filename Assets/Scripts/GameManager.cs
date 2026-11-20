using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(AudioSource))]
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("UI Panels")]
    public GameObject mainMenuPanel;
    public GameObject gameOverPanel;

    [Header("HUD & Text")]
    public TMP_Text timerText;
    public TMP_Text finalTimeText;

    [Header("Audio")]
    public AudioClip puffSound;
    public AudioClip gameOverSound;

    [Header("Game Over Settings")]
    public float gameOverDelay = 0.5f; // Lets the puff particle finish playing

    private AudioSource sfxSource;
    private static bool isRestarting = false;
    private float survivalTime = 0f;
    private bool isPlaying = false;

    void Awake()
    {
        Instance = this;
        sfxSource = GetComponent<AudioSource>();
    }

    void Start()
    {
        if (gameOverPanel != null) gameOverPanel.SetActive(false);

        if (isRestarting)
        {
            isRestarting = false;
            StartGame();
        }
        else
        {
            if (mainMenuPanel != null) mainMenuPanel.SetActive(true);
            if (timerText != null) timerText.gameObject.SetActive(false);
            Time.timeScale = 0f;
        }
    }

    void Update()
    {
        if (!isPlaying) return;

        survivalTime += Time.deltaTime;
        UpdateTimerUI();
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

    public void StartGame()
    {
        survivalTime = 0f;
        isPlaying = true;
        UpdateTimerUI();

        if (mainMenuPanel != null) mainMenuPanel.SetActive(false);
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        if (timerText != null) timerText.gameObject.SetActive(true);
        Time.timeScale = 1f;
    }

    public void TriggerGameOver()
    {
        isPlaying = false;

        if (timerText != null) timerText.gameObject.SetActive(false);

        if (finalTimeText != null)
        {
            finalTimeText.text = "TIME " + FormatTime(survivalTime);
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
        if (isRestarting) return;
        isRestarting = true;
        StartCoroutine(RestartRoutine());
    }

    private IEnumerator RestartRoutine()
    {
        if (EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
        }

        Time.timeScale = 1f;
        yield return null;
        SceneManager.LoadSceneAsync(SceneManager.GetActiveScene().buildIndex);
    }

    public void QuitGame()
    {
        Debug.Log("Quitting game...");
        Application.Quit();
    }
}