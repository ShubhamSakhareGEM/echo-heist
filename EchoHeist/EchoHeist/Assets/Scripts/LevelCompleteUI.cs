using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelCompleteUI : MonoBehaviour
{
    public static LevelCompleteUI Instance { get; private set; }

    [Header("UI")]
    [SerializeField] private GameObject levelCompletePanel;
    [SerializeField] private TMP_Text titleText;

    [SerializeField] private Button nextLevelButton;
    [SerializeField] private TMP_Text nextLevelButtonText;

    [SerializeField] private Button retryButton;
    [SerializeField] private Button mainMenuButton;

    [Header("Level")]
    [SerializeField] private string nextLevelName;

    [SerializeField]
    private bool isFinalLevel = false;

    private void Awake()
    {
        Instance = this;

        if (levelCompletePanel != null)
        {
            levelCompletePanel.SetActive(false);
        }

        if (nextLevelButton != null)
        {
            nextLevelButton.onClick.AddListener(
                GoToNextLevel
            );
        }

        if (retryButton != null)
        {
            retryButton.onClick.AddListener(
                RetryLevel
            );
        }

        if (mainMenuButton != null)
        {
            mainMenuButton.onClick.AddListener(
                GoToMainMenu
            );
        }
    }

    public void ShowLevelComplete()
    {
        if (levelCompletePanel == null)
        {
            return;
        }

        levelCompletePanel.SetActive(true);

        if (isFinalLevel)
        {
            if (titleText != null)
            {
                titleText.text =
                    "MISSION COMPLETE";
            }

            if (nextLevelButtonText != null)
            {
                nextLevelButtonText.text =
                    "PLAY AGAIN";
            }
        }
        else
        {
            if (titleText != null)
            {
                titleText.text =
                    "LEVEL COMPLETE";
            }

            if (nextLevelButtonText != null)
            {
                nextLevelButtonText.text =
                    "NEXT LEVEL";
            }
        }

        Time.timeScale = 0f;
    }

    private void GoToNextLevel()
    {
        Time.timeScale = 1f;

        if (isFinalLevel)
        {
            SceneManager.LoadScene(
                "Level1"
            );

            return;
        }

        if (!string.IsNullOrEmpty(
                nextLevelName))
        {
            SceneManager.LoadScene(
                nextLevelName
            );
        }
    }

    private void RetryLevel()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().name
        );
    }

    private void GoToMainMenu()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            "MainMenu"
        );
    }
}