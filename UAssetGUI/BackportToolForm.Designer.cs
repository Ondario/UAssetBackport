using System.Windows.Forms;

namespace UAssetGUI
{
    partial class BackportToolForm
    {
        private System.ComponentModel.IContainer components = null;
        private SplitContainer splitMain;
        private ToolStrip toolBar;
        private ToolStripButton btnOpenSource;
        private ToolStripTextBox txtSourcePath;
        private ToolStripSeparator sep1;
        private ToolStripButton btnOpenTarget;
        private ToolStripTextBox txtTargetPath;
        private ToolStripSeparator sep2;
        private ToolStripButton btnCompare;
        private ToolStripSeparator sep3;
        private ToolStripLabel lblOptions;
        private ToolStripControlHost hostAutoReload;
        private CheckBox chkAutoReload;
        private ToolStripControlHost hostShowTargetOnly;
        private CheckBox chkShowTargetOnly;
        private ToolStripSeparator sep4;
        private ToolStripButton btnSelectAll;
        private ToolStripButton btnSelectChanged;
        private ToolStripSeparator sep5;
        private ToolStripControlHost hostDryRun;
        private CheckBox chkDryRun;
        private ToolStripButton btnApply;
        private ToolStripButton btnSaveTarget;
        private ToolStripButton btnExportReport;
        private SplitContainer splitBottom;
        private ListView lvChanges;
        private ColumnHeader chSel;
        private ColumnHeader chKind;
        private ColumnHeader chPath;
        private TextBox txtLog;
        private ToolStripLabel lblSummary;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            splitMain = new SplitContainer();
            toolBar = new ToolStrip();
            btnOpenSource = new ToolStripButton();
            txtSourcePath = new ToolStripTextBox();
            sep1 = new ToolStripSeparator();
            btnOpenTarget = new ToolStripButton();
            txtTargetPath = new ToolStripTextBox();
            sep2 = new ToolStripSeparator();
            btnCompare = new ToolStripButton();
            sep3 = new ToolStripSeparator();
            lblOptions = new ToolStripLabel();
            chkAutoReload = new CheckBox();
            hostAutoReload = new ToolStripControlHost(chkAutoReload);
            chkShowTargetOnly = new CheckBox();
            hostShowTargetOnly = new ToolStripControlHost(chkShowTargetOnly);
            sep4 = new ToolStripSeparator();
            btnSelectAll = new ToolStripButton();
            btnSelectChanged = new ToolStripButton();
            sep5 = new ToolStripSeparator();
            chkDryRun = new CheckBox();
            hostDryRun = new ToolStripControlHost(chkDryRun);
            btnApply = new ToolStripButton();
            btnSaveTarget = new ToolStripButton();
            btnExportReport = new ToolStripButton();
            lblSummary = new ToolStripLabel();
            splitBottom = new SplitContainer();
            lvChanges = new ListView();
            chSel = new ColumnHeader();
            chKind = new ColumnHeader();
            chPath = new ColumnHeader();
            txtLog = new TextBox();

            ((System.ComponentModel.ISupportInitialize)splitMain).BeginInit();
            splitMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitBottom).BeginInit();
            splitBottom.SuspendLayout();
            SuspendLayout();

            toolBar.GripStyle = ToolStripGripStyle.Hidden;
            toolBar.ImageScalingSize = new System.Drawing.Size(24, 24);
            toolBar.Dock = DockStyle.Top;
            toolBar.Items.AddRange(new ToolStripItem[] {
                btnOpenSource, txtSourcePath, sep1,
                btnOpenTarget, txtTargetPath, sep2,
                btnCompare, sep3,
                lblOptions, hostAutoReload, hostShowTargetOnly, sep4,
                btnSelectAll, btnSelectChanged, sep5, hostDryRun, btnApply, btnSaveTarget, btnExportReport, lblSummary
            });

            btnOpenSource.Text = "Open Source";
            btnOpenSource.Click += btnOpenSource_Click;

            txtSourcePath.AutoSize = false;
            txtSourcePath.Width = 220;
            txtSourcePath.ReadOnly = true;

            btnOpenTarget.Text = "Open Target";
            btnOpenTarget.Click += btnOpenTarget_Click;

            txtTargetPath.AutoSize = false;
            txtTargetPath.Width = 220;
            txtTargetPath.ReadOnly = true;

            btnCompare.Text = "Compare";
            btnCompare.Click += btnCompare_Click;

            lblOptions.Text = "Options:";

            chkAutoReload.Text = "Auto-reload";
            chkAutoReload.CheckedChanged += (s,e)=>{};

            chkShowTargetOnly.Text = "Show target-only";

            btnSelectAll.Text = "Select All";
            btnSelectAll.Click += btnSelectAll_Click;

            btnSelectChanged.Text = "Select Changed";
            btnSelectChanged.Click += btnSelectChanged_Click;

            chkDryRun.Text = "Dry-run";
            chkDryRun.Checked = false;

            btnApply.Text = "Apply";
            btnApply.Click += btnApply_Click;

            btnSaveTarget.Text = "Save Target";
            btnSaveTarget.Click += btnSaveTarget_Click;

            btnExportReport.Text = "Export Report";
            btnExportReport.Click += btnExportReport_Click;

            lblSummary.Alignment = ToolStripItemAlignment.Right;
            lblSummary.Text = "Changes: 0";

            splitMain.Dock = DockStyle.Fill;
            splitMain.Orientation = Orientation.Vertical;
            splitMain.SplitterDistance = 520;
            splitMain.BorderStyle = BorderStyle.FixedSingle;

            splitBottom.Dock = DockStyle.Bottom;
            splitBottom.Orientation = Orientation.Vertical;
            splitBottom.SplitterDistance = 350;
            splitBottom.Height = 240;
            splitBottom.BorderStyle = BorderStyle.FixedSingle;

            lvChanges.CheckBoxes = true;
            lvChanges.Dock = DockStyle.Fill;
            lvChanges.View = View.Details;
            lvChanges.Columns.AddRange(new ColumnHeader[] { chSel, chKind, chPath });
            chSel.Text = "";
            chSel.Width = 30;
            chKind.Text = "Kind";
            chKind.Width = 120;
            chPath.Text = "Path";
            chPath.Width = 600;

            txtLog.Multiline = true;
            txtLog.ReadOnly = true;
            txtLog.ScrollBars = ScrollBars.Both;
            txtLog.Dock = DockStyle.Fill;

            splitBottom.Panel1.Controls.Add(lvChanges);
            splitBottom.Panel2.Controls.Add(txtLog);

            Controls.Add(splitBottom);
            Controls.Add(splitMain);
            Controls.Add(toolBar);
            Text = "UAssetGUI - Backport Tool";
            Width = 1300;
            Height = 820;

            splitMain.ResumeLayout(false);
            splitBottom.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }
    }
}


