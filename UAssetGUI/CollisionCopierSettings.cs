using System;
using System.Collections.Generic;

namespace UAssetGUI
{
    [Serializable]
    public class CollisionCopierSettings
    {
        // Options panel
        public bool AutoCopyMissingAssets { get; set; } = true;
        public bool AutoCopyDependencies { get; set; } = false;
        public bool CopyObjectFlags { get; set; } = false;
        public bool ReplaceMetadata { get; set; } = false;
        public bool ReplaceArraysStructsEntirely { get; set; } = true;
        public bool IncludeBSP { get; set; } = false;
        public bool IncludeLandscape { get; set; } = false; // experimental
        public bool NonDestructive { get; set; } = true;

        public string OutputFolderOverride { get; set; } = string.Empty;

        // Volatile keys skip-list (case-sensitive Unreal property names)
        public HashSet<string> SkipKeys { get; set; } = new HashSet<string>(StringComparer.Ordinal)
        {
            "Guid", "LightingGuid", "ThumbnailInfo", "BuiltAt", "BuildGUID",
            "SourceFileTimestamp", "LastModifiedTime", "CookedHash", "AssetRegistryTags"
        };
    }
}


