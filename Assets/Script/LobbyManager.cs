using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LobbyManager : MonoBehaviour
{
    public Button playBtn; // The button to start the game
    public Button quitBtn; // The button to quit the game

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void PlayGame()
    {
        if (playBtn != null)
        {
            playBtn.onClick.AddListener(() => SceneManager.LoadScene("Ingame")); // Load the game scene when the play button is clicked
        }
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false; // Stop the game in the editor
#else
        Application.Quit(); // Quit the game
#endif
    }
}
