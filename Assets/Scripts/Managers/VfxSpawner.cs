using UnityEngine;

namespace CoinCatcher
{
    public sealed class VfxSpawner : MonoBehaviour
    {
        public static VfxSpawner Instance { get; private set; }
        [SerializeField] private ParticleSystem particles;
        private void Awake() { Instance = this; }
        public void Burst(Vector3 position, Color tint)
        {
            if (particles == null) return;
            particles.transform.position = position;
            var main = particles.main;
            main.startColor = tint;
            particles.Emit(18);
        }
    }
}
