using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private TMP_Text playButtonText;
    [SerializeField] private GameObject levelsButton;
    [SerializeField] private GameObject mainPanel;
    [SerializeField] private GameObject levelsPanel;
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private Button[] levelButtons;
    [SerializeField] private Slider volumeSlider;

    private void Start()
    {
        bool hasProgress = SaveSystem.TutorialDone;

        if (playButtonText != null)
            playButtonText.text = hasProgress ? "Продолжить" : "Начать игру";
        if (levelsButton != null)
            levelsButton.SetActive(hasProgress);

        for (int i = 0; i < levelButtons.Length; i++)
            levelButtons[i].interactable = i <= SaveSystem.LastLevel;

        AudioListener.volume = SaveSystem.Volume;
        if (volumeSlider != null)
            volumeSlider.SetValueWithoutNotify(SaveSystem.Volume);

        ShowMain();
    }

    public void Play()
    {
        OpenLevel(SaveSystem.TutorialDone ? SaveSystem.LastLevel : 0);
    }

    public void OpenLevel(int level)
    {
        string sceneName = "Level_" + level;

        if (Application.CanStreamedLevelBeLoaded(sceneName))
            SceneManager.LoadScene(sceneName);
        else
            Debug.LogWarning("MainMenu: сцены " + sceneName + " нет в Build Settings");
    }

    public void ShowMain() { SetPanels(true, false, false); }
    public void ShowLevels() { SetPanels(false, true, false); }
    public void ShowSettings() { SetPanels(false, false, true); }

    private void SetPanels(bool main, bool levels, bool settings)
    {
        mainPanel.SetActive(main);
        levelsPanel.SetActive(levels);
        settingsPanel.SetActive(settings);
    }

    public void OnVolumeChanged(float value)
    {
        SaveSystem.Volume = value;
        AudioListener.volume = SaveSystem.Volume;
    }

    public void Quit()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}