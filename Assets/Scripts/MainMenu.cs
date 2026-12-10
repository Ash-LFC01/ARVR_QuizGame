using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField]
    GameObject MainPanel;

    [SerializeField]
    GameObject CreditsPanel;

    void Start()
    {
        if (MainPanel != null) MainPanel.SetActive(true);
        if (CreditsPanel != null) CreditsPanel.SetActive(false);
    }

    public void StartGame()
    {
        SceneManager.LoadScene("Lvl1");
    }

    public void LoadLevel(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    public void OpenCredits()
    {
        if (MainPanel != null) MainPanel.SetActive(false);
        if (CreditsPanel != null) CreditsPanel.SetActive(true);
    }

    public void CloseCredits()
    {
        if (CreditsPanel != null) CreditsPanel.SetActive(false);
        if (MainPanel != null) MainPanel.SetActive(true);
    }

    public void ExitGame()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
