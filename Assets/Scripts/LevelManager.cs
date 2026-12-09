using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance { get; private set; }

    [SerializeField] private int levelNumber = 0;
    [SerializeField] private GameObject winPanel;
    [SerializeField] private TMP_Text timeText;

    private float elapsed;
    private bool finished;
    public bool IsFinished => finished;

    private void Awake()
    {
        Instance = this;
        if (winPanel != null) winPanel.SetActive(false);
    }

    private void Update()
    {
        if (!finished) elapsed += Time.deltaTime;
    }

    public void CompleteLevel()
    {
        if (finished) return;
        finished = true;

        bool newRecord = SaveSystem.TrySetBestTime(levelNumber, elapsed);
        float best = SaveSystem.GetBestTime(levelNumber);

        if (levelNumber == 0) SaveSystem.TutorialDone = true;

        string nextName = "Level_" + (levelNumber + 1);
        if (Application.CanStreamedLevelBeLoaded(nextName))
            SaveSystem.LastLevel = Mathf.Max(SaveSystem.LastLevel, levelNumber + 1);

        if (timeText != null)
            timeText.text = "Время: " + elapsed.ToString("F1") + " с\n"
                          + "Рекорд: " + best.ToString("F1") + " с"
                          + (newRecord ? " (новый!)" : "");
        else
            Debug.LogWarning("LevelManager: поле Time Text не заполнено");

        if (winPanel != null)
            winPanel.SetActive(true);
    }

    public void NextLevel()
    {
        string nextName = "Level_" + (levelNumber + 1);

        if (Application.CanStreamedLevelBeLoaded(nextName))
            SceneManager.LoadScene(nextName);
        else
            ToMenu();
    }

    public void ToMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }

    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}