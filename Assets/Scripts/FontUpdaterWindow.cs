using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public class FontUpdaterWindow : EditorWindow
{
    private TMP_FontAsset _targetFont;
    private bool _includePrefabs = true;

    [MenuItem("Tools/TMP Font Updater")]
    public static void ShowWindow()
    {
        GetWindow<FontUpdaterWindow>("TMP Font Updater");
    }

    private void OnGUI()
    {
        GUILayout.Label("TextMeshPro Toplu Font Güncelleyici", EditorStyles.boldLabel);
        EditorGUILayout.Space(6);

        _targetFont = (TMP_FontAsset)EditorGUILayout.ObjectField(
            "Yeni Font Asset", _targetFont, typeof(TMP_FontAsset), false);

        _includePrefabs = EditorGUILayout.Toggle("Prefabları da Güncelle", _includePrefabs);

        EditorGUILayout.Space(10);

        using (new EditorGUI.DisabledScope(_targetFont == null))
        {
            if (GUILayout.Button("Sahnedeki Fontları Güncelle", GUILayout.Height(30)))
            {
                UpdateSceneFonts();
            }

            if (_includePrefabs && GUILayout.Button("Projedeki Prefab Fontlarını Güncelle", GUILayout.Height(30)))
            {
                UpdatePrefabFonts();
            }
        }
    }

    private void UpdateSceneFonts()
    {
        // Inactive (kapalı) panellerdeki TMP_Text bileşenlerini de bulur
        TMP_Text[] sceneTexts = Object.FindObjectsByType<TMP_Text>(
            FindObjectsInactive.Include, FindObjectsSortMode.None);

        int updatedCount = 0;

        foreach (TMP_Text tmp in sceneTexts)
        {
            if (tmp.font == _targetFont) continue;

            Undo.RecordObject(tmp, "Update TMP Font");
            tmp.font = _targetFont;
            EditorUtility.SetDirty(tmp);
            updatedCount++;
        }

        if (updatedCount > 0)
            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());

        Debug.Log($"[FontUpdater] Sahnede {updatedCount} adet TMP_Text güncellendi.");
    }

    private void UpdatePrefabFonts()
    {
        string[] prefabGuids = AssetDatabase.FindAssets("t:Prefab", new[] { "Assets" });
        int updatedPrefabs = 0;

        foreach (string guid in prefabGuids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            GameObject prefabRoot = PrefabUtility.LoadPrefabContents(path);

            TMP_Text[] texts = prefabRoot.GetComponentsInChildren<TMP_Text>(true);
            bool modified = false;

            foreach (TMP_Text tmp in texts)
            {
                if (tmp.font == _targetFont) continue;

                tmp.font = _targetFont;
                modified = true;
            }

            if (modified)
            {
                PrefabUtility.SaveAsPrefabAsset(prefabRoot, path);
                updatedPrefabs++;
            }

            PrefabUtility.UnloadPrefabContents(prefabRoot);
        }

        AssetDatabase.SaveAssets();
        Debug.Log($"[FontUpdater] {updatedPrefabs} adet Prefab güncellendi.");
    }
}