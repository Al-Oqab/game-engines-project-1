using UnityEngine;
using UnityEngine.SceneManagement;

// Pauses the game with Escape by stopping time and showing the pause panel.
// The panel's buttons call Resume and QuitToMainMenu.
public class PauseMenu : MonoBehaviour
{
    [SerializeField] GameObject pausePanel;
    [SerializeField] string mainMenuScene = "Main Menu";

    public static bool IsPaused { get; private set; }

    // Static fields survive between Play sessions in the editor (no domain reload), so reset it.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics()
    {
        IsPaused = false;
    }

    void Start()
    {
        SetPaused(false);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && !GameManager.Instance.IsGameOver)
        {
            SetPaused(!IsPaused);
        }
    }

    public void Resume()
    {
        SetPaused(false);
    }

    public void QuitToMainMenu()
    {
        SetPaused(false);
        SceneManager.LoadScene(mainMenuScene);
    }

    void SetPaused(bool paused)
    {
        IsPaused = paused;
        pausePanel.SetActive(paused);
        // timeScale 0 freezes physics, movement and Invoke timers.
        Time.timeScale = paused ? 0f : 1f;
    }
}
