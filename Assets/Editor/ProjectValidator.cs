using System.Collections.Generic;
using System.Reflection;
using CoinCatcher;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace CoinCatcher.Editor
{
    public static class ProjectValidator
    {
        [MenuItem("Coin Catcher/Validate Project")]
        public static void ValidateAll()
        {
            var failures = new List<string>();
            Require(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Gameplay/Catcher.prefab")?.GetComponent<CatcherController>() != null, "Catcher prefab has CatcherController", failures);
            ValidateFallingPrefab<Coin>("Coin", failures);
            ValidateFallingPrefab<Bomb>("Bomb", failures);
            CheckScene("Assets/Scenes/MainMenu.unity", new[] { "Main Menu Canvas", "Main Camera", "Menu Actions", "EventSystem" }, true, failures);
            CheckScene("Assets/Scenes/GameScene.unity", new[] { "Game Manager", "Audio Manager", "Catcher", "Game HUD", "Falling Object Spawner", "EventSystem", "Catch Sparkles" }, false, failures);
            RunLogicChecks(failures);
            if (failures.Count > 0)
            {
                foreach (string failure in failures) Debug.LogError("Coin Catcher validation failed: " + failure);
                throw new System.Exception($"Coin Catcher validation found {failures.Count} issue(s).");
            }
            Debug.Log("Coin Catcher validation passed: scenes, prefabs, physics, UI events, score, lives, pause, and best-score persistence are wired.");
        }

        private static void ValidateFallingPrefab<T>(string name, List<string> failures) where T : FallingObject
        {
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>($"Assets/Prefabs/Gameplay/{name}.prefab");
            Require(prefab != null, name + " prefab exists", failures);
            if (prefab == null) return;
            Require(prefab.GetComponent<T>() != null, name + " script is attached", failures);
            Require(prefab.GetComponent<Rigidbody2D>() != null, name + " has Rigidbody2D", failures);
            Collider2D collider = prefab.GetComponent<Collider2D>();
            Require(collider != null && collider.isTrigger, name + " uses trigger collision", failures);
            Require(prefab.GetComponent<SpriteRenderer>()?.sprite != null, name + " sprite is assigned", failures);
        }

        private static void CheckScene(string path, string[] objects, bool menu, List<string> failures)
        {
            Scene scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
            Require(scene.IsValid() && scene.isLoaded, path + " opens", failures);
            foreach (string objectName in objects) Require(GameObject.Find(objectName) != null, path + " contains " + objectName, failures);
            var buttons = Resources.FindObjectsOfTypeAll<Button>();
            int inScene = 0;
            int wired = 0;
            foreach (Button button in buttons)
            {
                if (button.gameObject.scene != scene) continue;
                inScene++;
                if (button.onClick.GetPersistentEventCount() > 0 && button.onClick.GetPersistentTarget(0) != null) wired++;
            }
            Require(inScene >= (menu ? 1 : 5), path + " has expected buttons", failures);
            Require(wired >= (menu ? 1 : 4), path + " button callbacks are assigned", failures);
            if (!menu)
            {
                Require(GameObject.Find("Game Manager")?.GetComponent<GameManager>() != null, "GameManager is attached to the game scene", failures);
                Require(GameObject.Find("Falling Object Spawner")?.GetComponent<Spawner>() != null, "Spawner is attached to the game scene", failures);
                Require(GameObject.FindWithTag("Player")?.GetComponent<CatcherController>() != null, "Player tag and movement controller are assigned", failures);
            }
        }

        private static void RunLogicChecks(List<string> failures)
        {
            int oldBest = PlayerPrefs.GetInt("CoinCatcher.BestScore", 0);
            var go = new GameObject("Coin Catcher Validation Manager");
            GameManager manager = go.AddComponent<GameManager>();
            typeof(GameManager).GetMethod("Awake", BindingFlags.Instance | BindingFlags.NonPublic)?.Invoke(manager, null);
            Require(manager.IsPlaying && manager.Lives == 3 && manager.Score == 0, "round starts with three lives and zero score", failures);
            manager.AddScore(1);
            Require(manager.Score == 1 && manager.BestScore >= 1, "coin updates score and saved best score", failures);
            manager.TogglePause();
            Require(manager.IsPaused && Time.timeScale == 0f, "pause freezes time", failures);
            manager.TogglePause();
            Require(!manager.IsPaused && Time.timeScale == 1f, "resume restores time", failures);
            manager.LoseLife(); manager.LoseLife(); manager.LoseLife();
            Require(manager.Lives == 0 && !manager.IsPlaying, "third bomb ends the round", failures);
            Object.DestroyImmediate(go);
            Time.timeScale = 1f;
            PlayerPrefs.SetInt("CoinCatcher.BestScore", oldBest);
            PlayerPrefs.Save();
        }

        private static void Require(bool condition, string message, List<string> failures)
        {
            if (!condition) failures.Add(message);
        }
    }
}
