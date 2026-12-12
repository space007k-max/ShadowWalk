using UnityEngine;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject pauseButton;

    private bool paused;

    private void Start()
    {
        Time.timeScale = 1f;
        if (pausePanel != null) pausePanel.SetActive(false);
        else Debug.LogWarning("PauseMenu: поле Pause Panel не заполнено");
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (paused) Resume(); else Pause();
        }
    }

    public void Pause()
    {
        if (LevelManager.Instance != null && LevelManager.Instance.IsFinished) return;

        paused = true;
        Time.timeScale = 0f;
        if (pausePanel != null) pausePanel.SetActive(true);
        if (pauseButton != null) pauseButton.SetActive(false);
    }

    public void Resume()
    {
        paused = false;
        Time.timeScale = 1f;
        if (pausePanel != null) pausePanel.SetActive(false);
        if (pauseButton != null) pauseButton.SetActive(true);
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        LevelManager.Instance.Restart();
    }

    public void ToMenu()
    {
        Time.timeScale = 1f;
        LevelManager.Instance.ToMenu();
    }

    private void OnDestroy()
    {
        Time.timeScale = 1f;
    }
}