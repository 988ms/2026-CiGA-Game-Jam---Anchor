using System;
using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public static class CatalogSceneSetup
{
    private const string CatalogScenePath = "Assets/Scenes/Catalog.unity";
    private const string StartScenePath = "Assets/Scenes/Start.unity";

    [MenuItem("GGUM/Setup Catalog Scene")]
    public static void SetupCatalogScene()
    {
        Scene scene = SceneManager.GetActiveScene();
        if (scene.name != "Catalog")
        {
            scene = EditorSceneManager.OpenScene(CatalogScenePath);
        }

        EnsureStartSceneInBuildSettings();
        EnsureEventSystem();

        TMP_Text chineseNameText = EnsureText(
            "CatalogChineseName",
            new Vector3(-4.45f, -1.55f, 0f),
            new Vector2(2.0f, 0.55f),
            1.0f,
            TextAlignmentOptions.Center,
            30);
        TMP_Text englishNameText = EnsureText(
            "CatalogEnglishName",
            new Vector3(2.55f, 3.52f, 0f),
            new Vector2(4.0f, 0.7f),
            0.9f,
            TextAlignmentOptions.Center,
            30);
        TMP_Text dangerLabelText = EnsureText(
            "CatalogDangerLabel",
            new Vector3(-6.62f, -3.42f, 0f),
            new Vector2(1.4f, 0.5f),
            0.56f,
            TextAlignmentOptions.Left,
            30);
        dangerLabelText.text = "危险度";

        SpriteRenderer photoRenderer = ConfigurePhoto();
        SpriteRenderer[] levelIcons = ConfigureLevelIcons();
        CatalogPageController controller = ConfigureController(photoRenderer, chineseNameText, englishNameText, levelIcons);

        ConfigureButton("ArrowRight", controller.NextPageEvent);
        ConfigureButton("ArrowLeft", controller.PreviousPageEvent);
        ConfigureButton("ExitButton", controller.ExitToStartEvent);

        controller.ShowPage(0);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();

        Debug.Log("Catalog scene configured: 6 pages, photo/name/level display, navigation buttons, Start exit.");
    }

    private static void EnsureStartSceneInBuildSettings()
    {
        List<EditorBuildSettingsScene> buildScenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        if (buildScenes.Exists(scene => scene.path == StartScenePath))
        {
            return;
        }

        buildScenes.Add(new EditorBuildSettingsScene(StartScenePath, true));
        EditorBuildSettings.scenes = buildScenes.ToArray();
    }

    private static void EnsureEventSystem()
    {
        Camera camera = Camera.main;
        if (camera == null)
        {
        GameObject cameraObject = FindSceneObject("Main Camera") ?? new GameObject("Main Camera");
            camera = cameraObject.GetComponent<Camera>();
            if (camera == null)
            {
                camera = cameraObject.AddComponent<Camera>();
            }
            cameraObject.tag = "MainCamera";
        }

        if (camera.GetComponent<Physics2DRaycaster>() == null)
        {
            camera.gameObject.AddComponent<Physics2DRaycaster>();
        }

        EventSystem eventSystem = UnityEngine.Object.FindFirstObjectByType<EventSystem>();
        if (eventSystem == null)
        {
            GameObject eventSystemObject = new GameObject("EventSystem");
            eventSystem = eventSystemObject.AddComponent<EventSystem>();
        }

        StandaloneInputModule standaloneInput = eventSystem.GetComponent<StandaloneInputModule>();
        if (standaloneInput != null)
        {
            UnityEngine.Object.DestroyImmediate(standaloneInput);
        }

        if (eventSystem.GetComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>() == null)
        {
            eventSystem.gameObject.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
        }
    }

    private static TMP_Text EnsureText(
        string name,
        Vector3 position,
        Vector2 size,
        float fontSize,
        TextAlignmentOptions alignment,
        int sortingOrder)
    {
        GameObject go = FindSceneObject(name) ?? new GameObject(name);
        TextMeshPro text = go.GetComponent<TextMeshPro>();
        if (text == null)
        {
            text = go.AddComponent<TextMeshPro>();
        }

        go.transform.position = position;
        go.transform.rotation = Quaternion.identity;
        go.transform.localScale = Vector3.one;
        text.rectTransform.sizeDelta = size;
        text.fontSize = fontSize;
        text.alignment = alignment;
        text.textWrappingMode = TextWrappingModes.NoWrap;
        text.overflowMode = TextOverflowModes.Overflow;
        text.color = Color.white;
        text.sortingOrder = sortingOrder;

        TMP_FontAsset font = LoadFont();
        if (font != null)
        {
            text.font = font;
        }

        EditorUtility.SetDirty(go);
        EditorUtility.SetDirty(text);
        return text;
    }

    private static TMP_FontAsset LoadFont()
    {
        string[] candidates =
        {
            "Assets/DottedSongtiSquareRegular SDF.asset",
            "Assets/Resources/Fonts/DottedSongtiSquareRegular SDF.asset",
            "Assets/Fonts/DottedSongtiSquareRegular SDF.asset",
            "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset"
        };

        foreach (string candidate in candidates)
        {
            TMP_FontAsset font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(candidate);
            if (font != null)
            {
                return font;
            }
        }

        return null;
    }

    private static SpriteRenderer ConfigurePhoto()
    {
        GameObject photoObject = FindSceneObject("CatalogPhoto");
        if (photoObject == null)
        {
            photoObject = FindSceneObject("D001_0");
        }
        if (photoObject == null)
        {
            photoObject = new GameObject("CatalogPhoto");
        }
        photoObject.name = "CatalogPhoto";

        SpriteRenderer photoRenderer = photoObject.GetComponent<SpriteRenderer>();
        if (photoRenderer == null)
        {
            photoRenderer = photoObject.AddComponent<SpriteRenderer>();
        }
        photoRenderer.sprite = LoadSprite("Assets/ArtAssets/Catalog/D001.png", "D001_0");
        photoRenderer.sortingOrder = 10;
        photoObject.transform.position = new Vector3(-4.53f, 1.05f, 0f);
        photoObject.transform.rotation = Quaternion.identity;
        photoObject.transform.localScale = new Vector3(0.82f, 0.82f, 1f);

        EditorUtility.SetDirty(photoObject);
        EditorUtility.SetDirty(photoRenderer);
        return photoRenderer;
    }

    private static SpriteRenderer[] ConfigureLevelIcons()
    {
        Sprite levelSprite = LoadSprite("Assets/ArtAssets/Catalog/UI/E_tujianexport3.png", "E_tujianexport3_0");
        SpriteRenderer[] levelRenderers = new SpriteRenderer[5];

        for (int i = 0; i < levelRenderers.Length; i++)
        {
            string objectName = i == 0 ? "Level" : "Level_" + (i + 1);
            GameObject levelObject = FindSceneObject(objectName);
            if (i > 0)
            {
                foreach (GameObject generatedLevelObject in FindSceneObjects(objectName))
                {
                    UnityEngine.Object.DestroyImmediate(generatedLevelObject);
                }
                levelObject = null;
            }
            if (levelObject == null)
            {
                levelObject = new GameObject(objectName);
            }

            SpriteRenderer renderer = levelObject.GetComponent<SpriteRenderer>();
            if (renderer == null)
            {
                renderer = levelObject.AddComponent<SpriteRenderer>();
            }
            renderer.sprite = levelSprite;
            renderer.sortingOrder = 20;
            levelObject.transform.position = new Vector3(-5.54f + i * 0.42f, -3.42f, 0f);
            levelObject.transform.rotation = Quaternion.identity;
            levelObject.transform.localScale = new Vector3(1.25f, 1.25f, 1f);
            levelRenderers[i] = renderer;

            EditorUtility.SetDirty(levelObject);
            EditorUtility.SetDirty(renderer);
        }

        return levelRenderers;
    }

    private static CatalogPageController ConfigureController(
        SpriteRenderer photoRenderer,
        TMP_Text chineseNameText,
        TMP_Text englishNameText,
        SpriteRenderer[] levelIcons)
    {
        GameObject controllerObject = FindSceneObject("CatalogPageController");
        if (controllerObject == null)
        {
            controllerObject = new GameObject("CatalogPageController");
        }

        CatalogPageController controller = controllerObject.GetComponent<CatalogPageController>();
        if (controller == null)
        {
            controller = controllerObject.AddComponent<CatalogPageController>();
        }
        SerializedObject serializedController = new SerializedObject(controller);

        SerializedProperty pagesProperty = serializedController.FindProperty("pages");
        pagesProperty.arraySize = 6;

        string[] chineseNames = { "遗弃者", "镜像者", "爬行者", "提灯者", "倒行者", "茧化者" };
        string[] englishNames = { "The Abandoned", "The Mirror", "The Crawler", "The Lantern", "The Reverser", "The Chrysalis" };
        int[] dangerLevels = { 2, 3, 3, 4, 4, 5 };

        for (int i = 0; i < pagesProperty.arraySize; i++)
        {
            SerializedProperty pageProperty = pagesProperty.GetArrayElementAtIndex(i);
            pageProperty.FindPropertyRelative("photo").objectReferenceValue = LoadSprite(
                $"Assets/ArtAssets/Catalog/D{i + 1:000}.png",
                $"D{i + 1:000}_0");
            pageProperty.FindPropertyRelative("chineseName").stringValue = chineseNames[i];
            pageProperty.FindPropertyRelative("englishName").stringValue = englishNames[i];
            pageProperty.FindPropertyRelative("dangerLevel").intValue = dangerLevels[i];
        }

        serializedController.FindProperty("photoRenderer").objectReferenceValue = photoRenderer;
        serializedController.FindProperty("chineseNameText").objectReferenceValue = chineseNameText;
        serializedController.FindProperty("englishNameText").objectReferenceValue = englishNameText;
        serializedController.FindProperty("arrowLeft").objectReferenceValue = FindSceneObject("ArrowLeft");
        serializedController.FindProperty("arrowRight").objectReferenceValue = FindSceneObject("ArrowRight");
        serializedController.FindProperty("startSceneName").stringValue = "Start";

        SerializedProperty levelsProperty = serializedController.FindProperty("levelIcons");
        levelsProperty.arraySize = levelIcons.Length;
        for (int i = 0; i < levelIcons.Length; i++)
        {
            levelsProperty.GetArrayElementAtIndex(i).objectReferenceValue = levelIcons[i];
        }

        serializedController.ApplyModifiedPropertiesWithoutUndo();
        EditorUtility.SetDirty(controllerObject);
        EditorUtility.SetDirty(controller);
        return controller;
    }

    private static void ConfigureButton(string objectName, UnityEngine.Events.UnityAction<BaseEventData> action)
    {
        GameObject go = FindSceneObject(objectName);
        if (go == null)
        {
            throw new InvalidOperationException($"Missing button object: {objectName}");
        }

        SpriteRenderer renderer = go.GetComponent<SpriteRenderer>();
        if (renderer != null)
        {
            renderer.sortingOrder = 25;
        }

        BoxCollider2D collider = go.GetComponent<BoxCollider2D>();
        if (collider == null)
        {
            collider = go.AddComponent<BoxCollider2D>();
        }
        collider.isTrigger = true;
        if (renderer != null && renderer.sprite != null)
        {
            collider.offset = renderer.sprite.bounds.center;
            collider.size = renderer.sprite.bounds.size;
        }

        EventTrigger trigger = go.GetComponent<EventTrigger>();
        if (trigger == null)
        {
            trigger = go.AddComponent<EventTrigger>();
        }
        trigger.triggers.Clear();
        EventTrigger.Entry entry = new EventTrigger.Entry { eventID = EventTriggerType.PointerClick };
        UnityEventTools.AddPersistentListener(entry.callback, action);
        trigger.triggers.Add(entry);

        EditorUtility.SetDirty(go);
        EditorUtility.SetDirty(collider);
        EditorUtility.SetDirty(trigger);
    }

    private static Sprite LoadSprite(string assetPath, string spriteName)
    {
        UnityEngine.Object[] assets = AssetDatabase.LoadAllAssetsAtPath(assetPath);
        foreach (UnityEngine.Object asset in assets)
        {
            if (asset is Sprite sprite && sprite.name == spriteName)
            {
                return sprite;
            }
        }

        return AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
    }

    private static GameObject FindSceneObject(string objectName)
    {
        foreach (GameObject go in Resources.FindObjectsOfTypeAll<GameObject>())
        {
            if (go.name == objectName && go.scene.IsValid())
            {
                return go;
            }
        }

        return null;
    }

    private static List<GameObject> FindSceneObjects(string objectName)
    {
        List<GameObject> results = new List<GameObject>();
        foreach (GameObject go in Resources.FindObjectsOfTypeAll<GameObject>())
        {
            if (go.name == objectName && go.scene.IsValid())
            {
                results.Add(go);
            }
        }

        return results;
    }
}
