using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameController : MonoBehaviour
{
    // -------- Singleton (Keep Only ONE GameController alive) --------
    private static GameController instance;

    private void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);   // Avoid duplicates when returning from pause scene
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);  // Keep this object when switching scenes
    }

    // ---------------- UI Elements ----------------
    [Header("UI Images")]
    public Image displayImage;
    public Image randomImage;

    [Header("Game Sprites")]
    public List<Sprite> buttonImages;

    [Header("UI Texts")]
    public TMP_Text resultText;
    public TMP_Text playerScoreText;
    public TMP_Text computerScoreText;

    // ---------------- Scores ----------------
    private int playerScore = 0;
    private int computerScore = 0;

    public void OnButtonClick(GameObject buttonObject)
    {
        // Split name like "2_Paper_button" to get index
        string[] parts = buttonObject.name.Split('_');
        int index = int.Parse(parts[0]) - 1;

        if (index < 0 || index >= buttonImages.Count)
        {
            Debug.LogError("ERROR: index out of range! You need at least "
                            + (index + 1) + " sprites in the list.");
            return;
        }

        // Show player's choice
        displayImage.sprite = buttonImages[index];
        int playerChoice = index + 1;

        // Random computer choice
        int randomIndex = Random.Range(0, buttonImages.Count);
        randomImage.sprite = buttonImages[randomIndex];
        int computerChoice = randomIndex + 1;

        // Determine result
        int k = playerChoice - computerChoice;

        if (k == 0)
        {
            resultText.text = "It's a Draw!";
        }
        else if (k == 1 || k == -2)
        {
            playerScore++;
            resultText.text = "You Win!";
        }
        else
        {
            computerScore++;
            resultText.text = "You Lose!";
        }

        // Update score UI
        playerScoreText.text = playerScore.ToString();
        computerScoreText.text = computerScore.ToString();
    }
}
