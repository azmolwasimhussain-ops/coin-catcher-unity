using UnityEngine;
using UnityEngine.SceneManagement;

namespace CoinCatcher
{
    public sealed class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }
        public const int StartingLives = 3;
        public int Score { get; private set; }
        public int Lives { get; private set; }
        public int BestScore { get; private set; }
        public bool IsPlaying { get; private set; }
        public bool IsPaused { get; private set; }
        public float DifficultyMultiplier => 1f + Mathf.Min(Score / 10f, 2.5f);
        private const string BestScoreKey = "CoinCatcher.BestScore";

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            BestScore = PlayerPrefs.GetInt(BestScoreKey, 0);
            BeginRound();
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
            Time.timeScale = 1f;
        }

        public void BeginRound()
        {
            Time.timeScale = 1f;
            IsPaused = false;
            Score = 0;
            Lives = StartingLives;
            IsPlaying = true;
            UIManager.Instance?.Refresh();
            UIManager.Instance?.ShowPause(false);
            UIManager.Instance?.ShowGameOver(false);
        }

        public void AddScore(int amount)
        {
            if (!IsPlaying) return;
            Score += amount;
            if (Score > BestScore)
            {
                BestScore = Score;
                PlayerPrefs.SetInt(BestScoreKey, BestScore);
                PlayerPrefs.Save();
            }
            UIManager.Instance?.Refresh();
        }

        public void LoseLife()
        {
            if (!IsPlaying) return;
            Lives = Mathf.Max(0, Lives - 1);
            UIManager.Instance?.Refresh();
            if (Lives == 0) EndRound();
        }

        private void EndRound()
        {
            IsPlaying = false;
            UIManager.Instance?.ShowGameOver(true);
            AudioManager.Instance?.PlayGameOver();
        }

        public void TogglePause()
        {
            if (!IsPlaying) return;
            IsPaused = !IsPaused;
            Time.timeScale = IsPaused ? 0f : 1f;
            UIManager.Instance?.ShowPause(IsPaused);
        }

        public void Restart() => SceneManager.LoadScene("GameScene");
        public void MainMenu() { Time.timeScale = 1f; SceneManager.LoadScene("MainMenu"); }
        public void Play() { Time.timeScale = 1f; SceneManager.LoadScene("GameScene"); }
    }
}
