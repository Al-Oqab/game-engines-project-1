using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// One-time editor helper that builds the game's scene setup (lava, audio, effects,
// UI, pause menu and main menu scene) and wires every reference.
// Run it from the menu "Tools/Setup Lava Game" or with -executeMethod LavaGameSetup.Run.
public static class LavaGameSetup
{
    const string GameScenePath = "Assets/Game/Scenes/Main Scene.unity";
    const string MenuScenePath = "Assets/Game/Scenes/Main Menu.unity";
    const string MaterialsFolder = "Assets/Game/Materials";

    static Font font;

    [MenuItem("Tools/Setup Lava Game")]
    public static void Run()
    {
        font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (!AssetDatabase.IsValidFolder(MaterialsFolder)) AssetDatabase.CreateFolder("Assets/Game", "Materials");

        SetupGameScene();
        SetupMenuScene();

        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(MenuScenePath, true),
            new EditorBuildSettingsScene(GameScenePath, true),
        };
        PlayerSettings.productName = "Lava Climb";

        AssetDatabase.SaveAssets();
        Debug.Log("LavaGameSetup: done");
    }

    static void SetupGameScene()
    {
        Scene scene = EditorSceneManager.OpenScene(GameScenePath, OpenSceneMode.Single);

        if (GameObject.Find("Lava") != null)
        {
            Debug.LogWarning("LavaGameSetup: the game scene is already set up, skipping it.");
            return;
        }

        PlayerController player = Object.FindFirstObjectByType<PlayerController>();
        GameManager gameManager = Object.FindFirstObjectByType<GameManager>();
        Camera camera = Camera.main;

        SetField(gameManager, "player", player.transform);

        // Jump sound on the player
        AudioSource jumpSource = player.gameObject.AddComponent<AudioSource>();
        jumpSource.playOnAwake = false;
        jumpSource.clip = LoadAudio("jump");
        SetField(player, "jumpSound", jumpSource);

        // Rising lava with the custom shader
        Material lavaMaterial = CreateMaterial("Lava", Shader.Find("Custom/Lava"));
        GameObject lava = new GameObject("Lava");
        SpriteRenderer lavaRenderer = lava.AddComponent<SpriteRenderer>();
        lavaRenderer.sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Game/Sprites/Square.png");
        lavaRenderer.sharedMaterial = lavaMaterial;
        lavaRenderer.sortingOrder = 10;
        lava.transform.localScale = new Vector3(60f, 20f, 1f);
        lava.transform.position = new Vector3(0f, player.transform.position.y - 12f - 10f, 0f);
        RisingLava risingLava = lava.AddComponent<RisingLava>();
        SetField(risingLava, "player", player.transform);

        // Background music
        GameObject music = new GameObject("Music");
        AudioSource musicSource = music.AddComponent<AudioSource>();
        musicSource.clip = LoadAudio("music");
        musicSource.loop = true;
        musicSource.playOnAwake = true;
        musicSource.volume = 0.4f;

        // Post processing must be enabled on the camera for volumes to have an effect
        camera.GetUniversalAdditionalCameraData().renderPostProcessing = true;

        // Death effects: red vignette volume, particle burst and death sound
        GameObject volumeObject = new GameObject("Death Volume");
        Volume volume = volumeObject.AddComponent<Volume>();
        volume.isGlobal = true;
        volume.priority = 10f;
        volume.weight = 0f;
        volume.sharedProfile = CreateDeathProfile();

        ParticleSystem particles = CreateDeathParticles();

        GameObject feedbackObject = new GameObject("Death Feedback");
        AudioSource deathSource = feedbackObject.AddComponent<AudioSource>();
        deathSource.playOnAwake = false;
        deathSource.clip = LoadAudio("death");
        DeathFeedback feedback = feedbackObject.AddComponent<DeathFeedback>();
        SetField(feedback, "player", player.transform);
        SetField(feedback, "deathParticles", particles);
        SetField(feedback, "deathSound", deathSource);
        SetField(feedback, "deathVolume", volume);

        // HUD and pause menu
        Canvas canvas = CreateCanvas();
        Text scoreText = CreateText(canvas.transform, "Score Text", "Score: 0\nBest: 0", 40, TextAnchor.UpperLeft,
            new Vector2(0f, 1f), new Vector2(30f, -30f), new Vector2(500f, 120f));
        ScoreUI scoreUI = canvas.gameObject.AddComponent<ScoreUI>();
        SetField(scoreUI, "scoreText", scoreText);

        GameObject pausePanel = CreatePanel(canvas.transform, "Pause Panel");
        CreateText(pausePanel.transform, "Title", "Paused", 80, TextAnchor.MiddleCenter,
            new Vector2(0.5f, 0.5f), new Vector2(0f, 180f), new Vector2(600f, 120f));
        Button resumeButton = CreateButton(pausePanel.transform, "Resume Button", "Resume", new Vector2(0f, 20f));
        Button quitButton = CreateButton(pausePanel.transform, "Main Menu Button", "Main Menu", new Vector2(0f, -110f));

        PauseMenu pauseMenu = canvas.gameObject.AddComponent<PauseMenu>();
        SetField(pauseMenu, "pausePanel", pausePanel);
        UnityEventTools.AddPersistentListener(resumeButton.onClick, pauseMenu.Resume);
        UnityEventTools.AddPersistentListener(quitButton.onClick, pauseMenu.QuitToMainMenu);
        pausePanel.SetActive(false);

        CreateEventSystem();
        EditorSceneManager.SaveScene(scene);
    }

    static void SetupMenuScene()
    {
        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        Camera.main.clearFlags = CameraClearFlags.SolidColor;
        Camera.main.backgroundColor = new Color(0.12f, 0.03f, 0.02f);

        Canvas canvas = CreateCanvas();
        CreateText(canvas.transform, "Title", "LAVA CLIMB", 110, TextAnchor.MiddleCenter,
            new Vector2(0.5f, 0.5f), new Vector2(0f, 300f), new Vector2(1200f, 160f)).color = new Color(1f, 0.55f, 0.1f);
        Text highscoreText = CreateText(canvas.transform, "Highscore Text", "Highscore: 0", 48, TextAnchor.MiddleCenter,
            new Vector2(0.5f, 0.5f), new Vector2(0f, 170f), new Vector2(800f, 80f));
        CreateText(canvas.transform, "Controls Text",
            "Left click: jump left    Right click: jump right    Esc: pause\nClimb as high as you can before the lava reaches you!",
            30, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), new Vector2(0f, -330f), new Vector2(1400f, 120f));
        Button playButton = CreateButton(canvas.transform, "Play Button", "Play", new Vector2(0f, 0f));
        Button exitButton = CreateButton(canvas.transform, "Exit Button", "Exit", new Vector2(0f, -130f));

        MainMenu mainMenu = canvas.gameObject.AddComponent<MainMenu>();
        SetField(mainMenu, "highscoreText", highscoreText);
        UnityEventTools.AddPersistentListener(playButton.onClick, mainMenu.Play);
        UnityEventTools.AddPersistentListener(exitButton.onClick, mainMenu.Quit);

        CreateEventSystem();
        EditorSceneManager.SaveScene(scene, MenuScenePath);
    }

    static VolumeProfile CreateDeathProfile()
    {
        string path = "Assets/Game/Settings/DeathVolumeProfile.asset";
        if (!AssetDatabase.IsValidFolder("Assets/Game/Settings")) AssetDatabase.CreateFolder("Assets/Game", "Settings");

        VolumeProfile profile = ScriptableObject.CreateInstance<VolumeProfile>();
        AssetDatabase.CreateAsset(profile, path);

        Vignette vignette = profile.Add<Vignette>(true);
        vignette.color.Override(new Color(0.9f, 0f, 0f));
        vignette.intensity.Override(0.55f);
        vignette.smoothness.Override(0.8f);
        AssetDatabase.AddObjectToAsset(vignette, profile);

        ColorAdjustments colorAdjustments = profile.Add<ColorAdjustments>(true);
        colorAdjustments.saturation.Override(-60f);
        AssetDatabase.AddObjectToAsset(colorAdjustments, profile);

        EditorUtility.SetDirty(profile);
        return profile;
    }

    static ParticleSystem CreateDeathParticles()
    {
        GameObject particlesObject = new GameObject("Death Particles");
        ParticleSystem particles = particlesObject.AddComponent<ParticleSystem>();
        particles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        ParticleSystem.MainModule main = particles.main;
        main.loop = false;
        main.playOnAwake = false;
        main.duration = 1f;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.4f, 0.9f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(3f, 9f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.15f, 0.4f);
        main.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, 0.3f, 0f), new Color(1f, 0.85f, 0.2f));
        main.gravityModifier = 1.5f;

        ParticleSystem.EmissionModule emission = particles.emission;
        emission.rateOverTime = 0f;
        emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 50) });

        ParticleSystem.ShapeModule shape = particles.shape;
        shape.shapeType = ParticleSystemShapeType.Circle;
        shape.radius = 0.2f;

        ParticleSystemRenderer particleRenderer = particlesObject.GetComponent<ParticleSystemRenderer>();
        particleRenderer.sharedMaterial = CreateMaterial("Death Particles", Shader.Find("Universal Render Pipeline/Particles/Unlit"));
        particleRenderer.sortingOrder = 20;
        return particles;
    }

    static Material CreateMaterial(string name, Shader shader)
    {
        string path = $"{MaterialsFolder}/{name}.mat";
        Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            material = new Material(shader);
            AssetDatabase.CreateAsset(material, path);
        }
        return material;
    }

    static AudioClip LoadAudio(string name)
    {
        return AssetDatabase.LoadAssetAtPath<AudioClip>($"Assets/Game/Audio/{name}.wav");
    }

    static void SetField(Object target, string fieldName, Object value)
    {
        SerializedObject serializedObject = new SerializedObject(target);
        SerializedProperty property = serializedObject.FindProperty(fieldName);
        if (property == null)
        {
            Debug.LogError($"LavaGameSetup: field '{fieldName}' not found on {target.GetType().Name}");
            return;
        }
        property.objectReferenceValue = value;
        serializedObject.ApplyModifiedPropertiesWithoutUndo();
    }

    static Canvas CreateCanvas()
    {
        GameObject canvasObject = new GameObject("Canvas");
        Canvas canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;
        canvasObject.AddComponent<GraphicRaycaster>();
        return canvas;
    }

    static void CreateEventSystem()
    {
        if (Object.FindFirstObjectByType<EventSystem>() != null) return;
        GameObject eventSystem = new GameObject("EventSystem");
        eventSystem.AddComponent<EventSystem>();
        eventSystem.AddComponent<StandaloneInputModule>();
    }

    static Text CreateText(Transform parent, string name, string content, int size, TextAnchor alignment,
        Vector2 anchor, Vector2 position, Vector2 boxSize)
    {
        GameObject textObject = new GameObject(name, typeof(RectTransform));
        textObject.transform.SetParent(parent, false);
        RectTransform rect = textObject.GetComponent<RectTransform>();
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = anchor;
        rect.anchoredPosition = position;
        rect.sizeDelta = boxSize;

        Text text = textObject.AddComponent<Text>();
        text.font = font;
        text.fontSize = size;
        text.alignment = alignment;
        text.color = Color.white;
        text.text = content;
        text.raycastTarget = false;
        return text;
    }

    static GameObject CreatePanel(Transform parent, string name)
    {
        GameObject panel = new GameObject(name, typeof(RectTransform));
        panel.transform.SetParent(parent, false);
        RectTransform rect = panel.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
        Image image = panel.AddComponent<Image>();
        image.color = new Color(0f, 0f, 0f, 0.7f);
        return panel;
    }

    static Button CreateButton(Transform parent, string name, string label, Vector2 position)
    {
        GameObject buttonObject = new GameObject(name, typeof(RectTransform));
        buttonObject.transform.SetParent(parent, false);
        RectTransform rect = buttonObject.GetComponent<RectTransform>();
        rect.anchoredPosition = position;
        rect.sizeDelta = new Vector2(400f, 100f);

        Image image = buttonObject.AddComponent<Image>();
        image.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
        image.type = Image.Type.Sliced;
        image.color = new Color(0.85f, 0.3f, 0.05f);
        Button button = buttonObject.AddComponent<Button>();

        CreateText(buttonObject.transform, "Label", label, 44, TextAnchor.MiddleCenter,
            new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(400f, 100f));
        return button;
    }
}
