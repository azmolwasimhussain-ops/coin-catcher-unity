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
        private float velocity;
        private float facing = 1f;

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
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

            Camera cam = Camera.main;
            float halfWidth = cam != null ? cam.orthographicSize * cam.aspect : 8f;
            float limit = Mathf.Min(laneHalfWidth, halfWidth - .8f);
            float nextX = Mathf.SmoothDamp(body.position.x, body.position.x + input * moveSpeed * Time.fixedDeltaTime,
                ref velocity, smoothTime, moveSpeed, Time.fixedDeltaTime);
            body.MovePosition(new Vector2(Mathf.Clamp(nextX, -limit, limit), body.position.y));

            Vector3 scale = transform.localScale;
            scale.x = Mathf.Lerp(scale.x, Mathf.Abs(scale.x) * facing, Time.fixedDeltaTime * 12f);
            transform.localScale = scale;
        }
    }
}
