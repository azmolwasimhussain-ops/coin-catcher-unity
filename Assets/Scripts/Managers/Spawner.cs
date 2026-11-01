using System.Collections;
using UnityEngine;

namespace CoinCatcher
{
    public sealed class Spawner : MonoBehaviour
    {
        [SerializeField] private GameObject coinPrefab;
        [SerializeField] private GameObject bombPrefab;
        [SerializeField, Range(.05f, .8f)] private float bombChance = .22f;
        [SerializeField] private float startInterval = 1.05f;
        [SerializeField] private float minimumInterval = .42f;
        private IEnumerator Start()
        {
            while (true)
            {
                if (GameManager.Instance != null && GameManager.Instance.IsPlaying)
                {
                    Camera cam = Camera.main;
                    float halfWidth = cam != null ? cam.orthographicSize * cam.aspect : 8f;
                    float lane = Mathf.Min(4.8f, halfWidth - .6f);
                    float x = Random.Range(-lane, lane);
                    bool bomb = Random.value < Mathf.Min(.38f, bombChance + GameManager.Instance.Score * .003f);
                    Instantiate(bomb ? bombPrefab : coinPrefab, new Vector3(x, 10f, 0f), Quaternion.identity);
                }
                float difficulty = GameManager.Instance != null ? GameManager.Instance.DifficultyMultiplier : 1f;
                yield return new WaitForSeconds(Mathf.Max(minimumInterval, startInterval / difficulty));
            }
        }
    }
}
