using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using UAssetAPI;
using UAssetAPI.UnrealTypes;
using UAssetAPI.Unversioned;

namespace UAssetGUI
{
    public partial class BackportToolForm : Form
    {
        private Form1 sourceForm; // newer
        private Form1 targetForm; // older

        private string sourcePath = string.Empty;
        private string targetPath = string.Empty;

        private readonly Dictionary<string, TreeNode> sourcePathToNode = new Dictionary<string, TreeNode>(StringComparer.Ordinal);
        private readonly Dictionary<string, TreeNode> targetPathToNode = new Dictionary<string, TreeNode>(StringComparer.Ordinal);

        private FileSystemWatcher sourceWatcher;
        private FileSystemWatcher targetWatcher;

        private readonly Dictionary<ListViewItem, DiffEntry> listItemToDiff = new Dictionary<ListViewItem, DiffEntry>();

        private class DiffEntry
        {
            public string Path;
            public string Kind; // AddedOnSource, MissingOnSource, Changed
            public TreeNode SourceNode;
            public TreeNode TargetNode;
        }

        public BackportToolForm()
        {
            InitializeComponent();

            // Embed two instances of the existing editor to reuse loading, parsing, and rendering logic
            sourceForm = new Form1();
            targetForm = new Form1();

            sourceForm.TopLevel = false;
            sourceForm.FormBorderStyle = FormBorderStyle.None;
            sourceForm.Dock = DockStyle.Fill;
            targetForm.TopLevel = false;
            targetForm.FormBorderStyle = FormBorderStyle.None;
            targetForm.Dock = DockStyle.Fill;

            splitMain.Panel1.Controls.Add(sourceForm);
            splitMain.Panel2.Controls.Add(targetForm);
            sourceForm.menuStrip1.Visible = false;
            targetForm.menuStrip1.Visible = false;
            sourceForm.Show();
            targetForm.Show();

            // Add a launcher for Collision Copier under Utils menu if available
            try
            {
                var menu = new MenuStrip();
                var utils = new ToolStripMenuItem("Utils");
                var openCollisionCopier = new ToolStripMenuItem("Open Collision Copier...");
                openCollisionCopier.Click += (s, e) =>
                {
                    var form = new CollisionCopierForm();
                    // Reuse current parsing of the embedded editors
                    form.SetParsing(EngineVersion.UNKNOWN, null);
                    form.Show(this);
                };
                utils.DropDownItems.Add(openCollisionCopier);
                menu.Items.Add(utils);
                Controls.Add(menu);
                MainMenuStrip = menu;
            }
            catch { }
        }

        public void SetParsing(EngineVersion version, Usmap mappings)
        {
            sourceForm.SetParsingVersion(version);
            sourceForm.SetParsingMappings(mappings);
            targetForm.SetParsingVersion(version);
            targetForm.SetParsingMappings(mappings);
        }

        private void btnOpenSource_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter = "Unreal Assets (*.uasset, *.umap, *.json)|*.uasset;*.umap;*.json|All files (*.*)|*.*";
                dialog.FilterIndex = 1;
                dialog.RestoreDirectory = true;
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    sourcePath = dialog.FileName;
                    txtSourcePath.Text = sourcePath;
                    LoadSource(sourcePath);
                }
            }
        }

        private void btnOpenTarget_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter = "Unreal Assets (*.uasset, *.umap, *.json)|*.uasset;*.umap;*.json|All files (*.*)|*.*";
                dialog.FilterIndex = 1;
                dialog.RestoreDirectory = true;
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    targetPath = dialog.FileName;
                    txtTargetPath.Text = targetPath;
                    LoadTarget(targetPath);
                }
            }
        }

        private void LoadSource(string path)
        {
            sourceForm.LoadFileAt(path);
            SetupWatcher(ref sourceWatcher, path, OnSourceFileChanged);
            RecomputeDiff();
        }

        private void LoadTarget(string path)
        {
            targetForm.LoadFileAt(path);
            SetupWatcher(ref targetWatcher, path, OnTargetFileChanged);
            RecomputeDiff();
        }

        private void OnSourceFileChanged(object sender, FileSystemEventArgs e)
        {
            if (!chkAutoReload.Checked) return;
            try { sourceForm.LoadFileAt(sourcePath); } catch { }
            RecomputeDiffSafe();
        }

        private void OnTargetFileChanged(object sender, FileSystemEventArgs e)
        {
            if (!chkAutoReload.Checked) return;
            try { targetForm.LoadFileAt(targetPath); } catch { }
            RecomputeDiffSafe();
        }

        private void SetupWatcher(ref FileSystemWatcher watcher, string filePath, FileSystemEventHandler onChanged)
        {
            try
            {
                if (watcher != null)
                {
                    watcher.EnableRaisingEvents = false;
                    watcher.Dispose();
                }
                watcher = new FileSystemWatcher(Path.GetDirectoryName(filePath) ?? ".")
                {
                    Filter = Path.GetFileName(filePath),
                    NotifyFilter = NotifyFilters.LastWrite | NotifyFilters.Size | NotifyFilters.CreationTime,
                    IncludeSubdirectories = false,
                    EnableRaisingEvents = chkAutoReload.Checked
                };
                watcher.Changed += onChanged;
                watcher.Created += onChanged;
                watcher.Renamed += (s, e) => onChanged(s, e);
            }
            catch { }
        }

        private void btnCompare_Click(object sender, EventArgs e)
        {
            RecomputeDiff();
        }

        private void RecomputeDiffSafe()
        {
            try { RecomputeDiff(); } catch { }
        }

        private void RecomputeDiff()
        {
            listItemToDiff.Clear();
            lvChanges.Items.Clear();

            if (sourceForm?.tableEditor?.asset == null || targetForm?.tableEditor?.asset == null)
            {
                ClearColors(sourceForm?.treeView1);
                ClearColors(targetForm?.treeView1);
                return;
            }

            // Build path maps and fingerprints
            sourcePathToNode.Clear();
            targetPathToNode.Clear();
            var sourceFingerprints = new Dictionary<string, string>(StringComparer.Ordinal);
            var targetFingerprints = new Dictionary<string, string>(StringComparer.Ordinal);

            BuildMaps(sourceForm, sourceForm.treeView1.Nodes, sourcePathToNode, sourceFingerprints);
            BuildMaps(targetForm, targetForm.treeView1.Nodes, targetPathToNode, targetFingerprints);

            // Reset colors
            ClearColors(sourceForm.treeView1);
            ClearColors(targetForm.treeView1);

            var allPaths = new HashSet<string>(sourcePathToNode.Keys, StringComparer.Ordinal);
            allPaths.UnionWith(targetPathToNode.Keys);

            foreach (var path in allPaths)
            {
                bool inSource = sourcePathToNode.ContainsKey(path);
                bool inTarget = targetPathToNode.ContainsKey(path);

                if (inSource && !inTarget)
                {
                    // Present only on source (newer) → missing on target
                    SetNodeColor(sourcePathToNode[path], UAGPalette.AddedColor);
                    AddChangeRow(path, "MissingOnTarget", sourcePathToNode[path], null);
                }
                else if (!inSource && inTarget)
                {
                    // Present only on target (older) → extra on target; not actionable for backport by default
                    SetNodeColor(targetPathToNode[path], UAGPalette.RemovedColor);
                    if (chkShowTargetOnly.Checked)
                        AddChangeRow(path, "OnlyOnTarget", null, targetPathToNode[path]);
                }
                else if (inSource && inTarget)
                {
                    string sf = sourceFingerprints.TryGetValue(path, out var sval) ? sval : string.Empty;
                    string tf = targetFingerprints.TryGetValue(path, out var tval) ? tval : string.Empty;
                    if (!string.Equals(sf, tf, StringComparison.Ordinal))
                    {
                        SetNodeColor(sourcePathToNode[path], UAGPalette.ChangedColor);
                        SetNodeColor(targetPathToNode[path], UAGPalette.ChangedColor);
                        AddChangeRow(path, "Changed", sourcePathToNode[path], targetPathToNode[path]);
                    }
                }
            }

            lblSummary.Text = $"Changes: {lvChanges.Items.Count}";
        }

        private void AddChangeRow(string path, string kind, TreeNode src, TreeNode dst)
        {
            // Filter to actionable nodes: PointingTreeNode with a pointer (properties/exports/raw)
            if (src is PointingTreeNode ps && ps.Pointer == null && kind != "OnlyOnTarget") return;
            if (dst is PointingTreeNode pt && pt.Pointer == null && kind == "Changed") return;

            var item = new ListViewItem("") { Checked = kind != "OnlyOnTarget" };
            item.SubItems.Add(kind);
            item.SubItems.Add(path);
            lvChanges.Items.Add(item);
            listItemToDiff[item] = new DiffEntry { Path = path, Kind = kind, SourceNode = src, TargetNode = dst };
        }

        private void ClearColors(TreeView tree)
        {
            if (tree == null) return;
            foreach (TreeNode node in tree.Nodes)
            {
                ClearColorsRecursive(node);
            }
        }

        private void ClearColorsRecursive(TreeNode node)
        {
            node.ForeColor = UAGPalette.ForeColor;
            foreach (TreeNode child in node.Nodes)
            {
                ClearColorsRecursive(child);
            }
        }

        private void SetNodeColor(TreeNode node, System.Drawing.Color color)
        {
            node.ForeColor = color;
        }

        private void BuildMaps(Form1 host, TreeNodeCollection nodes, Dictionary<string, TreeNode> pathToNode, Dictionary<string, string> fingerprints)
        {
            foreach (TreeNode node in nodes)
            {
                string path = GetNodePath(node);
                if (!pathToNode.ContainsKey(path)) pathToNode[path] = node;
                fingerprints[path] = ComputeFingerprint(host, node);
                if (node.Nodes != null && node.Nodes.Count > 0)
                {
                    BuildMaps(host, node.Nodes, pathToNode, fingerprints);
                }
            }
        }

        private string GetNodePath(TreeNode node)
        {
            var parts = new List<string>();
            TreeNode current = node;
            while (current != null)
            {
                parts.Add(current.Text);
                current = current.Parent;
            }
            parts.Reverse();
            return string.Join("/", parts);
        }

        private string ComputeFingerprint(Form1 host, TreeNode node)
        {
            try
            {
                if (node is PointingTreeNode ptn && ptn.Pointer != null)
                {
                    return host.tableEditor?.asset?.SerializeJsonObject(ptn.Pointer, false) ?? node.Text;
                }
            }
            catch { }
            return node.Text;
        }

        private void btnSelectAll_Click(object sender, EventArgs e)
        {
            foreach (ListViewItem it in lvChanges.Items) it.Checked = true;
        }

        private void btnSelectChanged_Click(object sender, EventArgs e)
        {
            foreach (ListViewItem it in lvChanges.Items)
            {
                if (listItemToDiff.TryGetValue(it, out var diff)) it.Checked = diff.Kind == "Changed";
            }
        }

        private void btnExportReport_Click(object sender, EventArgs e)
        {
            try
            {
                using (SaveFileDialog dlg = new SaveFileDialog())
                {
                    dlg.Filter = "Reports (*.json;*.md)|*.json;*.md|All files (*.*)|*.*";
                    dlg.FileName = "backport_report.json";
                    if (dlg.ShowDialog(this) == DialogResult.OK)
                    {
                        var selected = GetSelectedDiffs().ToList();
                        string json = Newtonsoft.Json.JsonConvert.SerializeObject(selected.Select(d => new { d.Path, d.Kind }), Newtonsoft.Json.Formatting.Indented);
                        if (Path.GetExtension(dlg.FileName).Equals(".md", StringComparison.OrdinalIgnoreCase))
                        {
                            var lines = new List<string> { "# Backport Report", "" };
                            foreach (var d in selected) lines.Add("- " + d.Kind + ": " + d.Path);
                            File.WriteAllLines(dlg.FileName, lines);
                        }
                        else File.WriteAllText(dlg.FileName, json);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to export report: " + ex.Message, "Backport Tool");
            }
        }

        private IEnumerable<DiffEntry> GetSelectedDiffs()
        {
            foreach (ListViewItem it in lvChanges.Items)
            {
                if (!it.Checked) continue;
                if (listItemToDiff.TryGetValue(it, out var diff)) yield return diff;
            }
        }

        private void btnApply_Click(object sender, EventArgs e)
        {
            if (sourceForm?.tableEditor?.asset == null || targetForm?.tableEditor?.asset == null)
            {
                MessageBox.Show("Load both source and target assets first.", "Backport Tool");
                return;
            }

            var diffs = GetSelectedDiffs().ToList();
            if (diffs.Count == 0)
            {
                MessageBox.Show("No selected changes to apply.", "Backport Tool");
                return;
            }

            txtLog.Clear();
            bool dryRun = chkDryRun.Checked;

            int applied = 0, failed = 0;
            foreach (var d in diffs)
            {
                bool ok;
                try
                {
                    ok = TryApplyChange(d, dryRun);
                }
                catch (Exception ex)
                {
                    ok = false;
                    AppendLog($"Error applying {d.Kind} at {d.Path}: {ex.Message}");
                }
                if (ok) applied++; else failed++;
            }

            AppendLog($"Done. {(dryRun ? "Dry-run" : "Applied")}: {applied}, Failed: {failed}");

            if (!dryRun)
            {
                // Repaint target tree and refresh diff
                targetForm.tableEditor?.Load();
                RecomputeDiffSafe();
            }
        }

        private void AppendLog(string line)
        {
            txtLog.AppendText(line + Environment.NewLine);
        }

        private bool TryApplyChange(DiffEntry d, bool dryRun)
        {
            // Respect skip rules; these can be expanded as we implement deeper logic
            if (d.Kind == "OnlyOnTarget") return true; // nothing to do

            // For v1 scaffold: we do not mutate yet, we only preview
            AppendLog($"Would apply {d.Kind} at {d.Path}");
            return true;
        }

        private void btnSaveTarget_Click(object sender, EventArgs e)
        {
            MessageBox.Show(this, "Use the embedded editor on the right to save the target asset (File -> Save).", "Backport Tool");
        }
    }
}


