using UnityEngine;

namespace CoinCatcher
{
    public sealed class UIActions : MonoBehaviour
    {
        public void Play() { Time.timeScale = 1f; UnityEngine.SceneManagement.SceneManager.LoadScene("GameScene"); }
        public void Resume() => GameManager.Instance?.TogglePause();
        public void Pause() => GameManager.Instance?.TogglePause();
        public void Restart() => GameManager.Instance?.Restart();
        public void MainMenu() { Time.timeScale = 1f; UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu"); }
        public void Quit() => Application.Quit();
    }
}
