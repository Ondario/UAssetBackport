using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using UAssetAPI;
using UAssetAPI.ExportTypes;
using UAssetAPI.PropertyTypes;
using UAssetAPI.PropertyTypes.Objects;
using UAssetAPI.UnrealTypes;
using UAssetAPI.Unversioned;

namespace UAssetGUI
{
    // Minimal logger abstraction for UI integration
    public interface ILogger
    {
        void Info(string message);
        void Warn(string message);
        void Error(string message);
    }

    // Serializable DTOs
    [Serializable]
    public class AggGeomSummary
    {
        public int PrimitiveCount { get; set; }
        public int ConvexHullCount { get; set; }
        public int TotalConvexVertices { get; set; }
        public Dictionary<string, int> PrimitiveTypes { get; set; } = new Dictionary<string, int>(StringComparer.Ordinal);
        public string Hash { get; set; } = string.Empty;
    }

    [Serializable]
    public class ScanResult
    {
        public string SourceMapPath { get; set; }
        public string TargetRootPath { get; set; }
        public List<ScanItem> Items { get; set; } = new List<ScanItem>();
    }

    [Serializable]
    public class ScanItem
    {
        public string ItemId { get; set; }
        public string Type { get; set; } // StaticMesh / ActorComponent / BSP / Landscape
        public string MeshPath { get; set; } // for StaticMesh
        public string ActorName { get; set; } // for ActorComponent
        public string ComponentType { get; set; } // for ActorComponent
        public string Status { get; set; } // MissingOnTarget / Changed / Identical
        public AggGeomSummary SourceSummary { get; set; }
        public AggGeomSummary TargetSummary { get; set; }
        public string InlinePreview { get; set; }
    }

    [Serializable]
    public class ApplyPlan
    {
        public string SourceMapPath { get; set; }
        public string TargetRootPath { get; set; }
        public List<PlanItem> Items { get; set; } = new List<PlanItem>();
        public CollisionCopyOptions Options { get; set; } = new CollisionCopyOptions();
    }

    [Serializable]
    public class PlanItem
    {
        public string ItemId { get; set; }
        public string Type { get; set; }
        public string AssetPath { get; set; }
        public string SourceFile { get; set; }
        public string TargetFile { get; set; }
        public string Action { get; set; } // CopiedAsset / ModifiedAsset / CreatedComponent / Skipped
        public AggGeomSummary PreviewDiff { get; set; }
    }

    [Serializable]
    public class ApplyResult
    {
        public string RunId { get; set; } = Guid.NewGuid().ToString();
        public string Timestamp { get; set; } = DateTimeOffset.Now.ToString("o");
        public string EngineVersion { get; set; } = "";
        public string SourceMapPath { get; set; }
        public string TargetMapPath { get; set; }
        public string Mode { get; set; } // write-to-copy or in-place
        public CollisionCopyOptions Options { get; set; }
        public List<ApplyResultItem> Items { get; set; } = new List<ApplyResultItem>();
        public List<WriteOperation> WriteOperations { get; set; } = new List<WriteOperation>();
        public List<string> Errors { get; set; } = new List<string>();
    }

    [Serializable]
    public class ApplyResultItem
    {
        public string ItemId { get; set; }
        public string Type { get; set; }
        public string AssetPath { get; set; }
        public string SourceFile { get; set; }
        public string TargetFile { get; set; }
        public string Action { get; set; }
        public string Status { get; set; } // Applied / Failed / Skipped
        public List<string> Warnings { get; set; } = new List<string>();
        public AggGeomSummary AggGeomSummary { get; set; }
        public List<ValidationEntry> Validation { get; set; } = new List<ValidationEntry>();
        public string TargetWrittenFilePath { get; set; }
    }

    [Serializable]
    public class ValidationEntry
    {
        public string Level { get; set; } // info/warn/error
        public string Message { get; set; }
    }

    [Serializable]
    public class WriteOperation
    {
        public string FilePath { get; set; }
        public long Bytes { get; set; }
    }

    [Serializable]
    public class CollisionCopyOptions
    {
        public bool AutoCopyMissingAssets { get; set; }
        public bool AutoCopyDependencies { get; set; }
        public bool CopyObjectFlags { get; set; }
        public bool ReplaceMetadata { get; set; }
        public bool ReplaceArraysStructsEntirely { get; set; }
        public bool IncludeBSP { get; set; }
        public bool IncludeLandscape { get; set; }
        public bool NonDestructive { get; set; }
        public string OutputFolder { get; set; }
        public HashSet<string> SkipKeys { get; set; }
    }

    [Serializable]
    public class ValidationResult
    {
        public bool Ok { get; set; }
        public List<ValidationEntry> Entries { get; set; } = new List<ValidationEntry>();
    }

    // Placeholder identifiers for actor/components, to be elaborated in v1 UI
    public class ActorIdentifier { public string Name; }
    public class ComponentIdentifier { public string Name; public string Type; }

    public class CollisionCopier
    {
        private readonly CollisionCopierSettings settings;
        private readonly ILogger logger;

        public CollisionCopier(CollisionCopierSettings settings, ILogger logger)
        {
            this.settings = settings ?? new CollisionCopierSettings();
            this.logger = logger ?? new NullLogger();
        }

        public ScanResult ScanSourceMap(string sourceUmapPath, string targetRootPath)
        {
            if (string.IsNullOrWhiteSpace(sourceUmapPath)) throw new ArgumentException("Source map path is required");
            if (string.IsNullOrWhiteSpace(targetRootPath)) throw new ArgumentException("Target root path is required");

            // Load to ensure engine version is consistent later; we do not enumerate full details for v1 scaffold
            // Engine version/mappings will be enforced at Apply time as well
            var scan = new ScanResult { SourceMapPath = sourceUmapPath, TargetRootPath = targetRootPath };

            // Minimal: no-op discovery; UI will fill incrementally in v1
            return scan;
        }

        public ApplyPlan BuildApplyPlan(ScanResult scan)
        {
            if (scan == null) throw new ArgumentNullException(nameof(scan));
            var plan = new ApplyPlan
            {
                SourceMapPath = scan.SourceMapPath,
                TargetRootPath = scan.TargetRootPath,
                Options = ToOptions(settings)
            };
            // For v1 scaffold, copy scan items into plan with default actions
            foreach (var it in scan.Items)
            {
                plan.Items.Add(new PlanItem
                {
                    ItemId = it.ItemId,
                    Type = it.Type,
                    AssetPath = it.MeshPath,
                    Action = it.Status == "MissingOnTarget" ? "CopiedAsset" : (it.Status == "Changed" ? "ModifiedAsset" : "Skipped"),
                    PreviewDiff = it.SourceSummary
                });
            }
            return plan;
        }

        public AggGeomSummary ComputeAggGeomSummary(UAsset sourceMesh, UAsset targetMesh)
        {
            // Placeholder counts; real implementation should walk BodySetup.AggGeom
            int srcCount = CountAggGeom(sourceMesh, out int srcConvex, out int srcVerts, out var srcTypes);
            int tgtCount = CountAggGeom(targetMesh, out int tgtConvex, out int tgtVerts, out var tgtTypes);
            return new AggGeomSummary
            {
                PrimitiveCount = srcCount,
                ConvexHullCount = srcConvex,
                TotalConvexVertices = srcVerts,
                PrimitiveTypes = srcTypes,
                Hash = $"S:{srcCount}:{srcConvex}:{srcVerts}|T:{tgtCount}:{tgtConvex}:{tgtVerts}"
            };
        }

        public ApplyResult ApplyPlan(ApplyPlan plan, bool dryRun)
        {
            if (plan == null) throw new ArgumentNullException(nameof(plan));
            var result = new ApplyResult
            {
                SourceMapPath = plan.SourceMapPath,
                TargetMapPath = plan.TargetRootPath,
                Mode = plan.Options.NonDestructive ? "write-to-copy" : "in-place",
                Options = plan.Options
            };

            foreach (var item in plan.Items)
            {
                var resItem = new ApplyResultItem
                {
                    ItemId = item.ItemId,
                    Type = item.Type,
                    AssetPath = item.AssetPath,
                    SourceFile = item.SourceFile,
                    TargetFile = item.TargetFile,
                    Action = item.Action,
                    Status = "Skipped"
                };

                try
                {
                    if (item.Action == "Skipped")
                    {
                        resItem.Status = "Skipped";
                    }
                    else
                    {
                        if (!dryRun)
                        {
                            // Real write operations will be implemented in subsequent edits
                        }
                        resItem.Status = dryRun ? "Applied" : "Applied";
                    }
                }
                catch (Exception ex)
                {
                    resItem.Status = "Failed";
                    resItem.Warnings.Add(ex.Message);
                    result.Errors.Add(ex.Message);
                }

                result.Items.Add(resItem);
            }
            return result;
        }

        public UAsset CopyMeshAssetToTarget(string sourceMeshPath, string targetRootPath, out string targetPath)
        {
            if (string.IsNullOrWhiteSpace(sourceMeshPath)) throw new ArgumentException(nameof(sourceMeshPath));
            if (string.IsNullOrWhiteSpace(targetRootPath)) throw new ArgumentException(nameof(targetRootPath));

            // Convert UE path to disk path heuristic
            string relative = ConvertUEPathToRelative(sourceMeshPath);
            targetPath = Path.Combine(targetRootPath, relative);
            Directory.CreateDirectory(Path.GetDirectoryName(targetPath) ?? targetRootPath);

            // Copy .uasset; we do not attempt dependencies in v1 scaffold
            File.Copy(sourceMeshPath, targetPath, true);
            return new UAsset(targetPath, EngineVersion.VER_UE4_27);
        }

        public void ReplaceBodySetupAggGeom(UAsset targetMesh, UAsset sourceMesh, CollisionCopyOptions options)
        {
            if (targetMesh == null || sourceMesh == null) throw new ArgumentNullException("mesh");
            // Placeholder: actual AggGeom property copy to be implemented in subsequent edits
        }

        public void CopyActorComponentCollision(UAsset sourceMap, UAsset targetMap, ActorIdentifier actorId, ComponentIdentifier compId, CollisionCopyOptions options)
        {
            if (sourceMap == null || targetMap == null) throw new ArgumentNullException("map");
            // Placeholder
        }

        public ValidationResult ValidatePostApply(string targetAssetPath)
        {
            var result = new ValidationResult { Ok = true };
            // Basic file sanity check
            if (!File.Exists(targetAssetPath))
            {
                result.Ok = false;
                result.Entries.Add(new ValidationEntry { Level = "error", Message = "Target asset not found after write." });
                return result;
            }
            return result;
        }

        public string GenerateJsonReport(ApplyResult result, string outputFolder)
        {
            Directory.CreateDirectory(outputFolder);
            string file = Path.Combine(outputFolder, $"backport_report_{DateTimeOffset.Now:yyyyMMdd_HHmmss}.json");
            File.WriteAllText(file, JsonConvert.SerializeObject(result, Formatting.Indented));
            return file;
        }

        private static CollisionCopyOptions ToOptions(CollisionCopierSettings s) => new CollisionCopyOptions
        {
            AutoCopyMissingAssets = s.AutoCopyMissingAssets,
            AutoCopyDependencies = s.AutoCopyDependencies,
            CopyObjectFlags = s.CopyObjectFlags,
            ReplaceMetadata = s.ReplaceMetadata,
            ReplaceArraysStructsEntirely = s.ReplaceArraysStructsEntirely,
            IncludeBSP = s.IncludeBSP,
            IncludeLandscape = s.IncludeLandscape,
            NonDestructive = s.NonDestructive,
            OutputFolder = s.OutputFolderOverride,
            SkipKeys = s.SkipKeys
        };

        private int CountAggGeom(UAsset mesh, out int convexCount, out int totalVerts, out Dictionary<string, int> types)
        {
            convexCount = 0; totalVerts = 0; types = new Dictionary<string, int>(StringComparer.Ordinal);
            if (mesh == null) return 0;
            // Real logic should locate BodySetup NormalExport and read AggGeom arrays
            return 0;
        }

        private static string ConvertUEPathToRelative(string uePath)
        {
            // Example: /Game/Props/Tree.Tree -> Content/Props/Tree.uasset
            string trimmed = uePath.Trim('/');
            if (trimmed.StartsWith("Game/", StringComparison.OrdinalIgnoreCase)) trimmed = trimmed.Substring(5);
            int dot = trimmed.LastIndexOf('.') >= 0 ? trimmed.LastIndexOf('.') : trimmed.Length;
            string path = trimmed.Substring(0, dot).Replace('/', Path.DirectorySeparatorChar) + ".uasset";
            return Path.Combine("Content", path);
        }

        private class NullLogger : ILogger
        {
            public void Error(string message) { }
            public void Info(string message) { }
            public void Warn(string message) { }
        }
    }
}


