using System.Net.Http.Json;

namespace MiniSupermarket.WinForms
{
    public partial class FormQuickReport : Form
    {
        public FormQuickReport()
        {
            InitializeComponent();
        }

        private async void btnRunReport_Click(object sender, EventArgs e)
        {
            if (!string.Equals(SessionManager.CurrentRole, "Admin", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Bạn không có quyền xem dữ liệu tài chính của siêu thị!", "Từ chối",
                    MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }
            try
            {
                string date = dtpReportDate.Value.ToString("yyyy-MM-dd");
                var result = await ApiClientService.Client
                    .GetFromJsonAsync<QuickReportDto>($"orders/quick-report?date={date}");
                if (result == null) return;
                lblTotalOrders.Text = result.TotalOrders.ToString("N0");
                lblTotalRevenue.Text = $"{result.TotalRevenue:N0} đ";
                lblBestSeller.Text = result.BestSeller;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể tải báo cáo: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    public class QuickReportDto
    {
        public int TotalOrders { get; set; }
        public decimal TotalRevenue { get; set; }
        public string BestSeller { get; set; } = "";
    }
}
