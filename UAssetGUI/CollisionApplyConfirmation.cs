using System;
using System.Windows.Forms;

namespace UAssetGUI
{
    public partial class CollisionApplyConfirmation : Form
    {
        private readonly ApplyPlan plan;

        public CollisionApplyConfirmation(ApplyPlan plan)
        {
            this.plan = plan ?? throw new ArgumentNullException(nameof(plan));
            InitializeComponent();
            Populate(plan);
        }

        private void Populate(ApplyPlan p)
        {
            lblSourceMap.Text = p.SourceMapPath ?? "";
            lblTargetRoot.Text = p.TargetRootPath ?? "";
            lblEngineCheck.Text = "4.27 required (check deferred)";
            lvItems.Items.Clear();
            foreach (var it in p.Items)
            {
                var lvi = new ListViewItem(it.Type);
                lvi.SubItems.Add(it.AssetPath);
                lvi.SubItems.Add(it.Action);
                lvi.SubItems.Add(it.TargetFile ?? "");
                lvi.SubItems.Add(it.PreviewDiff != null ? $"Prims:{it.PreviewDiff.PrimitiveCount} Convex:{it.PreviewDiff.ConvexHullCount}" : "");
                lvItems.Items.Add(lvi);
            }
            lblTotals.Text = $"Total: {p.Items.Count}";
            btnConfirm.Enabled = chkConfirm.Checked;
        }

        private void chkConfirm_CheckedChanged(object sender, EventArgs e)
        {
            btnConfirm.Enabled = chkConfirm.Checked;
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}


