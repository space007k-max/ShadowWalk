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
    [SerializeField] private GameObject confirmPanel;   // окно «Точно сбросить?»
    [SerializeField] private Button[] levelButtons;
    [SerializeField] private Slider volumeSlider;

    private void Start()
    {
        RefreshButtons();

        AudioListener.volume = SaveSystem.Volume;
        if (volumeSlider != null)
            volumeSlider.SetValueWithoutNotify(SaveSystem.Volume);

        CloseResetConfirm();
        ShowMain();
    }

    private void RefreshButtons()
    {
        bool hasProgress = SaveSystem.TutorialDone;

        if (playButtonText != null)
            playButtonText.text = hasProgress ? "Продолжить" : "Начать игру";
        if (levelsButton != null)
            levelsButton.SetActive(hasProgress);

        for (int i = 0; i < levelButtons.Length; i++)
            if (levelButtons[i] != null)
                levelButtons[i].interactable = i <= SaveSystem.LastLevel;
    }

    public void Play()
    {
        int level = SaveSystem.TutorialDone ? SaveSystem.LastLevel : 0;
        while (level > 0 && !Application.CanStreamedLevelBeLoaded("Level_" + level))
            level--;
        OpenLevel(level);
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
        if (mainPanel != null) mainPanel.SetActive(main);
        if (levelsPanel != null) levelsPanel.SetActive(levels);
        if (settingsPanel != null) settingsPanel.SetActive(settings);
    }

    public void OpenResetConfirm()
    {
        if (confirmPanel != null) confirmPanel.SetActive(true);
    }

    public void CloseResetConfirm()
    {
        if (confirmPanel != null) confirmPanel.SetActive(false);
    }

    public void ConfirmReset()
    {
        SaveSystem.ResetAll();
        RefreshButtons();
        CloseResetConfirm();
        ShowMain();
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