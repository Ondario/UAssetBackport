using System.Windows.Forms;

namespace UAssetGUI
{
    partial class CollisionCopierForm
    {
        private System.ComponentModel.IContainer components = null;
        private ToolStrip toolBar;
        private ToolStripButton btnPickSource;
        private ToolStripTextBox txtSourceMapPath;
        private ToolStripButton btnPickTargetRoot;
        private ToolStripTextBox txtTargetRoot;
        private ToolStripButton btnScan;
        private SplitContainer splitMain;
        private SplitContainer splitLeftRight;
        internal Form1 editorSource;
        internal Form1 editorTarget;
        private TreeView treeCollisionItems;
        private Panel panelOptions;
        private CheckBox chkAutoCopyMissingAssets;
        private CheckBox chkAutoCopyDependencies;
        private CheckBox chkCopyObjectFlags;
        private CheckBox chkReplaceMetadata;
        private CheckBox chkReplaceArraysStructsEntirely;
        private CheckBox chkIncludeBSP;
        private CheckBox chkIncludeLandscape;
        private CheckBox chkNonDestructive;
        private TextBox txtOutputFolder;
        private Button btnOpenSkipListEditor;
        private Button btnSelectAll;
        private Button btnSelectChanged;
        private Button btnPreviewDiff;
        private Button btnExportReport;
        private Button btnApply;
        private TextBox logPane;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            toolBar = new ToolStrip();
            btnPickSource = new ToolStripButton();
            txtSourceMapPath = new ToolStripTextBox();
            btnPickTargetRoot = new ToolStripButton();
            txtTargetRoot = new ToolStripTextBox();
            btnScan = new ToolStripButton();
            splitMain = new SplitContainer();
            splitLeftRight = new SplitContainer();
            editorSource = new Form1();
            editorTarget = new Form1();
            treeCollisionItems = new TreeView();
            panelOptions = new Panel();
            chkAutoCopyMissingAssets = new CheckBox();
            chkAutoCopyDependencies = new CheckBox();
            chkCopyObjectFlags = new CheckBox();
            chkReplaceMetadata = new CheckBox();
            chkReplaceArraysStructsEntirely = new CheckBox();
            chkIncludeBSP = new CheckBox();
            chkIncludeLandscape = new CheckBox();
            chkNonDestructive = new CheckBox();
            txtOutputFolder = new TextBox();
            btnOpenSkipListEditor = new Button();
            btnSelectAll = new Button();
            btnSelectChanged = new Button();
            btnPreviewDiff = new Button();
            btnExportReport = new Button();
            btnApply = new Button();
            logPane = new TextBox();

            SuspendLayout();

            toolBar.GripStyle = ToolStripGripStyle.Hidden;
            toolBar.ImageScalingSize = new System.Drawing.Size(24, 24);
            toolBar.Dock = DockStyle.Top;
            toolBar.Items.AddRange(new ToolStripItem[] {
                btnPickSource, txtSourceMapPath, btnPickTargetRoot, txtTargetRoot, btnScan
            });

            btnPickSource.Text = "Source .umap";
            btnPickSource.Click += btnPickSource_Click;

            txtSourceMapPath.AutoSize = false;
            txtSourceMapPath.Width = 260;
            txtSourceMapPath.ReadOnly = true;

            btnPickTargetRoot.Text = "Target Root";
            btnPickTargetRoot.Click += btnPickTargetRoot_Click;

            txtTargetRoot.AutoSize = false;
            txtTargetRoot.Width = 260;
            txtTargetRoot.ReadOnly = true;

            btnScan.Text = "Scan";
            btnScan.Click += btnScan_Click;

            splitMain.Dock = DockStyle.Fill;
            splitMain.Orientation = Orientation.Horizontal;
            splitMain.SplitterDistance = 520;

            splitLeftRight.Dock = DockStyle.Fill;
            splitLeftRight.Orientation = Orientation.Vertical;
            splitLeftRight.SplitterDistance = 700;

            editorSource.TopLevel = false;
            editorSource.FormBorderStyle = FormBorderStyle.None;
            editorSource.Dock = DockStyle.Left;
            editorSource.Width = 350;
            editorSource.menuStrip1.Visible = false;
            editorSource.Show();

            editorTarget.TopLevel = false;
            editorTarget.FormBorderStyle = FormBorderStyle.None;
            editorTarget.Dock = DockStyle.Right;
            editorTarget.Width = 350;
            editorTarget.menuStrip1.Visible = false;
            editorTarget.Show();

            splitLeftRight.Panel1.Controls.Add(editorSource);
            splitLeftRight.Panel1.Controls.Add(editorTarget);

            treeCollisionItems.Dock = DockStyle.Fill;
            splitLeftRight.Panel2.Controls.Add(treeCollisionItems);

            panelOptions.Dock = DockStyle.Fill;
            panelOptions.Width = 280;

            chkAutoCopyMissingAssets.Text = "Auto-copy missing assets";
            chkAutoCopyDependencies.Text = "Auto-copy dependencies";
            chkCopyObjectFlags.Text = "Copy object flags";
            chkReplaceMetadata.Text = "Replace metadata";
            chkReplaceArraysStructsEntirely.Text = "Replace arrays/structs entirely";
            chkIncludeBSP.Text = "Include BSP";
            chkIncludeLandscape.Text = "Include Landscape (EXP)";
            chkNonDestructive.Text = "Non-destructive (write-to-copy)";

            chkAutoCopyMissingAssets.Top = 8; chkAutoCopyMissingAssets.Left = 8; chkAutoCopyMissingAssets.Width = 240;
            chkAutoCopyDependencies.Top = 32; chkAutoCopyDependencies.Left = 8; chkAutoCopyDependencies.Width = 240;
            chkCopyObjectFlags.Top = 56; chkCopyObjectFlags.Left = 8; chkCopyObjectFlags.Width = 240;
            chkReplaceMetadata.Top = 80; chkReplaceMetadata.Left = 8; chkReplaceMetadata.Width = 240;
            chkReplaceArraysStructsEntirely.Top = 104; chkReplaceArraysStructsEntirely.Left = 8; chkReplaceArraysStructsEntirely.Width = 260;
            chkIncludeBSP.Top = 128; chkIncludeBSP.Left = 8; chkIncludeBSP.Width = 240;
            chkIncludeLandscape.Top = 152; chkIncludeLandscape.Left = 8; chkIncludeLandscape.Width = 240;
            chkNonDestructive.Top = 176; chkNonDestructive.Left = 8; chkNonDestructive.Width = 260;

            txtOutputFolder.Left = 8; txtOutputFolder.Top = 204; txtOutputFolder.Width = 240; txtOutputFolder.PlaceholderText = "Output folder (optional)";
            btnOpenSkipListEditor.Left = 8; btnOpenSkipListEditor.Top = 232; btnOpenSkipListEditor.Width = 200; btnOpenSkipListEditor.Text = "Open Skip-List Editor";

            panelOptions.Controls.Add(chkAutoCopyMissingAssets);
            panelOptions.Controls.Add(chkAutoCopyDependencies);
            panelOptions.Controls.Add(chkCopyObjectFlags);
            panelOptions.Controls.Add(chkReplaceMetadata);
            panelOptions.Controls.Add(chkReplaceArraysStructsEntirely);
            panelOptions.Controls.Add(chkIncludeBSP);
            panelOptions.Controls.Add(chkIncludeLandscape);
            panelOptions.Controls.Add(chkNonDestructive);
            panelOptions.Controls.Add(txtOutputFolder);
            panelOptions.Controls.Add(btnOpenSkipListEditor);

            var bottomPanel = new Panel { Dock = DockStyle.Fill };
            btnSelectAll = new Button { Text = "Select All", Left = 8, Top = 8, Width = 100 };
            btnSelectChanged = new Button { Text = "Select Changed", Left = 116, Top = 8, Width = 120 };
            btnPreviewDiff = new Button { Text = "Preview Diff", Left = 244, Top = 8, Width = 120 };
            btnExportReport = new Button { Text = "Export Report", Left = 372, Top = 8, Width = 120 };
            btnApply = new Button { Text = "Apply", Left = 500, Top = 8, Width = 100 };
            btnApply.Click += btnApply_Click;
            logPane = new TextBox { Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Both, Dock = DockStyle.Bottom, Height = 160 };
            bottomPanel.Controls.Add(btnSelectAll);
            bottomPanel.Controls.Add(btnSelectChanged);
            bottomPanel.Controls.Add(btnPreviewDiff);
            bottomPanel.Controls.Add(btnExportReport);
            bottomPanel.Controls.Add(btnApply);
            bottomPanel.Controls.Add(logPane);

            splitMain.Panel1.Controls.Add(splitLeftRight);
            splitMain.Panel1.Controls.Add(panelOptions);
            splitMain.Panel2.Controls.Add(bottomPanel);

            Controls.Add(splitMain);
            Controls.Add(toolBar);
            Text = "Collision Copier";
            Width = 1300;
            Height = 820;

            ResumeLayout(false);
            PerformLayout();
        }
    }
}


