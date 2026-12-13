#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Fusion;
using System.IO;

public static class PulsePlaySetup
{
    private const string Root = "Assets/PulsePlay";
    private const string Prefabs = Root + "/Prefabs";
    private const string Scenes = Root + "/Scenes";

    [MenuItem("PulsePlay/Create Starter Scene & Prefabs")]
    public static void CreateStarter()
    {
        EnsureFolder(Root);
        EnsureFolder(Prefabs);
        EnsureFolder(Scenes);

        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        var ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
        ground.name = "Sandbox Ground";
        ground.transform.position = new Vector3(0, -0.5f, 0);
        ground.transform.localScale = new Vector3(36, 1, 36);
        ground.GetComponent<Renderer>().sharedMaterial = MakeMaterial(new Color(0.22f, 0.34f, 0.38f));

        var light = new GameObject("Sun");
        var sun = light.AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.intensity = 1.2f;
        light.transform.rotation = Quaternion.Euler(50, -30, 0);

        var camObj = new GameObject("Main Camera");
        camObj.tag = "MainCamera";
        camObj.AddComponent<Camera>();
        camObj.AddComponent<AudioListener>();

        var launcherObj = new GameObject("PulsePlay Launcher");
        var launcher = launcherObj.AddComponent<PulsePlayLauncher>();

        var player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        player.name = "PlayerNetworkPrefab";
        player.transform.position = new Vector3(0, 1, 0);
        Object.DestroyImmediate(player.GetComponent<CapsuleCollider>());
        player.AddComponent<CharacterController>();
        player.AddComponent<NetworkObject>();
        player.AddComponent<NetworkTransform>();
        var pivot = new GameObject("CameraPivot");
        pivot.transform.SetParent(player.transform, false);
        pivot.transform.localPosition = new Vector3(0, 1.4f, 0);
        var playerScript = player.AddComponent<PulsePlayPlayer>();
        var so = new SerializedObject(playerScript);
        so.FindProperty("cameraPivot").objectReferenceValue = pivot.transform;
        so.ApplyModifiedProperties();
        player.GetComponent<Renderer>().sharedMaterial = MakeMaterial(new Color(0.2f, 0.75f, 0.95f));
        string playerPath = Prefabs + "/PlayerNetworkPrefab.prefab";
        var playerPrefab = PrefabUtility.SaveAsPrefabAsset(player, playerPath);
        Object.DestroyImmediate(player);

        var block = GameObject.CreatePrimitive(PrimitiveType.Cube);
        block.name = "BuildBlockNetworkPrefab";
        block.transform.localScale = Vector3.one;
        block.AddComponent<NetworkObject>();
        block.AddComponent<NetworkTransform>();
        block.AddComponent<PulsePlayBlock>();
        block.GetComponent<Renderer>().sharedMaterial = MakeMaterial(new Color(0.95f, 0.62f, 0.2f));
        string blockPath = Prefabs + "/BuildBlockNetworkPrefab.prefab";
        var blockPrefab = PrefabUtility.SaveAsPrefabAsset(block, blockPath);
        Object.DestroyImmediate(block);

        var canvasObj = new GameObject("Mobile UI", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = canvasObj.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasObj.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080, 1920);

        var status = CreateText(canvasObj.transform, "Status", "PulsePlay — Not connected", new Vector2(0, 1), new Vector2(0, 1), new Vector2(16, -16), new Vector2(700, 70));
        var join = CreateButton(canvasObj.transform, "Join", "JOIN ONLINE", new Vector2(1, 1), new Vector2(1, 1), new Vector2(-150, -70), new Vector2(240, 90));
        var jump = CreateButton(canvasObj.transform, "Jump", "JUMP", new Vector2(1, 0), new Vector2(1, 0), new Vector2(-130, 150), new Vector2(190, 90));
        var place = CreateButton(canvasObj.transform, "Place", "PLACE", new Vector2(1, 0), new Vector2(1, 0), new Vector2(-340, 150), new Vector2(190, 90));
        var remove = CreateButton(canvasObj.transform, "Remove", "REMOVE", new Vector2(1, 0), new Vector2(1, 0), new Vector2(-340, 50), new Vector2(190, 80));

        var ui = canvasObj.AddComponent<PulsePlayMobileUI>();
        var uiSO = new SerializedObject(ui);
        uiSO.FindProperty("launcher").objectReferenceValue = launcher;
        uiSO.FindProperty("statusText").objectReferenceValue = status;
        uiSO.ApplyModifiedProperties();

        join.onClick.AddListener(launcher.JoinSandbox);
        jump.onClick.AddListener(() => { var p = Object.FindObjectOfType<PulsePlayPlayer>(); if (p) p.QueueJump(); });
        place.onClick.AddListener(() => { var p = Object.FindObjectOfType<PulsePlayPlayer>(); if (p) p.QueuePlace(); });
        remove.onClick.AddListener(() => { var p = Object.FindObjectOfType<PulsePlayPlayer>(); if (p) p.QueueRemove(); });

        var eventSystem = new GameObject("EventSystem");
        eventSystem.AddComponent<UnityEngine.EventSystems.EventSystem>();
        eventSystem.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();

        EditorSceneManager.SaveScene(scene, Scenes + "/PulsePlay.unity");
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Selection.activeObject = launcherObj;

        EditorUtility.DisplayDialog("PulsePlay", "Starter scene and prefabs created. Assign the prefabs and Photon App ID on the PulsePlayLauncher component, then register both prefabs in Fusion NetworkProjectConfig.", "OK");
    }

    private static void EnsureFolder(string path)
    {
        if (!AssetDatabase.IsValidFolder(path))
        {
            string parent = Path.GetDirectoryName(path).Replace("\\", "/");
            string name = Path.GetFileName(path);
            if (!AssetDatabase.IsValidFolder(parent)) EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, name);
        }
    }

    private static Material MakeMaterial(Color color)
    {
        var mat = new Material(Shader.Find("Standard"));
        mat.color = color;
        return mat;
    }

    private static Text CreateText(Transform parent, string name, string value, Vector2 anchorMin, Vector2 anchorMax, Vector2 pos, Vector2 size)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Text));
        go.transform.SetParent(parent, false);
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = anchorMin; rt.anchorMax = anchorMax; rt.anchoredPosition = pos; rt.sizeDelta = size;
        var text = go.GetComponent<Text>();
        text.text = value; text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        text.fontSize = 28; text.color = Color.white; text.alignment = TextAnchor.MiddleLeft;
        return text;
    }

    private static Button CreateButton(Transform parent, string name, string label, Vector2 anchorMin, Vector2 anchorMax, Vector2 pos, Vector2 size)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
        go.transform.SetParent(parent, false);
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = anchorMin; rt.anchorMax = anchorMax; rt.anchoredPosition = pos; rt.sizeDelta = size;
        go.GetComponent<Image>().color = new Color(0.08f, 0.42f, 0.58f, 0.92f);
        var txt = CreateText(go.transform, "Label", label, Vector2.zero, Vector2.one, Vector2.zero, size);
        txt.alignment = TextAnchor.MiddleCenter; txt.fontSize = 24;
        return go.GetComponent<Button>();
    }
}
#endif
