using UnityEngine;
using UnityEngine.InputSystem;

namespace CoinCatcher
{
    [RequireComponent(typeof(Rigidbody2D))]
    public sealed class CatcherController : MonoBehaviour
    {
        [SerializeField] private float moveSpeed = 10f;
        [SerializeField] private float smoothTime = 0.075f;
        [SerializeField] private float laneHalfWidth = 4.35f;
        private Rigidbody2D body;
        private SpriteRenderer spriteRenderer;
        private float velocity;
        private float facing = 1f;

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            spriteRenderer = GetComponent<SpriteRenderer>();
            body.bodyType = RigidbodyType2D.Dynamic;
            body.gravityScale = 0f;
            body.constraints = RigidbodyConstraints2D.FreezePositionY | RigidbodyConstraints2D.FreezeRotation;
        }

        private void FixedUpdate()
        {
            if (GameManager.Instance == null || !GameManager.Instance.IsPlaying) return;
            float input = 0f;
            Keyboard keys = Keyboard.current;
            if (keys != null)
            {
                if (keys.aKey.isPressed || keys.leftArrowKey.isPressed) input -= 1f;
                if (keys.dKey.isPressed || keys.rightArrowKey.isPressed) input += 1f;
            }
            if (input != 0f) facing = Mathf.Sign(input);
            if (spriteRenderer != null) spriteRenderer.flipX = facing < 0f;

            Camera cam = Camera.main;
            float minX = -laneHalfWidth;
            float maxX = laneHalfWidth;
            if (cam != null)
            {
                float halfWidth = cam.orthographicSize * cam.aspect;
                float spriteHalfWidth = spriteRenderer != null ? spriteRenderer.bounds.extents.x : .8f;
                minX = Mathf.Max(minX, cam.transform.position.x - halfWidth + spriteHalfWidth);
                maxX = Mathf.Min(maxX, cam.transform.position.x + halfWidth - spriteHalfWidth);

                // On very narrow windows, keep the catcher centered instead of
                // producing an invalid clamp range that can send it off-screen.
                if (minX > maxX)
                    minX = maxX = cam.transform.position.x;
            }
            float nextX = Mathf.SmoothDamp(body.position.x, body.position.x + input * moveSpeed * Time.fixedDeltaTime,
                ref velocity, smoothTime, moveSpeed, Time.fixedDeltaTime);
            body.MovePosition(new Vector2(Mathf.Clamp(nextX, minX, maxX), body.position.y));
        }
    }
}
