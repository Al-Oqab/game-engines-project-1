using System;
using UnityEngine;
using UnityEngine.SceneManagement;

// Singleton that tracks whether the game is playing or over, scores the player
// by the highest point reached plus collected coins, saves the highscore on the
// device and restarts the level a short delay after the player dies.
public class GameManager : MonoBehaviour
{
    public const string HighscoreKey = "Highscore";

    public static GameManager Instance { get; private set; }

    enum GameState { Playing, GameOver }

    [SerializeField] Transform player;
    [SerializeField] float restartDelay = 2f;

    GameState gameState;
    float startHeight;
    float heightScore;
    int coinScore;

    public bool IsGameOver => gameState == GameState.GameOver;
    public int Score => Mathf.FloorToInt(heightScore) + coinScore;
    public int Highscore => PlayerPrefs.GetInt(HighscoreKey, 0);

    // Other scripts (effects, audio) subscribe to this to react to the player's death.
    public event Action OnGameOver;

    // The project uses "Enter Play Mode Options" without domain reload, so static fields keep
    // their value between Play sessions in the editor. This resets them before each session.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics()
    {
        Instance = null;
    }

    void Awake()
    {
        // Only one GameManager may exist; a second one destroys itself.
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    void Start()
    {
        gameState = GameState.Playing;
        startHeight = player.position.y;
        heightScore = 0f;
        coinScore = 0;
    }

    void Update()
    {
        if (gameState != GameState.Playing) return;

        // The height score is the highest point the player has climbed to, so falling back down never loses points.
        heightScore = Mathf.Max(heightScore, player.position.y - startHeight);
    }

    // Called by Coin when the player collects it.
    public void AddCoinPoints(int points)
    {
        if (gameState != GameState.Playing) return;
        coinScore += points;
    }

    public void OnPlayerDied()
    {
        if (gameState == GameState.GameOver) return;

        gameState = GameState.GameOver;

        if (Score > Highscore)
        {
            PlayerPrefs.SetInt(HighscoreKey, Score);
            PlayerPrefs.Save();
        }

        OnGameOver?.Invoke();
        Invoke(nameof(Restart), restartDelay);
    }

    void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
