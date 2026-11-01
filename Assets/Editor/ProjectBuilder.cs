using System.IO;
using CoinCatcher;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace CoinCatcher.Editor
{
    public static class ProjectBuilder
    {
        private static readonly Color Ink = new Color(.035f, .055f, .13f, .96f);
        private static readonly Color Gold = new Color(1f, .72f, .2f);
        private static readonly Color Cyan = new Color(.37f, .9f, 1f);
        private static readonly Color White = new Color(.96f, .97f, 1f);

        [MenuItem("Coin Catcher/Build Complete Game")]
        public static void BuildAll()
        {
            PlayerSettings.productName = "Coin Catcher";
            PlayerSettings.companyName = "Coin Catcher Studio";
            PlayerSettings.defaultScreenWidth = 1280;
            PlayerSettings.defaultScreenHeight = 720;
            PlayerSettings.runInBackground = false;
            PlayerSettings.resizableWindow = true;
            EnsureFolders();
            AssetDatabase.DeleteAsset("Assets/Scenes/SampleScene.unity");
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            SetupSprite("Assets/Sprites/ArcadeBackground.png");
            SetupSprite("Assets/Sprites/Catcher.png");
            SetupSprite("Assets/Sprites/Coin.png");
            SetupSprite("Assets/Sprites/Bomb.png");
            SetupSprite("Assets/Sprites/Spark.png");
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);

            Sprite catcher = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Catcher.png");
            Sprite coin = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Coin.png");
            Sprite bomb = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/Bomb.png");
            Sprite background = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/ArcadeBackground.png");
            BuildPrefabs(catcher, coin, bomb);
            BuildMainMenu(background);
            BuildGameScene(background, catcher);
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene("Assets/Scenes/MainMenu.unity", true),
                new EditorBuildSettingsScene("Assets/Scenes/GameScene.unity", true)
            };
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("Coin Catcher: scenes, prefabs, generated sprites and build settings created.");
            ProjectValidator.ValidateAll();
        }

        private static void EnsureFolders()
        {
            foreach (string path in new[] { "Assets/Scenes", "Assets/Prefabs/Gameplay", "Assets/Sprites", "Assets/Audio", "Assets/Materials", "Assets/Editor" })
                Directory.CreateDirectory(path);
        }

        private static void SetupSprite(string path)
        {
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null) return;
            importer.textureType = TextureImporterType.Sprite;
            importer.spritePixelsPerUnit = 100;
            importer.alphaIsTransparency = true;
            importer.mipmapEnabled = false;
            importer.filterMode = FilterMode.Bilinear;
            importer.SaveAndReimport();
        }

        private static void BuildPrefabs(Sprite catcherSprite, Sprite coinSprite, Sprite bombSprite)
        {
            var catcher = new GameObject("Catcher", typeof(SpriteRenderer), typeof(Rigidbody2D), typeof(BoxCollider2D), typeof(CatcherController));
            catcher.tag = "Player";
            catcher.transform.position = new Vector3(0, -6.7f, 0);
            catcher.transform.localScale = Vector3.one * .78f;
            catcher.GetComponent<SpriteRenderer>().sprite = catcherSprite;
            catcher.GetComponent<SpriteRenderer>().sortingOrder = 5;
            var catchBody = catcher.GetComponent<Rigidbody2D>();
            catchBody.bodyType = RigidbodyType2D.Dynamic; catchBody.gravityScale = 0; catchBody.constraints = RigidbodyConstraints2D.FreezePositionY | RigidbodyConstraints2D.FreezeRotation;
            var catchBox = catcher.GetComponent<BoxCollider2D>(); catchBox.isTrigger = true; catchBox.size = new Vector2(3.35f, 1.4f); catchBox.offset = new Vector2(0, -.05f);
            PrefabUtility.SaveAsPrefabAsset(catcher, "Assets/Prefabs/Gameplay/Catcher.prefab");
            Object.DestroyImmediate(catcher);
            MakeFallingPrefab("Coin", coinSprite, typeof(Coin), .42f, 4.15f);
            MakeFallingPrefab("Bomb", bombSprite, typeof(Bomb), .46f, 3.55f);
        }

        private static void MakeFallingPrefab(string name, Sprite sprite, System.Type scriptType, float scale, float speed)
        {
            var go = new GameObject(name, typeof(SpriteRenderer), typeof(Rigidbody2D), typeof(CircleCollider2D), scriptType);
            go.transform.localScale = Vector3.one * scale;
            var renderer = go.GetComponent<SpriteRenderer>(); renderer.sprite = sprite; renderer.sortingOrder = 4;
            var body = go.GetComponent<Rigidbody2D>(); body.bodyType = RigidbodyType2D.Kinematic; body.gravityScale = 0; body.freezeRotation = true;
            var collider = go.GetComponent<CircleCollider2D>(); collider.isTrigger = true; collider.radius = 1f;
            var serialized = new SerializedObject(go.GetComponent(scriptType));
            SerializedProperty speedProp = serialized.FindProperty("baseFallSpeed");
            if (speedProp != null) speedProp.floatValue = speed;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            PrefabUtility.SaveAsPrefabAsset(go, $"Assets/Prefabs/Gameplay/{name}.prefab");
            Object.DestroyImmediate(go);
        }

        private static Camera CreateCamera(Sprite background)
        {
            var cameraObject = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
            cameraObject.tag = "MainCamera";
            cameraObject.transform.position = new Vector3(0f, 0f, -10f);
            Camera camera = cameraObject.GetComponent<Camera>();
            camera.orthographic = true; camera.orthographicSize = 8.5f;
            camera.backgroundColor = new Color(.025f, .04f, .12f);
            camera.clearFlags = CameraClearFlags.SolidColor;
            var bg = new GameObject("Arcade Background", typeof(SpriteRenderer));
            bg.GetComponent<SpriteRenderer>().sprite = background;
            bg.GetComponent<SpriteRenderer>().sortingOrder = -100;
            bg.transform.localScale = new Vector3(1.88f, 1.88f, 1f);
            return camera;
        }

        private static void BuildMainMenu(Sprite background)
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            CreateCamera(background);
            Canvas canvas = MakeCanvas("Main Menu Canvas");
            var actionsObject = new GameObject("Menu Actions");
            UIActions actions = actionsObject.AddComponent<UIActions>();
            MainMenuController controller = actionsObject.AddComponent<MainMenuController>();
            AddText(canvas.transform, "Eyebrow", "ARCADE • CATCH • SURVIVE", 19, Cyan, TextAnchor.MiddleCenter, new Vector2(.5f, .83f), new Vector2(780, 44));
            AddText(canvas.transform, "Title", "COIN\nCATCHER", 84, White, TextAnchor.MiddleCenter, new Vector2(.5f, .68f), new Vector2(900, 250), FontStyle.Bold);
            AddText(canvas.transform, "Subtitle", "A little luck. A steady hand. A whole lot of sparkle.", 24, new Color(.73f, .81f, .95f), TextAnchor.MiddleCenter, new Vector2(.5f, .53f), new Vector2(1100, 60));
            Text best = AddText(canvas.transform, "Best Score", "BEST SCORE  00", 21, Gold, TextAnchor.MiddleCenter, new Vector2(.5f, .45f), new Vector2(420, 58), FontStyle.Bold);
            controller.Configure(best);
            Button play = MakeButton(canvas.transform, "Play Button", "PLAY", new Vector2(.5f, .34f), new Vector2(340, 78), Gold, Ink);
            UnityEventTools.AddPersistentListener(play.onClick, actions.Play);
            var card = MakePanel(canvas.transform, "How To Play Card", new Vector2(.5f, .13f), new Vector2(900, 180), new Color(.035f, .055f, .14f, .76f));
            AddText(card.transform, "How To Title", "HOW TO PLAY", 20, Cyan, TextAnchor.MiddleCenter, new Vector2(.5f, .79f), new Vector2(800, 38), FontStyle.Bold);
            AddText(card.transform, "How To Body", "A  D   /   ←  →     MOVE YOUR CATCHER\nGOLD COINS  +1 POINT       •       BOMBS  −1 LIFE", 21, White, TextAnchor.MiddleCenter, new Vector2(.5f, .42f), new Vector2(820, 86));
            AddText(canvas.transform, "Footer", "MADE FOR THE JOY OF THE CHASE", 14, new Color(.58f, .65f, .8f), TextAnchor.MiddleCenter, new Vector2(.5f, .035f), new Vector2(700, 30));
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), "Assets/Scenes/MainMenu.unity");
        }

        private static void BuildGameScene(Sprite background, Sprite catcherSprite)
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            CreateCamera(background);
            GameObject game = new GameObject("Game Manager"); game.AddComponent<GameManager>();
            GameObject audio = new GameObject("Audio Manager");
            var audioManager = audio.AddComponent<AudioManager>();
            AudioSource source = audio.AddComponent<AudioSource>();
            var audioSerialized = new SerializedObject(audioManager);
            audioSerialized.FindProperty("source").objectReferenceValue = source;
            audioSerialized.FindProperty("coinClip").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/Coin.wav");
            audioSerialized.FindProperty("bombClip").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/Bomb.wav");
            audioSerialized.FindProperty("gameOverClip").objectReferenceValue = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/GameOver.wav");
            audioSerialized.ApplyModifiedPropertiesWithoutUndo();

            var catcherPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Gameplay/Catcher.prefab");
            PrefabUtility.InstantiatePrefab(catcherPrefab);
            Canvas canvas = MakeCanvas("Game HUD");
            var actions = new GameObject("HUD Actions").AddComponent<UIActions>();
            AddText(canvas.transform, "Score Label", "SCORE", 17, Cyan, TextAnchor.MiddleCenter, new Vector2(.5f, .95f), new Vector2(240, 32), FontStyle.Bold);
            Text score = AddText(canvas.transform, "Score", "00", 38, White, TextAnchor.MiddleCenter, new Vector2(.5f, .90f), new Vector2(260, 58), FontStyle.Bold);
            Text best = AddText(canvas.transform, "Best", "BEST  00", 18, Gold, TextAnchor.MiddleLeft, new Vector2(.12f, .94f), new Vector2(330, 42), FontStyle.Bold);
            Text lives = AddText(canvas.transform, "Lives", "♥♥♥", 28, new Color(1f, .35f, .48f), TextAnchor.MiddleRight, new Vector2(.86f, .94f), new Vector2(250, 46), FontStyle.Bold);
            Button pause = MakeButton(canvas.transform, "Pause Button", "Ⅱ", new Vector2(.95f, .94f), new Vector2(70, 58), new Color(.17f, .21f, .38f, .9f), White);
            UnityEventTools.AddPersistentListener(pause.onClick, actions.Pause);
            AddText(canvas.transform, "Hint", "CATCH THE GOLD   •   DODGE THE FUSE", 15, new Color(.78f, .83f, .94f), TextAnchor.MiddleCenter, new Vector2(.5f, .035f), new Vector2(850, 32));

            GameObject pausePanel = MakeOverlay(canvas.transform, "Pause Overlay");
            AddText(pausePanel.transform, "Paused Title", "PAUSED", 55, White, TextAnchor.MiddleCenter, new Vector2(.5f, .67f), new Vector2(700, 100), FontStyle.Bold);
            AddText(pausePanel.transform, "Paused Hint", "TAKE A BREATH. THE COINS CAN WAIT.", 18, Cyan, TextAnchor.MiddleCenter, new Vector2(.5f, .57f), new Vector2(800, 40));
            Button resume = MakeButton(pausePanel.transform, "Resume Button", "RESUME", new Vector2(.5f, .45f), new Vector2(330, 66), Gold, Ink);
            UnityEventTools.AddPersistentListener(resume.onClick, actions.Resume);
            Button pauseRestart = MakeButton(pausePanel.transform, "Restart Button", "RESTART", new Vector2(.5f, .35f), new Vector2(330, 60), new Color(.16f,.22f,.39f), White);
            UnityEventTools.AddPersistentListener(pauseRestart.onClick, actions.Restart);
            Button pauseMenu = MakeButton(pausePanel.transform, "Main Menu Button", "MAIN MENU", new Vector2(.5f, .26f), new Vector2(330, 60), new Color(.16f,.22f,.39f), White);
            UnityEventTools.AddPersistentListener(pauseMenu.onClick, actions.MainMenu);
            pausePanel.SetActive(false);

            GameObject overPanel = MakeOverlay(canvas.transform, "Game Over Overlay");
            AddText(overPanel.transform, "Game Over Title", "GAME OVER", 54, White, TextAnchor.MiddleCenter, new Vector2(.5f, .68f), new Vector2(800, 100), FontStyle.Bold);
            Text final = AddText(overPanel.transform, "Final Score", "FINAL SCORE  00\nBEST SCORE  00", 24, Gold, TextAnchor.MiddleCenter, new Vector2(.5f, .55f), new Vector2(700, 90), FontStyle.Bold);
            Button restart = MakeButton(overPanel.transform, "Restart Button", "PLAY AGAIN", new Vector2(.5f, .40f), new Vector2(350, 68), Gold, Ink);
            UnityEventTools.AddPersistentListener(restart.onClick, actions.Restart);
            Button menu = MakeButton(overPanel.transform, "Main Menu Button", "MAIN MENU", new Vector2(.5f, .30f), new Vector2(350, 62), new Color(.16f,.22f,.39f), White);
            UnityEventTools.AddPersistentListener(menu.onClick, actions.MainMenu);
            overPanel.SetActive(false);

            UIManager ui = canvas.gameObject.AddComponent<UIManager>();
            ui.Configure(score, best, lives, overPanel, pausePanel, final);
            var spawnerObject = new GameObject("Falling Object Spawner");
            Spawner spawner = spawnerObject.AddComponent<Spawner>();
            var spawnerSerialized = new SerializedObject(spawner);
            spawnerSerialized.FindProperty("coinPrefab").objectReferenceValue = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Gameplay/Coin.prefab");
            spawnerSerialized.FindProperty("bombPrefab").objectReferenceValue = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Gameplay/Bomb.prefab");
            spawnerSerialized.ApplyModifiedPropertiesWithoutUndo();
            CreateParticles();
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene(), "Assets/Scenes/GameScene.unity");
        }

        private static void CreateParticles()
        {
            var go = new GameObject("Catch Sparkles", typeof(ParticleSystem));
            ParticleSystem ps = go.GetComponent<ParticleSystem>();
            var main = ps.main; main.loop = false; main.playOnAwake = false; main.duration = .65f; main.startLifetime = .5f;
            main.startSpeed = 3.4f; main.startSize = .13f; main.startColor = Gold; main.gravityModifier = .25f;
            var emission = ps.emission; emission.enabled = false;
            var shape = ps.shape; shape.shapeType = ParticleSystemShapeType.Circle; shape.radius = .1f;
            var renderer = go.GetComponent<ParticleSystemRenderer>();
            renderer.material = new Material(Shader.Find("Sprites/Default"));
            var vfx = go.AddComponent<VfxSpawner>();
            var serialized = new SerializedObject(vfx); serialized.FindProperty("particles").objectReferenceValue = ps; serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static Canvas MakeCanvas(string name)
        {
            var go = new GameObject(name, typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            Canvas canvas = go.GetComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = go.GetComponent<CanvasScaler>(); scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080); scaler.matchWidthOrHeight = .5f;
            var eventSystem = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
            eventSystem.GetComponent<InputSystemUIInputModule>().AssignDefaultActions();
            return canvas;
        }

        private static Text AddText(Transform parent, string name, string content, int size, Color color, TextAnchor alignment, Vector2 anchor, Vector2 dimensions, FontStyle style = FontStyle.Normal)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Text)); go.transform.SetParent(parent, false);
            RectTransform rect = go.GetComponent<RectTransform>(); rect.anchorMin = rect.anchorMax = anchor; rect.pivot = anchor; rect.anchoredPosition = Vector2.zero; rect.sizeDelta = dimensions;
            Text text = go.GetComponent<Text>(); text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); text.text = content; text.fontSize = size; text.color = color; text.alignment = alignment; text.fontStyle = style; text.horizontalOverflow = HorizontalWrapMode.Wrap; text.verticalOverflow = VerticalWrapMode.Overflow; text.raycastTarget = false;
            return text;
        }

        private static GameObject MakePanel(Transform parent, string name, Vector2 anchor, Vector2 dimensions, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image)); go.transform.SetParent(parent, false);
            RectTransform rect = go.GetComponent<RectTransform>(); rect.anchorMin = rect.anchorMax = anchor; rect.pivot = anchor; rect.anchoredPosition = Vector2.zero; rect.sizeDelta = dimensions;
            var image = go.GetComponent<Image>(); image.color = color; image.raycastTarget = false;
            return go;
        }

        private static GameObject MakeOverlay(Transform parent, string name)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image)); go.transform.SetParent(parent, false);
            RectTransform rect = go.GetComponent<RectTransform>(); rect.anchorMin = Vector2.zero; rect.anchorMax = Vector2.one; rect.offsetMin = rect.offsetMax = Vector2.zero;
            go.GetComponent<Image>().color = new Color(.025f, .035f, .095f, .91f);
            var card = MakePanel(go.transform, "Panel", new Vector2(.5f,.49f), new Vector2(780,570), new Color(.07f,.09f,.19f,.98f));
            card.transform.SetAsFirstSibling();
            return go;
        }

        private static Button MakeButton(Transform parent, string name, string label, Vector2 anchor, Vector2 dimensions, Color fill, Color textColor)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button)); go.transform.SetParent(parent, false);
            RectTransform rect = go.GetComponent<RectTransform>(); rect.anchorMin = rect.anchorMax = anchor; rect.pivot = anchor; rect.anchoredPosition = Vector2.zero; rect.sizeDelta = dimensions;
            Image image = go.GetComponent<Image>(); image.color = fill; image.raycastTarget = true;
            Button button = go.GetComponent<Button>(); button.targetGraphic = image;
            var colors = button.colors; colors.normalColor = fill; colors.highlightedColor = Color.Lerp(fill, Color.white, .18f); colors.pressedColor = Color.Lerp(fill, Color.black, .1f); colors.selectedColor = colors.highlightedColor; button.colors = colors;
            Text text = AddText(go.transform, "Label", label, 24, textColor, TextAnchor.MiddleCenter, new Vector2(.5f,.5f), dimensions - new Vector2(28,14), FontStyle.Bold);
            text.raycastTarget = false;
            return button;
        }
    }
}
