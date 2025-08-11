using System.Windows.Forms;

namespace UAssetGUI
{
    partial class DiffToolForm
    {
        private System.ComponentModel.IContainer components = null;
        private SplitContainer splitMain;
        private ToolStrip toolBar;
        private ToolStripButton btnOpenLeft;
        private ToolStripTextBox txtLeftPath;
        private ToolStripSeparator sep1;
        private ToolStripButton btnOpenRight;
        private ToolStripTextBox txtRightPath;
        private ToolStripSeparator sep2;
        private ToolStripButton btnCompare;
        private ToolStripSeparator sep3;
        private ToolStripLabel lblOptions;
        private ToolStripControlHost hostSync;
        private CheckBox chkSyncSelection;
        private ToolStripControlHost hostAutoReload;
        private CheckBox chkAutoReload;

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
            btnOpenLeft = new ToolStripButton();
            txtLeftPath = new ToolStripTextBox();
            sep1 = new ToolStripSeparator();
            btnOpenRight = new ToolStripButton();
            txtRightPath = new ToolStripTextBox();
            sep2 = new ToolStripSeparator();
            btnCompare = new ToolStripButton();
            sep3 = new ToolStripSeparator();
            lblOptions = new ToolStripLabel();
            chkSyncSelection = new CheckBox();
            hostSync = new ToolStripControlHost(chkSyncSelection);
            chkAutoReload = new CheckBox();
            hostAutoReload = new ToolStripControlHost(chkAutoReload);

            ((System.ComponentModel.ISupportInitialize)splitMain).BeginInit();
            splitMain.SuspendLayout();
            SuspendLayout();

            toolBar.GripStyle = ToolStripGripStyle.Hidden;
            toolBar.ImageScalingSize = new System.Drawing.Size(24, 24);
            toolBar.Dock = DockStyle.Top;
            toolBar.Items.AddRange(new ToolStripItem[] {
                btnOpenLeft, txtLeftPath, sep1, btnOpenRight, txtRightPath, sep2, btnCompare, sep3, lblOptions, hostSync, hostAutoReload
            });

            btnOpenLeft.Text = "Open Left";
            btnOpenLeft.Click += btnOpenLeft_Click;

            txtLeftPath.AutoSize = false;
            txtLeftPath.Width = 240;
            txtLeftPath.ReadOnly = true;

            btnOpenRight.Text = "Open Right";
            btnOpenRight.Click += btnOpenRight_Click;

            txtRightPath.AutoSize = false;
            txtRightPath.Width = 240;
            txtRightPath.ReadOnly = true;

            btnCompare.Text = "Compare";
            btnCompare.Click += btnCompare_Click;

            lblOptions.Text = "Options:";

            chkSyncSelection.Text = "Sync selection";
            chkSyncSelection.Checked = true;

            chkAutoReload.Text = "Auto-reload";
            chkAutoReload.CheckedChanged += chkAutoReload_CheckedChanged;

            splitMain.Dock = DockStyle.Fill;
            splitMain.SplitterDistance = 450;
            splitMain.BorderStyle = BorderStyle.FixedSingle;

            Controls.Add(splitMain);
            Controls.Add(toolBar);
            Text = "UAssetGUI - Diff Tool";
            Width = 1200;
            Height = 700;

            splitMain.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }
    }
}


