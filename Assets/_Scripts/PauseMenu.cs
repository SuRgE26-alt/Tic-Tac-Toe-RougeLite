using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] private GameObject _pausePanel;
    [SerializeField] private GameObject _optionsPanel;
    [SerializeField] private GameObject _confirmationPanel;
    [SerializeField] private string _mainMenuSceneName = "MainMenu";

    void Start()
    {
        _pausePanel.SetActive(false);
        _optionsPanel.SetActive(false);
    }

    void Update()
    {
        if (!EscapePressed()) return;

        if (_optionsPanel.activeSelf) CloseOptions();
        else if (_pausePanel.activeSelf) Resume();
        else OpenPause();
    }

    bool EscapePressed()
    {
#if ENABLE_INPUT_SYSTEM
        return UnityEngine.InputSystem.Keyboard.current != null
            && UnityEngine.InputSystem.Keyboard.current.escapeKey.wasPressedThisFrame;
#else
    return Input.GetKeyDown(KeyCode.Escape);
#endif
    }

    void OnDestroy()
    {
        Time.timeScale = 1f;
    }

    public void OpenPause()
    {
        _pausePanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void Resume()
    {
        _optionsPanel.SetActive(false);
        _pausePanel.SetActive(false);
        Time.timeScale = 1f;
    }

    public void OpenOptions()
    {
        _optionsPanel.SetActive(true);
    }

    public void CloseOptions()
    {
        _optionsPanel.SetActive(false);
    }

    public void MainMenu()
    {
        _confirmationPanel.SetActive(true);
    }

    public void CancelMainMenu()
    {
        _confirmationPanel.SetActive(false);
    }

    public void ConfirmMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(_mainMenuSceneName);
    }

    public void QuitButtonPressed()
    {
        _confirmationPanel.SetActive(true);
    }

    public void QuitGame()
    {
        Time.timeScale = 1f;

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}