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
    public partial class DiffToolForm : Form
    {
        private Form1 leftForm;
        private Form1 rightForm;

        private string leftPath = string.Empty;
        private string rightPath = string.Empty;

        private readonly Dictionary<string, TreeNode> leftPathToNode = new Dictionary<string, TreeNode>(StringComparer.Ordinal);
        private readonly Dictionary<string, TreeNode> rightPathToNode = new Dictionary<string, TreeNode>(StringComparer.Ordinal);

        private FileSystemWatcher leftWatcher;
        private FileSystemWatcher rightWatcher;

        private bool isSyncingSelection;

        public DiffToolForm()
        {
            InitializeComponent();

            // Embed two instances of the existing editor to reuse loading, parsing, and rendering logic
            leftForm = new Form1();
            rightForm = new Form1();

            // Make them embeddable controls
            leftForm.TopLevel = false;
            leftForm.FormBorderStyle = FormBorderStyle.None;
            leftForm.Dock = DockStyle.Fill;
            rightForm.TopLevel = false;
            rightForm.FormBorderStyle = FormBorderStyle.None;
            rightForm.Dock = DockStyle.Fill;

            // Hide their menu bars for a cleaner diff experience
            leftForm.menuStrip1.Visible = false;
            rightForm.menuStrip1.Visible = false;

            // Place in split panels
            splitMain.Panel1.Controls.Add(leftForm);
            splitMain.Panel2.Controls.Add(rightForm);

            leftForm.Show();
            rightForm.Show();

            // Hook selection sync
            leftForm.treeView1.AfterSelect += (s, e) => OnTreeSelectionChanged(true);
            rightForm.treeView1.AfterSelect += (s, e) => OnTreeSelectionChanged(false);
        }

        public void SetParsing(EngineVersion version, Usmap mappings)
        {
            // Configure both embedded editors to use the same parsing configuration
            leftForm.SetParsingVersion(version);
            leftForm.SetParsingMappings(mappings);
            rightForm.SetParsingVersion(version);
            rightForm.SetParsingMappings(mappings);
        }

        private void btnOpenLeft_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter = "Unreal Assets (*.uasset, *.umap, *.json)|*.uasset;*.umap;*.json|All files (*.*)|*.*";
                dialog.FilterIndex = 1;
                dialog.RestoreDirectory = true;
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    leftPath = dialog.FileName;
                    txtLeftPath.Text = leftPath;
                    LoadLeft(leftPath);
                }
            }
        }

        private void btnOpenRight_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter = "Unreal Assets (*.uasset, *.umap, *.json)|*.uasset;*.umap;*.json|All files (*.*)|*.*";
                dialog.FilterIndex = 1;
                dialog.RestoreDirectory = true;
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    rightPath = dialog.FileName;
                    txtRightPath.Text = rightPath;
                    LoadRight(rightPath);
                }
            }
        }

        private void LoadLeft(string path)
        {
            leftForm.LoadFileAt(path);
            SetupWatcher(ref leftWatcher, path, OnLeftFileChanged);
            RecomputeDiff();
        }

        private void LoadRight(string path)
        {
            rightForm.LoadFileAt(path);
            SetupWatcher(ref rightWatcher, path, OnRightFileChanged);
            RecomputeDiff();
        }

        private void OnLeftFileChanged(object sender, FileSystemEventArgs e)
        {
            if (!chkAutoReload.Checked) return;
            try { leftForm.LoadFileAt(leftPath); } catch { }
            RecomputeDiffSafe();
        }

        private void OnRightFileChanged(object sender, FileSystemEventArgs e)
        {
            if (!chkAutoReload.Checked) return;
            try { rightForm.LoadFileAt(rightPath); } catch { }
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
            if (leftForm?.tableEditor?.asset == null || rightForm?.tableEditor?.asset == null)
            {
                ClearColors(leftForm?.treeView1);
                ClearColors(rightForm?.treeView1);
                return;
            }

            // Build path maps and fingerprints
            leftPathToNode.Clear();
            rightPathToNode.Clear();
            var leftFingerprints = new Dictionary<string, string>(StringComparer.Ordinal);
            var rightFingerprints = new Dictionary<string, string>(StringComparer.Ordinal);

            BuildMaps(leftForm, leftForm.treeView1.Nodes, leftPathToNode, leftFingerprints);
            BuildMaps(rightForm, rightForm.treeView1.Nodes, rightPathToNode, rightFingerprints);

            // Reset colors
            ClearColors(leftForm.treeView1);
            ClearColors(rightForm.treeView1);

            // Mark differences
            var allPaths = new HashSet<string>(leftPathToNode.Keys, StringComparer.Ordinal);
            allPaths.UnionWith(rightPathToNode.Keys);

            foreach (var path in allPaths)
            {
                bool inLeft = leftPathToNode.ContainsKey(path);
                bool inRight = rightPathToNode.ContainsKey(path);

                if (inLeft && !inRight)
                {
                    // missing on right
                    SetNodeColor(leftPathToNode[path], UAGPalette.RemovedColor);
                }
                else if (!inLeft && inRight)
                {
                    // missing on left
                    SetNodeColor(rightPathToNode[path], UAGPalette.AddedColor);
                }
                else if (inLeft && inRight)
                {
                    string lf = leftFingerprints.TryGetValue(path, out var lval) ? lval : string.Empty;
                    string rf = rightFingerprints.TryGetValue(path, out var rval) ? rval : string.Empty;
                    if (!string.Equals(lf, rf, StringComparison.Ordinal))
                    {
                        SetNodeColor(leftPathToNode[path], UAGPalette.ChangedColor);
                        SetNodeColor(rightPathToNode[path], UAGPalette.ChangedColor);
                    }
                }
            }

            // Optionally sync selection to a differing counterpart if checkbox is enabled and one side selected
            if (chkSyncSelection.Checked)
            {
                OnTreeSelectionChanged(true);
            }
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
                else
                {
                    // Ensure leaves are captured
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
                    // Serialize the pointed object for value comparison
                    return host.tableEditor?.asset?.SerializeJsonObject(ptn.Pointer, false) ?? node.Text;
                }
            }
            catch { }
            return node.Text;
        }

        private void OnTreeSelectionChanged(bool fromLeft)
        {
            if (isSyncingSelection || !chkSyncSelection.Checked) return;
            try
            {
                isSyncingSelection = true;
                var srcForm = fromLeft ? leftForm : rightForm;
                var dstForm = fromLeft ? rightForm : leftForm;
                var dstMap = fromLeft ? rightPathToNode : leftPathToNode;
                var selected = srcForm.treeView1.SelectedNode;
                if (selected == null) return;
                string path = GetNodePath(selected);
                if (dstMap.TryGetValue(path, out var dstNode))
                {
                    dstForm.treeView1.SelectedNode = dstNode;
                    dstNode.EnsureVisible();
                }
            }
            finally
            {
                isSyncingSelection = false;
            }
        }

        private void chkAutoReload_CheckedChanged(object sender, EventArgs e)
        {
            if (leftWatcher != null) leftWatcher.EnableRaisingEvents = chkAutoReload.Checked;
            if (rightWatcher != null) rightWatcher.EnableRaisingEvents = chkAutoReload.Checked;
        }
    }
}


