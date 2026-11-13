using UnityEngine;
using UnityEngine.UI;

// Shows the current score and the best score during the game.
public class ScoreUI : MonoBehaviour
{
    [SerializeField] Text scoreText;

    void Update()
    {
        int score = GameManager.Instance.Score;
        int best = Mathf.Max(score, GameManager.Instance.Highscore);
        scoreText.text = $"Score: {score}\nBest: {best}";
    }
}
