using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseController : MonoBehaviour
{
    public void OpenPauseScene()
    {
        Time.timeScale = 0f;
        SceneManager.LoadScene("PauseScene", LoadSceneMode.Additive);
    }

    public void ClosePauseScene()
    {
        Time.timeScale = 1f;
        SceneManager.UnloadSceneAsync("PauseScene");
    }

    public void QuitToMenu()
    {
        // Resume game time
        Time.timeScale = 1f;

        // Unload pause scene first
        if (SceneManager.GetSceneByName("PauseScene").isLoaded)
        {
            SceneManager.UnloadSceneAsync("PauseScene");
        }

        // Load MenuScene normally
        SceneManager.LoadScene("MenuScene");
    }
}
