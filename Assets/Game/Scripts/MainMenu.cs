using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Main menu: shows the saved highscore. The Play and Exit buttons call Play and Quit.
public class MainMenu : MonoBehaviour
{
    [SerializeField] string gameScene = "Main Scene";
    [SerializeField] Text highscoreText;

    void Start()
    {
        Time.timeScale = 1f;
        highscoreText.text = $"Highscore: {PlayerPrefs.GetInt(GameManager.HighscoreKey, 0)}";
    }

    public void Play()
    {
        SceneManager.LoadScene(gameScene);
    }

    public void Quit()
    {
        Application.Quit();
#if UNITY_EDITOR
        // Application.Quit does nothing in the editor, so stop Play mode instead.
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
