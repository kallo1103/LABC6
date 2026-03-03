using UnityEngine;
using UnityEditor;
using UnityEditor.Animations;
using System.IO;
using System.Collections.Generic;

/// <summary>
/// LABC6 Generator – Two-phase generation:
/// Phase 1: Generate sprite PNGs + force import
/// Phase 2: Create scenes with prefabs (delayed to ensure sprites are ready)
/// </summary>
public class LABC6GeneratorWindow : EditorWindow
{
    private Vector2 scrollPos;
    private string statusMessage = "Ready to generate labs.";
    private bool isGenerating = false;

    private const string ROOT = "Assets/LABC6";
    private const string SPRITES = "Assets/LABC6/Sprites";
    private const string PREFABS = "Assets/LABC6/Prefabs";
    private const string SCENES = "Assets/LABC6/Scenes";
    private const string CLIPS = "Assets/LABC6/Animations/Clips";
    private const string CTRLS = "Assets/LABC6/Animations/Controllers";

    [MenuItem("LABC6/Generate Labs")]
    public static void ShowWindow()
    {
        GetWindow<LABC6GeneratorWindow>("LABC6 Generator").minSize = new Vector2(500, 600);
    }

    private void OnGUI()
    {
        scrollPos = EditorGUILayout.BeginScrollView(scrollPos);
        try
        {
            EditorGUILayout.Space(10);
            EditorGUILayout.LabelField("LABC6 – Chapter 6: Sprites & Animations", EditorStyles.boldLabel);
            EditorGUILayout.Space(5);
            EditorGUILayout.HelpBox(statusMessage, MessageType.None);
            EditorGUILayout.Space(10);

            GUI.enabled = !isGenerating;

            if (GUILayout.Button("★ Generate All Labs ★", GUILayout.Height(40)))
                EditorApplication.delayCall += StartGeneration;

            GUI.enabled = true;
        }
        finally
        {
            EditorGUILayout.EndScrollView();
        }
    }

    // ==================== TWO-PHASE GENERATION ====================

    private void StartGeneration()
    {
        isGenerating = true;
        statusMessage = "Phase 1: Generating sprites...";
        Repaint();

        try
        {
            SetupDirectories();
            SetupSortingLayers();
            GenerateAllSpritePNGs();

            // Force Unity to fully import all new files
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);

            ConfigureAllSpriteImports();

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);

            statusMessage = "Phase 1 done. Starting Phase 2...";
            Repaint();

            // Phase 2 via delayCall – sprites are guaranteed to be imported
            EditorApplication.delayCall += Phase2_GenerateScenes;
        }
        catch (System.Exception e)
        {
            statusMessage = $"✗ Phase 1 Error: {e.Message}";
            Debug.LogError($"[LABC6] {e}");
            isGenerating = false;
        }
    }

    private void Phase2_GenerateScenes()
    {
        try
        {
            // Verify sprites are loaded
            Sprite test = AssetDatabase.LoadAssetAtPath<Sprite>(SPRITES + "/Placeholders/Placeholder_Square.png");
            Debug.Log($"[LABC6] Sprite verification: {(test != null ? "✓ OK" : "✗ FAIL")}");

            if (test == null)
            {
                // Try one more refresh
                AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
                test = AssetDatabase.LoadAssetAtPath<Sprite>(SPRITES + "/Placeholders/Placeholder_Square.png");
                if (test == null)
                {
                    statusMessage = "✗ Sprites still not loaded. Try closing and reopening Unity.";
                    isGenerating = false;
                    Repaint();
                    return;
                }
            }

            // Delete old animations to force recreation with new sprite-swap format
            DeleteOldAnimations();

            BuildLab1();
            BuildLab2();
            BuildLab3();
            BuildLab4();
            BuildLab5();
            BuildLab6();
            BuildLab7();
            BuildLab8();
            BuildMiniProject();

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            statusMessage = "✓ All 9 labs generated!\nOpen scenes from Assets/LABC6/Scenes/";
            Debug.Log("[LABC6] ✓ All labs complete!");
        }
        catch (System.Exception e)
        {
            statusMessage = $"✗ Phase 2 Error: {e.Message}";
            Debug.LogError($"[LABC6] {e}");
        }
        finally
        {
            isGenerating = false;
            Repaint();
        }
    }

    // ==================== DIRECTORY SETUP ====================
    private void SetupDirectories()
    {
        string[] dirs = {
            ROOT, SPRITES, PREFABS, SCENES,
            ROOT + "/Animations", CLIPS, CTRLS,
            SPRITES + "/Placeholders", SPRITES + "/Characters",
            SPRITES + "/Backgrounds", SPRITES + "/FX",
            PREFABS + "/Lab1", PREFABS + "/Lab2", PREFABS + "/Lab3",
            PREFABS + "/Lab4", PREFABS + "/Lab5", PREFABS + "/Lab6",
            PREFABS + "/Lab7", PREFABS + "/Lab8", PREFABS + "/MiniProject"
        };
        foreach (var d in dirs) MakeFolder(d);
    }

    private void MakeFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        string parent = Path.GetDirectoryName(path).Replace("\\", "/");
        if (!AssetDatabase.IsValidFolder(parent)) MakeFolder(parent);
        AssetDatabase.CreateFolder(parent, Path.GetFileName(path));
    }

    // ==================== SORTING LAYERS ====================
    private void SetupSortingLayers()
    {
        var tagMgr = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        var layers = tagMgr.FindProperty("m_SortingLayers");

        AddLayer(layers, "Background");
        AddLayer(layers, "Player");
        AddLayer(layers, "FX");

        tagMgr.ApplyModifiedPropertiesWithoutUndo();
    }

    private void AddLayer(SerializedProperty layers, string name)
    {
        for (int i = 0; i < layers.arraySize; i++)
            if (layers.GetArrayElementAtIndex(i).FindPropertyRelative("name").stringValue == name) return;
        layers.InsertArrayElementAtIndex(layers.arraySize);
        var l = layers.GetArrayElementAtIndex(layers.arraySize - 1);
        l.FindPropertyRelative("name").stringValue = name;
        l.FindPropertyRelative("uniqueID").intValue = name.GetHashCode();
    }

    // ==================== PHASE 1: SPRITE PNGS ====================
    private void GenerateAllSpritePNGs()
    {
        WritePNG(LABC6_TextureGenerator.CreateSolidTexture(64, 64, new Color(0.3f, 0.6f, 1f)),
            SPRITES + "/Placeholders/Placeholder_Square.png");
        WritePNG(LABC6_TextureGenerator.CreateCircleTexture(64, new Color(0.2f, 0.8f, 0.3f)),
            SPRITES + "/Placeholders/Placeholder_Circle.png");
        WritePNG(LABC6_TextureGenerator.CreateTriangleTexture(64, new Color(1f, 0.4f, 0.2f)),
            SPRITES + "/Placeholders/Placeholder_Triangle.png");
        WritePNG(LABC6_TextureGenerator.CreateGradientTexture(256, 256,
            new Color(0.15f, 0.15f, 0.35f), new Color(0.05f, 0.05f, 0.15f)),
            SPRITES + "/Backgrounds/Background_Gradient.png");
        WritePNG(LABC6_TextureGenerator.CreateCharacterSpriteSheet(64, 64, 6, new Color(0.9f, 0.7f, 0.2f)),
            SPRITES + "/Characters/Character_SpriteSheet.png");
        WritePNG(LABC6_TextureGenerator.CreateCharacterSpriteSheet(64, 64, 1, new Color(0.2f, 0.6f, 0.9f)),
            SPRITES + "/Characters/Character_Single.png");
        WritePNG(LABC6_TextureGenerator.CreateStarTexture(64, new Color(1f, 1f, 0.3f)),
            SPRITES + "/FX/FX_Star.png");
        WritePNG(LABC6_TextureGenerator.CreateCircleTexture(128, new Color(0.9f, 0.3f, 0.5f)),
            SPRITES + "/Placeholders/PPU_Test_100.png");
        WritePNG(LABC6_TextureGenerator.CreateCircleTexture(128, new Color(0.9f, 0.3f, 0.5f)),
            SPRITES + "/Placeholders/PPU_Test_50.png");

        // ===== ANIMATION SPRITE SHEETS (chân tay chuyển động) =====
        WritePNG(LABC6_TextureGenerator.CreateIdleSpriteSheet(64, 64, 4),
            SPRITES + "/Characters/Anim_Idle.png");
        WritePNG(LABC6_TextureGenerator.CreateRunSpriteSheet(64, 64, 6),
            SPRITES + "/Characters/Anim_Run.png");
        WritePNG(LABC6_TextureGenerator.CreateAttackSpriteSheet(64, 64, 4),
            SPRITES + "/Characters/Anim_Attack.png");

        Color[] c = { new Color(1,0.3f,0.3f,0.7f), new Color(0.3f,1,0.3f,0.7f),
            new Color(0.3f,0.3f,1,0.7f), new Color(1,1,0.3f,0.7f), new Color(1,0.3f,1,0.7f) };
        for (int i = 0; i < c.Length; i++)
            WritePNG(LABC6_TextureGenerator.CreateCircleTexture(96, c[i]),
                SPRITES + $"/Placeholders/TransSort_{i}.png");

        Debug.Log("[LABC6] All PNGs written to disk.");
    }

    private void WritePNG(Texture2D tex, string assetPath)
    {
        string full = Path.GetFullPath(Path.Combine(Application.dataPath, "..", assetPath));
        string dir = Path.GetDirectoryName(full);
        if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
        File.WriteAllBytes(full, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);
    }

    private void ConfigureAllSpriteImports()
    {
        SetSpriteImport(SPRITES + "/Placeholders/Placeholder_Square.png", 100);
        SetSpriteImport(SPRITES + "/Placeholders/Placeholder_Circle.png", 100);
        SetSpriteImport(SPRITES + "/Placeholders/Placeholder_Triangle.png", 100);
        SetSpriteImport(SPRITES + "/Backgrounds/Background_Gradient.png", 100);
        SetSpriteImport(SPRITES + "/Characters/Character_Single.png", 100);
        SetSpriteImport(SPRITES + "/FX/FX_Star.png", 100);
        SetSpriteImport(SPRITES + "/Placeholders/PPU_Test_100.png", 100);
        SetSpriteImport(SPRITES + "/Placeholders/PPU_Test_50.png", 50);
        for (int i = 0; i < 5; i++)
            SetSpriteImport(SPRITES + $"/Placeholders/TransSort_{i}.png", 100);

        // Sprite sheets: Multiple mode
        SetSpriteSheetImport(SPRITES + "/Characters/Character_SpriteSheet.png", 64, 64, 6);
        SetSpriteSheetImport(SPRITES + "/Characters/Anim_Idle.png", 64, 64, 4);
        SetSpriteSheetImport(SPRITES + "/Characters/Anim_Run.png", 64, 64, 6);
        SetSpriteSheetImport(SPRITES + "/Characters/Anim_Attack.png", 64, 64, 4);
    }

    private void SetSpriteImport(string path, int ppu)
    {
        var imp = AssetImporter.GetAtPath(path) as TextureImporter;
        if (imp == null) { Debug.LogWarning($"[LABC6] No importer: {path}"); return; }
        imp.textureType = TextureImporterType.Sprite;
        imp.spriteImportMode = SpriteImportMode.Single;
        imp.spritePixelsPerUnit = ppu;
        imp.filterMode = FilterMode.Point;
        imp.textureCompression = TextureImporterCompression.Uncompressed;
        imp.SaveAndReimport();
    }

    private void SetSpriteSheetImport(string path, int fw, int fh, int count)
    {
        var imp = AssetImporter.GetAtPath(path) as TextureImporter;
        if (imp == null) return;
        imp.textureType = TextureImporterType.Sprite;
        imp.spriteImportMode = SpriteImportMode.Multiple;
        imp.filterMode = FilterMode.Point;
        imp.textureCompression = TextureImporterCompression.Uncompressed;

        var metas = new List<SpriteMetaData>();
        for (int i = 0; i < count; i++)
        {
            metas.Add(new SpriteMetaData {
                name = $"Frame_{i}",
                rect = new Rect(i * fw, 0, fw, fh),
                alignment = (int)SpriteAlignment.BottomCenter,
                pivot = new Vector2(0.5f, 0)
            });
        }
        imp.spritesheet = metas.ToArray();
        imp.SaveAndReimport();
    }

    // ==================== SPRITE LOADING ====================
    private Sprite S(string path)
    {
        Sprite s = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        if (s == null) Debug.LogError($"[LABC6] SPRITE NULL: {path}");
        return s;
    }

    private Sprite[] SMulti(string path)
    {
        var list = new List<Sprite>();
        foreach (var o in AssetDatabase.LoadAllAssetsAtPath(path))
            if (o is Sprite sp) list.Add(sp);
        if (list.Count == 0) Debug.LogError($"[LABC6] NO SPRITES AT: {path}");
        return list.ToArray();
    }

    // ==================== SCENE HELPERS ====================
    private void NewScene(string name)
    {
        UnityEditor.SceneManagement.EditorSceneManager.NewScene(
            UnityEditor.SceneManagement.NewSceneSetup.DefaultGameObjects,
            UnityEditor.SceneManagement.NewSceneMode.Single);

        // Remove directional light
        var light = GameObject.FindFirstObjectByType<Light>();
        if (light != null) Object.DestroyImmediate(light.gameObject);

        // 2D camera
        Camera cam = Camera.main;
        if (cam != null)
        {
            cam.orthographic = true;
            cam.orthographicSize = 5;
            cam.backgroundColor = new Color(0.12f, 0.12f, 0.18f);
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.transform.position = new Vector3(0, 0, -10);
        }
    }

    private void Save(string name)
    {
        string path = SCENES + "/" + name + ".unity";
        UnityEditor.SceneManagement.EditorSceneManager.SaveScene(
            UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene(), path);
    }

    private void SavePrefab(GameObject go, string path)
    {
        MakeFolder(Path.GetDirectoryName(path).Replace("\\", "/"));
        PrefabUtility.SaveAsPrefabAssetAndConnect(go, path, InteractionMode.AutomatedAction);
    }

    // ==================== ANIMATION HELPERS ====================

    /// <summary>
    /// Xóa tất cả animation clips và controllers cũ để tạo mới.
    /// </summary>
    private void DeleteOldAnimations()
    {
        // Delete all .anim files in Clips folder
        string clipsFullPath = Path.GetFullPath(Path.Combine(Application.dataPath, "..", CLIPS));
        if (Directory.Exists(clipsFullPath))
        {
            foreach (var file in Directory.GetFiles(clipsFullPath, "*.anim"))
            {
                string assetPath = CLIPS + "/" + Path.GetFileName(file);
                AssetDatabase.DeleteAsset(assetPath);
            }
        }

        // Delete all .controller files
        string ctrlsFullPath = Path.GetFullPath(Path.Combine(Application.dataPath, "..", CTRLS));
        if (Directory.Exists(ctrlsFullPath))
        {
            foreach (var file in Directory.GetFiles(ctrlsFullPath, "*.controller"))
            {
                string assetPath = CTRLS + "/" + Path.GetFileName(file);
                AssetDatabase.DeleteAsset(assetPath);
            }
        }

        AssetDatabase.Refresh();
        Debug.Log("[LABC6] Old animations deleted.");
    }

    private AnimationClip GetOrMakeClip(string path, System.Func<AnimationClip> make)
    {
        var c = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
        return c != null ? c : make();
    }

    /// <summary>
    /// Tạo Animation Clip thay đổi SPRITE (sprite-swap) từ sprite sheet.
    /// Đây là cách đúng để làm 2D animation trong Unity.
    /// </summary>
    private AnimationClip MakeSpriteClip(string clipPath, string sheetPath, float fps, bool loop)
    {
        Sprite[] sprites = SMulti(sheetPath);
        if (sprites.Length == 0)
        {
            Debug.LogError($"[LABC6] No sprites for clip: {sheetPath}");
            return null;
        }

        var clip = new AnimationClip();
        clip.name = System.IO.Path.GetFileNameWithoutExtension(clipPath);
        clip.frameRate = fps;

        var settings = AnimationUtility.GetAnimationClipSettings(clip);
        settings.loopTime = loop;
        AnimationUtility.SetAnimationClipSettings(clip, settings);

        // Sprite swap keyframes
        EditorCurveBinding binding = new EditorCurveBinding();
        binding.type = typeof(SpriteRenderer);
        binding.path = "";
        binding.propertyName = "m_Sprite";

        ObjectReferenceKeyframe[] keyframes = new ObjectReferenceKeyframe[sprites.Length];
        for (int i = 0; i < sprites.Length; i++)
        {
            keyframes[i] = new ObjectReferenceKeyframe();
            keyframes[i].time = i / fps;
            keyframes[i].value = sprites[i];
        }

        AnimationUtility.SetObjectReferenceCurve(clip, binding, keyframes);

        AssetDatabase.CreateAsset(clip, clipPath);
        Debug.Log($"[LABC6] Sprite clip created: {clipPath} ({sprites.Length} frames)");
        return clip;
    }

    private AnimationClip MakeIdleClip(string path)
    {
        return MakeSpriteClip(path, SPRITES + "/Characters/Anim_Idle.png", 4f, true);
    }

    private AnimationClip MakeRunClip(string path)
    {
        return MakeSpriteClip(path, SPRITES + "/Characters/Anim_Run.png", 10f, true);
    }

    private AnimationClip MakeAttackClip(string path)
    {
        return MakeSpriteClip(path, SPRITES + "/Characters/Anim_Attack.png", 10f, false);
    }

    private AnimationClip MakeBobClip(string path)
    {
        // Fallback for Lab 6 (simple position bob)
        var clip = new AnimationClip { name = "Bob" };
        var s = AnimationUtility.GetAnimationClipSettings(clip);
        s.loopTime = true;
        AnimationUtility.SetAnimationClipSettings(clip, s);
        clip.SetCurve("", typeof(Transform), "localPosition.y",
            new AnimationCurve(new Keyframe(0,0), new Keyframe(0.5f,0.3f), new Keyframe(1,0)));
        AssetDatabase.CreateAsset(clip, path);
        return clip;
    }

    private AnimatorController GetOrMakeController(string path,
        AnimationClip idle, AnimationClip run, AnimationClip attack)
    {
        var existing = AssetDatabase.LoadAssetAtPath<AnimatorController>(path);
        if (existing != null) return existing;

        var ctrl = AnimatorController.CreateAnimatorControllerAtPath(path);
        ctrl.AddParameter("Speed", AnimatorControllerParameterType.Float);
        ctrl.AddParameter("Attack", AnimatorControllerParameterType.Trigger);

        var sm = ctrl.layers[0].stateMachine;
        var si = sm.AddState("Idle", new Vector3(200, 0, 0)); si.motion = idle;
        var sr = sm.AddState("Run", new Vector3(200, 80, 0)); sr.motion = run;
        var sa = sm.AddState("Attack", new Vector3(420, 40, 0)); sa.motion = attack;
        sm.defaultState = si;

        var t1 = si.AddTransition(sr); t1.AddCondition(AnimatorConditionMode.Greater, 0.1f, "Speed");
        t1.hasExitTime = false; t1.duration = 0.1f;
        var t2 = sr.AddTransition(si); t2.AddCondition(AnimatorConditionMode.Less, 0.1f, "Speed");
        t2.hasExitTime = false; t2.duration = 0.1f;
        var t3 = sm.AddAnyStateTransition(sa); t3.AddCondition(AnimatorConditionMode.If, 0, "Attack");
        t3.hasExitTime = false; t3.duration = 0.05f;
        var t4 = sa.AddTransition(si); t4.hasExitTime = true; t4.exitTime = 0.9f; t4.duration = 0.1f;

        EditorUtility.SetDirty(ctrl);
        return ctrl;
    }

    // ==================== LAB BUILDERS ====================

    private void BuildLab1()
    {
        NewScene("Lab1_Sprite_Basic");

        var root = new GameObject("Lab1_Root");

        // Background - Sorting Layer: Background, Order: 0
        var bg = MakeSprite(root, "Background_Sprite",
            S(SPRITES + "/Backgrounds/Background_Gradient.png"),
            Vector3.zero, new Vector3(12, 8, 1));
        SetSort(bg, "Background", 0);
        bg.GetComponent<SpriteRenderer>().color = new Color(0.5f, 0.5f, 0.7f);

        // Player - Sorting Layer: Player, Order: 0
        var player = MakeSprite(root, "Player_Sprite (Circle)",
            S(SPRITES + "/Placeholders/Placeholder_Circle.png"),
            Vector3.zero, new Vector3(2, 2, 1));
        SetSort(player, "Player", 0);

        // Player2 - Sorting Layer: Player, Order: 1
        var player2 = MakeSprite(root, "Player_Sprite_Order1 (Square)",
            S(SPRITES + "/Placeholders/Placeholder_Square.png"),
            new Vector3(-0.5f, -0.5f, 0), new Vector3(1.5f, 1.5f, 1));
        SetSort(player2, "Player", 1);
        player2.GetComponent<SpriteRenderer>().color = new Color(1f, 0.5f, 0.5f, 0.9f);

        // FX - Sorting Layer: FX, Order: 0
        var fx = MakeSprite(root, "FX_Sprite (Triangle)",
            S(SPRITES + "/Placeholders/Placeholder_Triangle.png"),
            new Vector3(0.5f, 0.5f, 0), new Vector3(1.5f, 1.5f, 1));
        SetSort(fx, "FX", 0);
        fx.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 0.3f, 0.8f);

        // Script
        var demo = root.AddComponent<Lab1_SpriteBasicDemo>();
        demo.backgroundRenderer = bg.GetComponent<SpriteRenderer>();
        demo.playerRenderer = player.GetComponent<SpriteRenderer>();
        demo.fxRenderer = fx.GetComponent<SpriteRenderer>();

        SavePrefab(root, PREFABS + "/Lab1/Lab1_Root.prefab");
        Save("Lab1_Sprite_Basic");
    }

    private void BuildLab2()
    {
        NewScene("Lab2_PPU_Demo");

        var root = new GameObject("Lab2_Root");

        var s100 = MakeSprite(root, "Sprite_PPU100",
            S(SPRITES + "/Placeholders/PPU_Test_100.png"),
            new Vector3(-3, 0, 0), Vector3.one);

        var s50 = MakeSprite(root, "Sprite_PPU50 (2x larger)",
            S(SPRITES + "/Placeholders/PPU_Test_50.png"),
            new Vector3(3, 0, 0), Vector3.one);

        MakeText(root, "Label1", "PPU = 100", new Vector3(-3, -2.5f, 0));
        MakeText(root, "Label2", "PPU = 50 (2x larger)", new Vector3(3, -3.5f, 0));

        var refObj = MakeSprite(root, "SpriteSheet_Ref",
            S(SPRITES + "/Characters/Character_Single.png"),
            new Vector3(0, 3.5f, 0), new Vector3(2, 2, 1));
        MakeText(root, "LabelRef", "Sprite (2D and UI)", new Vector3(0, 2.5f, 0));

        var demo = root.AddComponent<Lab2_PPUDemo>();
        demo.spritePPU100 = s100.GetComponent<SpriteRenderer>();
        demo.spritePPU50 = s50.GetComponent<SpriteRenderer>();
        demo.spriteSheetRef = refObj.GetComponent<SpriteRenderer>();

        SavePrefab(root, PREFABS + "/Lab2/Lab2_Root.prefab");
        Save("Lab2_PPU_Demo");
    }

    private void BuildLab3()
    {
        NewScene("Lab3_Manual_Slice");

        var root = new GameObject("Lab3_Root");
        MakeText(root, "Title", "Manual Slicing: 6 frames", new Vector3(0, 3.5f, 0));

        Sprite[] frames = SMulti(SPRITES + "/Characters/Character_SpriteSheet.png");
        var renderers = new List<SpriteRenderer>();
        for (int i = 0; i < frames.Length; i++)
        {
            float x = (i - (frames.Length - 1) / 2f) * 1.8f;
            var obj = MakeSprite(root, $"Frame_{i}_{frames[i].name}", frames[i],
                new Vector3(x, 0, 0), new Vector3(2, 2, 1));
            renderers.Add(obj.GetComponent<SpriteRenderer>());
            MakeText(root, $"Label_{i}", frames[i].name, new Vector3(x, -1.8f, 0), 18, Color.yellow);
        }

        var demo = root.AddComponent<Lab3_ManualSliceDemo>();
        demo.slicedSprites = renderers.ToArray();

        SavePrefab(root, PREFABS + "/Lab3/Lab3_Root.prefab");
        Save("Lab3_Manual_Slice");
    }

    private void BuildLab4()
    {
        NewScene("Lab4_Auto_Grid_Slice");

        var root = new GameObject("Lab4_Root");
        Sprite[] frames = SMulti(SPRITES + "/Characters/Character_SpriteSheet.png");

        MakeText(root, "AutoTitle", "Automatic Slicing", new Vector3(0, 3.5f, 0), 30, Color.cyan);
        MakeText(root, "GridTitle", "Grid Slicing", new Vector3(0, 0f, 0), 30, Color.green);

        var autoR = new List<SpriteRenderer>();
        for (int i = 0; i < Mathf.Min(3, frames.Length); i++)
        {
            var obj = MakeSprite(root, $"Auto_{i}", frames[i],
                new Vector3(-2 + i * 2, 2, 0), new Vector3(2, 2, 1));
            autoR.Add(obj.GetComponent<SpriteRenderer>());
        }

        var gridR = new List<SpriteRenderer>();
        for (int i = 3; i < Mathf.Min(6, frames.Length); i++)
        {
            var obj = MakeSprite(root, $"Grid_{i-3}", frames[i],
                new Vector3(-2 + (i-3) * 2, -1.5f, 0), new Vector3(2, 2, 1));
            gridR.Add(obj.GetComponent<SpriteRenderer>());
        }

        var demo = root.AddComponent<Lab4_AutoSliceOutlineDemo>();
        demo.autoSlicedSprites = autoR.ToArray();
        demo.gridSlicedSprites = gridR.ToArray();

        SavePrefab(root, PREFABS + "/Lab4/Lab4_Root.prefab");
        Save("Lab4_Auto_Grid_Slice");
    }

    private void BuildLab5()
    {
        NewScene("Lab5_Transparency_Sort");

        var root = new GameObject("Lab5_Root");
        string[] names = { "Red", "Green", "Blue", "Yellow", "Magenta" };
        var list = new List<SpriteRenderer>();

        for (int i = 0; i < 5; i++)
        {
            var obj = MakeSprite(root, $"Sprite_{names[i]}",
                S(SPRITES + $"/Placeholders/TransSort_{i}.png"),
                new Vector3((i-2)*0.8f, (i-2)*0.3f, (i-2)*0.5f),
                new Vector3(3, 3, 1));
            list.Add(obj.GetComponent<SpriteRenderer>());
        }

        var demo = root.AddComponent<Lab5_TransparencySortDemo>();
        demo.sprites = list.ToArray();
        demo.mainCamera = Camera.main;

        SavePrefab(root, PREFABS + "/Lab5/Lab5_Root.prefab");
        Save("Lab5_Transparency_Sort");
    }

    private void BuildLab6()
    {
        var bobClip = GetOrMakeClip(CLIPS + "/Lab6_Bob.anim", () => MakeBobClip(CLIPS + "/Lab6_Bob.anim"));

        string cp = CTRLS + "/Lab6_Ctrl.controller";
        var ctrl = AssetDatabase.LoadAssetAtPath<AnimatorController>(cp);
        if (ctrl == null)
        {
            ctrl = AnimatorController.CreateAnimatorControllerAtPath(cp);
            var sm = ctrl.layers[0].stateMachine;
            var st = sm.AddState("Idle"); st.motion = bobClip; sm.defaultState = st;
            EditorUtility.SetDirty(ctrl);
        }

        NewScene("Lab6_Animation_Clip");

        MakeBG();
        var player = MakeSprite(null, "Player",
            S(SPRITES + "/Characters/Character_Single.png"),
            Vector3.zero, new Vector3(3, 3, 1));
        SetSort(player, "Player", 0);
        var anim = player.AddComponent<Animator>();
        anim.runtimeAnimatorController = ctrl;
        player.AddComponent<Lab6_AnimationClipDemo>();

        SavePrefab(player, PREFABS + "/Lab6/Lab6_Player.prefab");
        Save("Lab6_Animation_Clip");
    }

    private void BuildLab7()
    {
        var idle = GetOrMakeClip(CLIPS + "/Lab7_Idle.anim", () => MakeIdleClip(CLIPS + "/Lab7_Idle.anim"));
        var run = GetOrMakeClip(CLIPS + "/Lab7_Run.anim", () => MakeRunClip(CLIPS + "/Lab7_Run.anim"));
        var atk = GetOrMakeClip(CLIPS + "/Lab7_Attack.anim", () => MakeAttackClip(CLIPS + "/Lab7_Attack.anim"));
        var ctrl = GetOrMakeController(CTRLS + "/Lab7_Ctrl.controller", idle, run, atk);

        NewScene("Lab7_Animator_Controller");

        MakeBG();
        var player = MakeSprite(null, "Player",
            S(SPRITES + "/Characters/Character_Single.png"),
            Vector3.zero, new Vector3(3, 3, 1));
        SetSort(player, "Player", 0);
        player.AddComponent<Animator>().runtimeAnimatorController = ctrl;
        player.AddComponent<Lab7_AnimatorControllerDemo>();

        SavePrefab(player, PREFABS + "/Lab7/Lab7_Player.prefab");
        Save("Lab7_Animator_Controller");
    }

    private void BuildLab8()
    {
        var idle = GetOrMakeClip(CLIPS + "/Lab7_Idle.anim", () => MakeIdleClip(CLIPS + "/Lab8_Idle.anim"));
        var run = GetOrMakeClip(CLIPS + "/Lab7_Run.anim", () => MakeRunClip(CLIPS + "/Lab8_Run.anim"));
        var atk = GetOrMakeClip(CLIPS + "/Lab7_Attack.anim", () => MakeAttackClip(CLIPS + "/Lab8_Attack.anim"));
        var ctrl = GetOrMakeController(CTRLS + "/Lab8_Ctrl.controller", idle, run, atk);

        NewScene("Lab8_Animator_API");

        MakeBG();
        var player = MakeSprite(null, "Player",
            S(SPRITES + "/Characters/Character_Single.png"),
            Vector3.zero, new Vector3(3, 3, 1));
        SetSort(player, "Player", 0);
        player.AddComponent<Animator>().runtimeAnimatorController = ctrl;
        player.AddComponent<Lab8_AnimatorAPIDemo>();

        SavePrefab(player, PREFABS + "/Lab8/Lab8_Player.prefab");
        Save("Lab8_Animator_API");
    }

    private void BuildMiniProject()
    {
        var idle = GetOrMakeClip(CLIPS + "/Lab7_Idle.anim", () => MakeIdleClip(CLIPS + "/MP_Idle.anim"));
        var run = GetOrMakeClip(CLIPS + "/Lab7_Run.anim", () => MakeRunClip(CLIPS + "/MP_Run.anim"));
        var atk = GetOrMakeClip(CLIPS + "/Lab7_Attack.anim", () => MakeAttackClip(CLIPS + "/MP_Attack.anim"));
        var ctrl = GetOrMakeController(CTRLS + "/MP_Ctrl.controller", idle, run, atk);

        NewScene("MiniProject_2D_Showcase");

        // ===== BACKGROUND (Sorting Layer: Background, Order: 0) =====
        var bg = MakeSprite(null, "Background",
            S(SPRITES + "/Backgrounds/Background_Gradient.png"),
            new Vector3(0, 0, 1), new Vector3(15, 10, 1));
        SetSort(bg, "Background", 0);

        // ===== GROUND (Sorting Layer: Background, Order: 1) =====
        var ground = MakeSprite(null, "Ground",
            S(SPRITES + "/Placeholders/Placeholder_Square.png"),
            new Vector3(0, -3.5f, 0), new Vector3(20, 1.5f, 1));
        SetSort(ground, "Background", 1);
        ground.GetComponent<SpriteRenderer>().color = new Color(0.2f, 0.5f, 0.2f);

        // ===== PLATFORMS (Sorting Layer: Background, Order: 2) =====
        var square = S(SPRITES + "/Placeholders/Placeholder_Square.png");
        var plat1 = MakeSprite(null, "Platform_Left", square,
            new Vector3(-4, -1.5f, 0), new Vector3(3, 0.4f, 1));
        SetSort(plat1, "Background", 2);
        plat1.GetComponent<SpriteRenderer>().color = new Color(0.35f, 0.55f, 0.35f);

        var plat2 = MakeSprite(null, "Platform_Right", square,
            new Vector3(4, -0.5f, 0), new Vector3(3, 0.4f, 1));
        SetSort(plat2, "Background", 2);
        plat2.GetComponent<SpriteRenderer>().color = new Color(0.35f, 0.55f, 0.35f);

        // ===== PLAYER (Sorting Layer: Player, Order: 0) =====
        // Vị trí Y = -2.5 để đứng trên mặt đất (ground top = -3.5 + 0.75 = -2.75)
        var player = MakeSprite(null, "Player",
            S(SPRITES + "/Characters/Character_Single.png"),
            new Vector3(0, -2.5f, 0), new Vector3(2, 2, 1));
        SetSort(player, "Player", 0);
        player.AddComponent<Animator>().runtimeAnimatorController = ctrl;

        // ===== ATTACK FX (child of Player, Sorting Layer: FX, Order: 1) =====
        var fx = MakeSprite(player, "AttackFX",
            S(SPRITES + "/FX/FX_Star.png"),
            new Vector3(0.5f, 0.1f, 0), new Vector3(1.2f, 1.2f, 1));
        SetSort(fx, "FX", 1);
        fx.SetActive(false);

        // ===== CONTROLLER SCRIPT =====
        // Animation do Animator Controller xử lý (sprite-swap clips)
        // KHÔNG dùng manual sprite cycling nữa
        var charCtrl = player.AddComponent<MiniProject_CharacterController>();
        charCtrl.attackFXObject = fx;

        // ===== DECORATIONS (Sorting Layer: Background, Order: 3) =====
        var circle = S(SPRITES + "/Placeholders/Placeholder_Circle.png");
        var triangle = S(SPRITES + "/Placeholders/Placeholder_Triangle.png");

        // Trees/bushes
        for (int i = 0; i < 4; i++)
        {
            var d = MakeSprite(null, $"Bush_{i}", circle,
                new Vector3(-6 + i * 4, -2.8f, 0), Vector3.one * (0.8f + i * 0.2f));
            SetSort(d, "Background", 3);
            d.GetComponent<SpriteRenderer>().color = new Color(0.15f + i * 0.1f, 0.5f + i * 0.05f, 0.15f, 0.7f);
        }

        // Stars in the sky
        for (int i = 0; i < 5; i++)
        {
            var star = MakeSprite(null, $"Star_{i}",
                S(SPRITES + "/FX/FX_Star.png"),
                new Vector3(-5 + i * 2.5f, 2.5f + (i % 2) * 1f, 0),
                Vector3.one * (0.3f + (i % 3) * 0.1f));
            SetSort(star, "Background", 4);
            star.GetComponent<SpriteRenderer>().color = new Color(1f, 1f, 0.8f, 0.4f + i * 0.1f);
        }

        // ===== TITLE =====
        MakeText(null, "Title", "Mini Project: 2D Character Showcase",
            new Vector3(0, 4.2f, 0), 40, Color.white);
        MakeText(null, "Subtitle", "Arrow Keys: Move | Space: Attack",
            new Vector3(0, 3.6f, 0), 25, Color.yellow);

        SavePrefab(player, PREFABS + "/MiniProject/MP_Player.prefab");
        Save("MiniProject_2D_Showcase");
    }

    // ==================== BUILDING BLOCKS ====================

    private GameObject MakeSprite(GameObject parent, string name, Sprite spr, Vector3 pos, Vector3 scale)
    {
        var go = new GameObject(name);
        if (parent != null) go.transform.SetParent(parent.transform);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = spr;
        go.transform.localPosition = pos;
        go.transform.localScale = scale;
        return go;
    }

    private void SetSort(GameObject go, string layer, int order)
    {
        var sr = go.GetComponent<SpriteRenderer>();
        if (sr != null) { sr.sortingLayerName = layer; sr.sortingOrder = order; }
    }

    private GameObject MakeText(GameObject parent, string name, string text, Vector3 pos,
        int fontSize = 30, Color? color = null)
    {
        var go = new GameObject(name);
        if (parent != null) go.transform.SetParent(parent.transform);
        var tm = go.AddComponent<TextMesh>();
        tm.text = text;
        tm.fontSize = fontSize;
        tm.characterSize = 0.12f;
        tm.anchor = TextAnchor.MiddleCenter;
        tm.color = color ?? Color.white;
        go.transform.localPosition = pos;
        return go;
    }

    private void MakeBG()
    {
        var bg = MakeSprite(null, "Background",
            S(SPRITES + "/Backgrounds/Background_Gradient.png"),
            Vector3.zero, new Vector3(12, 8, 1));
        SetSort(bg, "Background", 0);
    }
}
