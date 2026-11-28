using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameOverUI : MonoBehaviour
{
    [Header("Result Panels")]
    public GameObject winPanel;
    public GameObject losePanel;
    [SerializeField] private CaptureJumpscare captureJumpscare;

    private bool showingLoss;

    private void Awake()
    {
        Time.timeScale = 1f;
    }

    private void Update()
    {
        if (Keyboard.current?.escapeKey.wasPressedThisFrame == true)
            BackToMainMenu();
    }

    public void ShowWin()
    {
        winPanel.SetActive(true);
        losePanel.SetActive(false);

        Time.timeScale = 0f;
    }

    public void ShowLose()
    {
        if (showingLoss)
            return;

        showingLoss = true;
        Time.timeScale = 0f;
        if (captureJumpscare != null)
        {
            StartCoroutine(ShowCaptureThenLose());
            return;
        }

        ShowLosePanel();
    }

    private IEnumerator ShowCaptureThenLose()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        yield return captureJumpscare.Play();
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        ShowLosePanel();
    }

    private void ShowLosePanel()
    {
        losePanel.SetActive(true);
        winPanel.SetActive(false);
    }

    public void RetryGame()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().name
        );
    }

    public void BackToMainMenu()
    {
        Time.timeScale = 1f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        SceneManager.LoadScene("MainMenu");
    }

}
