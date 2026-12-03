#if UNITY_EDITOR
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

// Runs automatically when this package is imported into another copy of the project.
// Unity packages can't carry project settings, so this adds the things the game needs:
// the "Basket" tag (food only counts when it hits it) and the scenes in the right build order.
// Safe to leave in: it only adds what's missing and does nothing if everything is already set.
[InitializeOnLoad]
public static class ProjectSetupOnImport
{
    private static readonly string[] SceneOrder =
    {
        "Assets/Maddie_Work/Scenes/MainMenu.unity",
        "Assets/Maddie_Work/Scenes/CatchScene.unity",
        "Assets/Maddie_Work/Scenes/SandwichScene.unity",
        "Assets/Maddie_Work/Scenes/ResultsScene.unity",
    };

    static ProjectSetupOnImport()
    {
        EditorApplication.delayCall += Setup;
    }

    private static void Setup()
    {
        AddTag("Basket");
        AddScenes();
    }

    private static void AddTag(string tag)
    {
        var assets = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset");
        if (assets == null || assets.Length == 0) return;

        var tagManager = new SerializedObject(assets[0]);
        var tags = tagManager.FindProperty("tags");
        for (int i = 0; i < tags.arraySize; i++)
        {
            if (tags.GetArrayElementAtIndex(i).stringValue == tag) return;
        }
        tags.InsertArrayElementAtIndex(tags.arraySize);
        tags.GetArrayElementAtIndex(tags.arraySize - 1).stringValue = tag;
        tagManager.ApplyModifiedProperties();
        Debug.Log("Snack game setup: added the '" + tag + "' tag.");
    }

    private static void AddScenes()
    {
        var current = EditorBuildSettings.scenes.ToList();
        var ours = new List<EditorBuildSettingsScene>();
        bool changed = false;

        foreach (string path in SceneOrder)
        {
            if (AssetDatabase.LoadAssetAtPath<SceneAsset>(path) == null) return; // package not fully imported yet
            var existing = current.FirstOrDefault(s => s.path == path);
            if (existing == null || !existing.enabled) changed = true;
            ours.Add(new EditorBuildSettingsScene(path, true));
        }

        // Our four scenes first, in game order, then anything else the project already had
        var others = current.Where(s => !SceneOrder.Contains(s.path)).ToList();
        for (int i = 0; i < SceneOrder.Length && !changed; i++)
        {
            if (i >= current.Count || current[i].path != SceneOrder[i]) changed = true;
        }
        if (!changed) return;

        EditorBuildSettings.scenes = ours.Concat(others).ToArray();
        Debug.Log("Snack game setup: put MainMenu, CatchScene, SandwichScene and ResultsScene in the build list.");
    }
}
#endif
