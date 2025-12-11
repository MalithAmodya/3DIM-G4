using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    // Called when "Play" button is pressed
    public void PlayGame()
    {
        // Load your gameplay scene (make sure to add it to Build Settings)
        SceneManager.LoadScene("GameScene"); 
    }

    // Called when "How to Play" button is pressed
    public void HowToPlay()
    {
        // Load a "How to Play" scene or enable a UI panel
        SceneManager.LoadScene("HowToPlayScene");
        // OR if you use a UI panel:
        // howToPlayPanel.SetActive(true);
    }

    // Called when "Quit" button is pressed
    public void QuitGame()
    {
        Debug.Log("Game Quit!"); // For testing in Editor
        Application.Quit();      // Works in built version
    }
}
