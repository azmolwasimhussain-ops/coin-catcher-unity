using UnityEngine;

namespace CoinCatcher
{
    public sealed class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }
        [SerializeField] private AudioSource source;
        [SerializeField] private AudioClip coinClip;
        [SerializeField] private AudioClip bombClip;
        [SerializeField] private AudioClip gameOverClip;
        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            if (source == null) source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.volume = .65f;
        }
        public void PlayCoin() => Play(coinClip);
        public void PlayBomb() => Play(bombClip);
        public void PlayGameOver() => Play(gameOverClip);
        private void Play(AudioClip clip) { if (clip != null && source != null) source.PlayOneShot(clip); }
    }
}
