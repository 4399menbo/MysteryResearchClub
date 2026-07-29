using UnityEngine;
using UnityEditor;
using System.Linq;
using System.Collections.Generic;

[CustomEditor(typeof(ItemDatabase))]
public class ItemDatabaseEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        GUILayout.Space(10);

        if (GUILayout.Button("重新匯入物品"))
        {
            ImportItems((ItemDatabase)target);
        }
    }

    private void ImportItems(ItemDatabase database)
    {
        string[] guids = AssetDatabase.FindAssets("t:ItemData");

        database.items = guids
            .Select(guid => AssetDatabase.LoadAssetAtPath<ItemData>(
                AssetDatabase.GUIDToAssetPath(guid)))
            .OrderBy(item => item.key)
            .ToArray();

        HashSet<string> keys = new HashSet<string>();

        foreach (ItemData item in database.items)
        {
            if (string.IsNullOrWhiteSpace(item.key))
            {
                Debug.LogError($"{item.name} 沒有設定 Key");
                continue;
            }

            if (!keys.Add(item.key))
            {
                Debug.LogError($"{item.name}重複 Key：{item.key}");
            }
        }

        EditorUtility.SetDirty(database);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log($"匯入完成，共 {database.items.Length} 個物品");
    }
}