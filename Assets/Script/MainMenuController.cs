using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    // Call when Play button is clicked
    public void PlayGame()
    {
        SceneManager.LoadScene("MainScene");    
        }

    // Optional: Quit button
    public void QuitGame()
    {
        Debug.Log("Quit Game");
        Application.Quit();
    }
}
