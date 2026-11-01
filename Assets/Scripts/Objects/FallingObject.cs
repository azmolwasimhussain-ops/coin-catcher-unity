using UnityEngine;

namespace CoinCatcher
{
    [RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
    public abstract class FallingObject : MonoBehaviour
    {
        [SerializeField] private float baseFallSpeed = 3f;
        private Rigidbody2D body;
        private float phase;

        protected virtual void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Kinematic;
            body.gravityScale = 0f;
            body.freezeRotation = true;
            Collider2D hitbox = GetComponent<Collider2D>();
            hitbox.isTrigger = true;
            phase = Random.value * 6.28f;
        }

        protected virtual void Update()
        {
            if (GameManager.Instance == null || !GameManager.Instance.IsPlaying) return;
            float difficulty = GameManager.Instance.DifficultyMultiplier;
            float speed = baseFallSpeed * difficulty;
            Vector2 next = body.position + Vector2.down * speed * Time.deltaTime;
            body.MovePosition(next);
            transform.Rotate(0f, 0f, Mathf.Sin(Time.time * 1.5f + phase) * 18f * Time.deltaTime);
            if (transform.position.y < -12f) Destroy(gameObject);
        }

        protected virtual void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag("Player") || GameManager.Instance == null || !GameManager.Instance.IsPlaying) return;
            ResolveCatch();
        }

        protected abstract void ResolveCatch();

        protected void Pop(Color tint)
        {
            if (VfxSpawner.Instance != null) VfxSpawner.Instance.Burst(transform.position, tint);
            Destroy(gameObject);
        }
    }
}
