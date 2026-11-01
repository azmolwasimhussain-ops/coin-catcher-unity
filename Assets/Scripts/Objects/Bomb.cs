using UnityEngine;

namespace CoinCatcher
{
    public sealed class Bomb : FallingObject
    {
        protected override void ResolveCatch()
        {
            GameManager.Instance.LoseLife();
            AudioManager.Instance?.PlayBomb();
            Pop(new Color(1f, .28f, .21f));
        }
    }
}
