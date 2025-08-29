using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEditor.AddressableAssets.Settings;
using UnityEditor.AddressableAssets.Settings.GroupSchemas;

public class AddressableTools
{
    private const string tilePath = "Assets/Arts/RVT/Mesh";
    
    private const string splatPath = "Assets/Arts/RVT/Texture/Splat";
    
    private static AddressableAssetSettings Settings => AddressableAssetSettingsDefaultObject.Settings;
    
    /// <summary>
    /// 通过名字获取group
    /// </summary>
    /// <param name="name"></param>
    /// <param name="readOnly"></param>
    /// <param name="packingMode"></param>
    /// <returns></returns>
    public static AddressableAssetGroup GetGroupByName(string name, bool readOnly = false,
        BundledAssetGroupSchema.BundlePackingMode packingMode =
            BundledAssetGroupSchema.BundlePackingMode.PackTogether)
    {
        var group = Settings.FindGroup(name);
        if (group == null)
        {
            group = Settings.CreateGroup(name, false, readOnly, false, null
                , typeof(BundledAssetGroupSchema));
            SetAddressableGroup(group);
            var schema = group.GetSchema<BundledAssetGroupSchema>();
            schema.BundleMode = packingMode;
            schema.Timeout = 10;
            schema.RetryCount = 10;
            schema.UseUnityWebRequestForLocalBundles = true;
            schema.Compression = BundledAssetGroupSchema.BundleCompressionMode.LZ4;
            schema.UseAssetBundleCrc = false;
            schema.UseAssetBundleCrcForCachedBundles = false;
            schema.AssetBundledCacheClearBehavior =
                BundledAssetGroupSchema.CacheClearBehavior.ClearWhenWhenNewVersionLoaded;
        }

        return group;
    }
    
    public static void SetAddressableGroup(AddressableAssetGroup group, bool isRemote = true)
    {
        for (int i = 0; i < group.Schemas.Count; i++)
        {
            var schema = group.Schemas[i];
            if (schema is ContentUpdateGroupSchema)
            {
                (schema as ContentUpdateGroupSchema).StaticContent = false;
            }
            else if (schema is BundledAssetGroupSchema)
            {
                var bundledAssetGroupSchema = schema as BundledAssetGroupSchema;
                if (isRemote)
                {
                    bundledAssetGroupSchema.BuildPath.SetVariableByName(group.Settings, "Remote.BuildPath");
                    bundledAssetGroupSchema.LoadPath.SetVariableByName(group.Settings, "Remote.LoadPath");
                }
                else
                {
                    bundledAssetGroupSchema.BuildPath.SetVariableByName(group.Settings, "Local.BuildPath");
                    bundledAssetGroupSchema.LoadPath.SetVariableByName(group.Settings, "Local.LoadPath");
                }
            }
        }
    }
    
    
    /// <summary>
    /// tiles注册
    /// </summary>
    [MenuItem("Tools/AddressablesTools/Register Tiles")]
    public static void RegisterMap()
    {
        var group = GetGroupByName("Tiles", false, BundledAssetGroupSchema.BundlePackingMode.PackSeparately);

        var entryList = group.entries.ToList();
        foreach (var entry in entryList)
        {
            group.RemoveAssetEntry(entry, false);
        }

        var guids = AssetDatabase.FindAssets("t:GameObject", new[] { tilePath });
        var entriesAdded = new List<AddressableAssetEntry>();

        for (int i = 0; i < guids.Length; i++)
        {
            var path = AssetDatabase.GUIDToAssetPath(guids[i]);
            var entry = Settings.CreateOrMoveEntry(guids[i], group);
            entry.SetLabel("Tiles", true, true);

            path = path.Replace(Path.GetFileName(path), "");
            var prefix = path.Replace(tilePath + "/", "");

            // if (!string.IsNullOrEmpty(prefix))
            //     prefix += "/";

            entry.address = $"{prefix}{Path.GetFileNameWithoutExtension(AssetDatabase.GUIDToAssetPath(guids[i]))}";
            entriesAdded.Add(entry);
        }

        Settings.SetDirty(AddressableAssetSettings.ModificationEvent.EntryAdded, entriesAdded, true);
        AssetDatabase.SaveAssets();
    }
    
    /// <summary>
    /// Splat注册
    /// </summary>
    [MenuItem("Tools/AddressablesTools/Register Splats")]
    public static void RegisterSplat()
    {
        var group = GetGroupByName("Splats", false, BundledAssetGroupSchema.BundlePackingMode.PackSeparately);

        var entryList = group.entries.ToList();
        foreach (var entry in entryList)
        {
            group.RemoveAssetEntry(entry, false);
        }

        var guids = AssetDatabase.FindAssets("t:Texture", new[] { splatPath });
        var entriesAdded = new List<AddressableAssetEntry>();

        for (int i = 0; i < guids.Length; i++)
        {
            var path = AssetDatabase.GUIDToAssetPath(guids[i]);
            var entry = Settings.CreateOrMoveEntry(guids[i], group);
            entry.SetLabel("Splats", true, true);

            path = path.Replace(Path.GetFileName(path), "");
            var prefix = path.Replace(splatPath + "/", "");

            // if (!string.IsNullOrEmpty(prefix))
            //     prefix += "/";

            entry.address = $"{prefix}{Path.GetFileNameWithoutExtension(AssetDatabase.GUIDToAssetPath(guids[i]))}";
            entriesAdded.Add(entry);
        }

        Settings.SetDirty(AddressableAssetSettings.ModificationEvent.EntryAdded, entriesAdded, true);
        AssetDatabase.SaveAssets();
    }
}
