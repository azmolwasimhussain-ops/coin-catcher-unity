using UnityEngine;
using UnityEngine.UI;

namespace CoinCatcher
{
    public sealed class UIManager : MonoBehaviour
    {
        public static UIManager Instance { get; private set; }
        [SerializeField] private Text scoreText;
        [SerializeField] private Text bestText;
        [SerializeField] private Text livesText;
        [SerializeField] private GameObject gameOverPanel;
        [SerializeField] private GameObject pausePanel;
        [SerializeField] private Text finalScoreText;
        private void Awake() { Instance = this; }
        private void Start() { Refresh(); }
        public void Configure(Text score, Text best, Text lives, GameObject gameOver, GameObject pause, Text finalScore)
        {
            scoreText = score; bestText = best; livesText = lives;
            gameOverPanel = gameOver; pausePanel = pause; finalScoreText = finalScore;
        }
        public void Refresh()
        {
            GameManager game = GameManager.Instance;
            if (game == null) return;
            if (scoreText != null) scoreText.text = game.Score.ToString("D2");
            if (bestText != null) bestText.text = $"BEST  {game.BestScore:D2}";
            if (livesText != null) livesText.text = new string('♥', game.Lives) + new string('♡', GameManager.StartingLives - game.Lives);
            if (finalScoreText != null) finalScoreText.text = $"FINAL SCORE  {game.Score:D2}\nBEST SCORE  {game.BestScore:D2}";
        }
        public void ShowGameOver(bool visible) { if (gameOverPanel != null) gameOverPanel.SetActive(visible); Refresh(); }
        public void ShowPause(bool visible) { if (pausePanel != null) pausePanel.SetActive(visible); }
        public void TogglePause() => GameManager.Instance?.TogglePause();
        public void Restart() => GameManager.Instance?.Restart();
        public void MainMenu() => GameManager.Instance?.MainMenu();
    }
}
