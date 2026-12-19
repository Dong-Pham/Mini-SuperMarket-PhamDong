namespace MiniSupermarket.WinForms
{
    partial class FormQuickReport
    {
        private DateTimePicker dtpReportDate = null!;
        private Button btnRunReport = null!;
        private Panel pnlOrders = null!;
        private Panel pnlRevenue = null!;
        private Panel pnlBestSeller = null!;
        private Label lblTotalOrders = null!;
        private Label lblTotalRevenue = null!;
        private Label lblBestSeller = null!;

        private void InitializeComponent()
        {
            dtpReportDate = new DateTimePicker();
            btnRunReport = new Button();
            pnlOrders = new Panel();
            pnlRevenue = new Panel();
            pnlBestSeller = new Panel();
            lblTotalOrders = new Label();
            lblTotalRevenue = new Label();
            lblBestSeller = new Label();
            SuspendLayout();

            dtpReportDate.Location = new Point(30, 30); dtpReportDate.Size = new Size(250, 23);
            btnRunReport.Text = "Xem báo cáo"; btnRunReport.Location = new Point(300, 25); btnRunReport.Size = new Size(140, 34); btnRunReport.Click += btnRunReport_Click;

            CreateKpi(pnlOrders, lblTotalOrders, "Tổng số hóa đơn", Color.FromArgb(52, 152, 219), 30);
            CreateKpi(pnlRevenue, lblTotalRevenue, "Tổng doanh thu", Color.FromArgb(46, 204, 113), 280);
            CreateKpi(pnlBestSeller, lblBestSeller, "Mặt hàng bán chạy nhất", Color.FromArgb(241, 196, 15), 530);

            Controls.Add(dtpReportDate); Controls.Add(btnRunReport);
            Controls.Add(pnlOrders); Controls.Add(pnlRevenue); Controls.Add(pnlBestSeller);
            Name = "FormQuickReport";
            Text = "Báo cáo nhanh";
            ResumeLayout(false);
        }

        private void CreateKpi(Panel panel, Label value, string title, Color color, int x)
        {
            panel.Location = new Point(x, 100); panel.Size = new Size(220, 140); panel.BackColor = color;
            var titleLabel = new Label
            {
                Text = title,
                Dock = DockStyle.Top,
                Height = 45,
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold)
            };
            value.Text = "0"; value.Dock = DockStyle.Fill;
            value.ForeColor = Color.White; value.TextAlign = ContentAlignment.MiddleCenter;
            value.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            panel.Controls.Add(value); panel.Controls.Add(titleLabel);
        }
    }
}
