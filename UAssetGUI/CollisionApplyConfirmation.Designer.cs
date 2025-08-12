using System.Windows.Forms;

namespace UAssetGUI
{
    partial class CollisionApplyConfirmation
    {
        private System.ComponentModel.IContainer components = null;
        private Label label1;
        private Label lblSourceMap;
        private Label label2;
        private Label lblTargetRoot;
        private Label label3;
        private Label lblEngineCheck;
        private ListView lvItems;
        private ColumnHeader chType;
        private ColumnHeader chAssetPath;
        private ColumnHeader chAction;
        private ColumnHeader chTargetPath;
        private ColumnHeader chPreview;
        private Label lblTotals;
        private CheckBox chkConfirm;
        private Button btnConfirm;
        private Button btnCancel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            label1 = new Label();
            lblSourceMap = new Label();
            label2 = new Label();
            lblTargetRoot = new Label();
            label3 = new Label();
            lblEngineCheck = new Label();
            lvItems = new ListView();
            chType = new ColumnHeader();
            chAssetPath = new ColumnHeader();
            chAction = new ColumnHeader();
            chTargetPath = new ColumnHeader();
            chPreview = new ColumnHeader();
            lblTotals = new Label();
            chkConfirm = new CheckBox();
            btnConfirm = new Button();
            btnCancel = new Button();

            SuspendLayout();
            Text = "Apply Confirmation";
            Width = 900;
            Height = 600;

            label1.Text = "Source:"; label1.Left = 12; label1.Top = 12; label1.AutoSize = true;
            lblSourceMap.Text = ""; lblSourceMap.Left = 70; lblSourceMap.Top = 12; lblSourceMap.AutoSize = true;

            label2.Text = "Target Root:"; label2.Left = 12; label2.Top = 34; label2.AutoSize = true;
            lblTargetRoot.Text = ""; lblTargetRoot.Left = 90; lblTargetRoot.Top = 34; lblTargetRoot.AutoSize = true;

            label3.Text = "Engine:"; label3.Left = 12; label3.Top = 56; label3.AutoSize = true;
            lblEngineCheck.Text = ""; lblEngineCheck.Left = 70; lblEngineCheck.Top = 56; lblEngineCheck.AutoSize = true;

            lvItems.Left = 12; lvItems.Top = 84; lvItems.Width = 860; lvItems.Height = 400; lvItems.View = View.Details; lvItems.FullRowSelect = true;
            lvItems.Columns.AddRange(new ColumnHeader[] { chType, chAssetPath, chAction, chTargetPath, chPreview });
            chType.Text = "AssetType"; chType.Width = 100;
            chAssetPath.Text = "AssetPath"; chAssetPath.Width = 360;
            chAction.Text = "Action"; chAction.Width = 120;
            chTargetPath.Text = "TargetPath"; chTargetPath.Width = 180;
            chPreview.Text = "PreviewDiff"; chPreview.Width = 100;

            lblTotals.Text = "Total: 0"; lblTotals.Left = 12; lblTotals.Top = 492; lblTotals.AutoSize = true;

            chkConfirm.Text = "I confirm"; chkConfirm.Left = 12; chkConfirm.Top = 520; chkConfirm.CheckedChanged += chkConfirm_CheckedChanged;

            btnConfirm.Text = "Confirm"; btnConfirm.Left = 700; btnConfirm.Top = 516; btnConfirm.Enabled = false; btnConfirm.Click += btnConfirm_Click;
            btnCancel.Text = "Cancel"; btnCancel.Left = 790; btnCancel.Top = 516; btnCancel.Click += btnCancel_Click;

            Controls.Add(label1);
            Controls.Add(lblSourceMap);
            Controls.Add(label2);
            Controls.Add(lblTargetRoot);
            Controls.Add(label3);
            Controls.Add(lblEngineCheck);
            Controls.Add(lvItems);
            Controls.Add(lblTotals);
            Controls.Add(chkConfirm);
            Controls.Add(btnConfirm);
            Controls.Add(btnCancel);
            ResumeLayout(false);
            PerformLayout();
        }
    }
}


