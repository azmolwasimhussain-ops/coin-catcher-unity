using UnityEngine;

namespace CoinCatcher
{
    public sealed class Coin : FallingObject
    {
        protected override void ResolveCatch()
        {
            GameManager.Instance.AddScore(1);
            AudioManager.Instance?.PlayCoin();
            Pop(new Color(1f, .72f, .14f));
        }
    }
}
