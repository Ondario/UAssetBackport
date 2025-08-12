using System;
using System.IO;
using System.Windows.Forms;
using UAssetAPI.UnrealTypes;
using UAssetAPI.Unversioned;

namespace UAssetGUI
{
    public partial class CollisionCopierForm : Form, ILogger
    {
        private readonly CollisionCopierSettings settings;
        private readonly CollisionCopier copier;

        public CollisionCopierForm()
        {
            InitializeComponent();

            settings = new CollisionCopierSettings();
            copier = new CollisionCopier(settings, this);

            chkAutoCopyMissingAssets.Checked = settings.AutoCopyMissingAssets;
            chkAutoCopyDependencies.Checked = settings.AutoCopyDependencies;
            chkCopyObjectFlags.Checked = settings.CopyObjectFlags;
            chkReplaceMetadata.Checked = settings.ReplaceMetadata;
            chkReplaceArraysStructsEntirely.Checked = settings.ReplaceArraysStructsEntirely;
            chkIncludeBSP.Checked = settings.IncludeBSP;
            chkIncludeLandscape.Checked = settings.IncludeLandscape;
            chkNonDestructive.Checked = settings.NonDestructive;
        }

        public void SetParsing(EngineVersion version, Usmap mappings)
        {
            editorSource.SetParsingVersion(version);
            editorSource.SetParsingMappings(mappings);
            editorTarget.SetParsingVersion(version);
            editorTarget.SetParsingMappings(mappings);
        }

        private void btnPickSource_Click(object sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog
            {
                Filter = "Unreal Map (*.umap)|*.umap|All files (*.*)|*.*",
                FilterIndex = 1
            };
            if (ofd.ShowDialog(this) == DialogResult.OK)
            {
                txtSourceMapPath.Text = ofd.FileName;
                editorSource.LoadFileAt(ofd.FileName);
            }
        }

        private void btnPickTargetRoot_Click(object sender, EventArgs e)
        {
            using var fbd = new FolderBrowserDialog();
            if (fbd.ShowDialog(this) == DialogResult.OK)
            {
                txtTargetRoot.Text = fbd.SelectedPath;
            }
        }

        private void btnScan_Click(object sender, EventArgs e)
        {
            try
            {
                var scan = copier.ScanSourceMap(txtSourceMapPath.Text, txtTargetRoot.Text);
                // v1: populate empty tree placeholder
                treeCollisionItems.Nodes.Clear();
                treeCollisionItems.Nodes.Add("Static Mesh Collisions");
                treeCollisionItems.Nodes.Add("Actor Component Collisions");
                var bsp = treeCollisionItems.Nodes.Add("BSP"); bsp.ForeColor = System.Drawing.Color.Gray;
                var land = treeCollisionItems.Nodes.Add("Landscape (Experimental)"); land.ForeColor = System.Drawing.Color.Gray;
            }
            catch (Exception ex)
            {
                Error(ex.Message);
                MessageBox.Show(this, ex.Message, "Collision Copier");
            }
        }

        private void btnApply_Click(object sender, EventArgs e)
        {
            try
            {
                SyncSettingsFromUI();
                var plan = copier.BuildApplyPlan(new ScanResult
                {
                    SourceMapPath = txtSourceMapPath.Text,
                    TargetRootPath = txtTargetRoot.Text,
                });

                using var dlg = new CollisionApplyConfirmation(plan);
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    var apply = copier.ApplyPlan(plan, dryRun: false);
                    var outFolder = string.IsNullOrWhiteSpace(settings.OutputFolderOverride) ? Path.GetDirectoryName(txtSourceMapPath.Text) ?? "." : settings.OutputFolderOverride;
                    var report = copier.GenerateJsonReport(apply, outFolder);
                    Info("Report saved to: " + report);
                }
            }
            catch (Exception ex)
            {
                Error(ex.Message);
                MessageBox.Show(this, ex.Message, "Collision Copier");
            }
        }

        private void SyncSettingsFromUI()
        {
            settings.AutoCopyMissingAssets = chkAutoCopyMissingAssets.Checked;
            settings.AutoCopyDependencies = chkAutoCopyDependencies.Checked;
            settings.CopyObjectFlags = chkCopyObjectFlags.Checked;
            settings.ReplaceMetadata = chkReplaceMetadata.Checked;
            settings.ReplaceArraysStructsEntirely = chkReplaceArraysStructsEntirely.Checked;
            settings.IncludeBSP = chkIncludeBSP.Checked;
            settings.IncludeLandscape = chkIncludeLandscape.Checked;
            settings.NonDestructive = chkNonDestructive.Checked;
            settings.OutputFolderOverride = txtOutputFolder.Text ?? string.Empty;
        }

        // ILogger
        public void Info(string message) => logPane.AppendText("[i] " + message + Environment.NewLine);
        public void Warn(string message) => logPane.AppendText("[!] " + message + Environment.NewLine);
        public void Error(string message) => logPane.AppendText("[x] " + message + Environment.NewLine);
    }
}


