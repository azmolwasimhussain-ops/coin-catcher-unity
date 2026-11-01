using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace CoinCatcher
{
    public sealed class MainMenuController : MonoBehaviour
    {
        [SerializeField] private Text bestScore;
        private void Start()
        {
            if (bestScore != null) bestScore.text = $"BEST SCORE  {PlayerPrefs.GetInt("CoinCatcher.BestScore", 0):D2}";
        }
        public void Configure(Text score) { bestScore = score; }
        public void Play() { Time.timeScale = 1f; SceneManager.LoadScene("GameScene"); }
        public void Quit() { Application.Quit(); }
    }
}
