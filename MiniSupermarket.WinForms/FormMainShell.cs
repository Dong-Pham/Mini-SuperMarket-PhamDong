namespace MiniSupermarket.WinForms
{
    public partial class FormMainShell : Form
    {
        private Form? _activeForm;

        public FormMainShell()
        {
            InitializeComponent();
        }

        private void FormMainShell_Load(object sender, EventArgs e)
        {
            lblUserInfo.Text = $"Nhân viên: {SessionManager.CurrentUsername} | Vai trò: [{SessionManager.CurrentRole}]";
            ApplyRolePermissions(SessionManager.CurrentRole);
            OpenDefaultScreenByRole(SessionManager.CurrentRole);
        }

        private void OpenChildForm(Form childForm, string screenTitle, Button senderButton)
        {
            if (_activeForm != null)
            {
                _activeForm.Close();
                _activeForm.Dispose();
            }

            HighlightActiveButton(senderButton);
            _activeForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            panelMainContent.Controls.Clear();
            panelMainContent.Controls.Add(childForm);
            panelMainContent.Tag = childForm;
            lblTitle.Text = screenTitle;
            childForm.BringToFront();
            childForm.Show();
        }

        private void HighlightActiveButton(Button activeButton)
        {
            foreach (Control ctrl in panelSidebar.Controls)
            {
                if (ctrl is Button btn && btn != btnLogout)
                    btn.BackColor = panelSidebar.BackColor;
            }
            activeButton.BackColor = Color.FromArgb(24, 106, 80);
        }

        private void ApplyRolePermissions(string role)
        {
            switch (role.ToUpperInvariant())
            {
                case "ADMIN":
                    btnPOS.Visible = btnCategory.Visible = btnProduct.Visible = true;
                    btnOrders.Visible = true;
                    btnCustomer.Visible = btnReports.Visible = btnUserManage.Visible = true;
                    break;
                case "CASHIER":
                    btnPOS.Visible = btnCustomer.Visible = btnProduct.Visible = btnOrders.Visible = true;
                    btnProduct.Text = "📦 Xem sản phẩm";
                    btnCategory.Visible = btnReports.Visible = btnUserManage.Visible = false;
                    break;
                case "WAREHOUSE":
                    btnCategory.Visible = btnProduct.Visible = true;
                    btnPOS.Visible = btnCustomer.Visible = btnOrders.Visible = btnReports.Visible = btnUserManage.Visible = false;
                    break;
                default:
                    MessageBox.Show("Tài khoản chưa được cấp quyền hạn hợp lệ!", "Cảnh báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    Close();
                    break;
            }
        }

        private void OpenDefaultScreenByRole(string role)
        {
            switch (role.ToUpperInvariant())
            {
                case "ADMIN":
                    OpenChildForm(new FormCategoryManagement(), "QUẢN LÝ DANH MỤC NHÓM HÀNG", btnCategory);
                    break;
                case "WAREHOUSE":
                    OpenChildForm(new FormProductManagement(), "QUẢN LÝ THÔNG TIN SẢN PHẨM & KHO HÀNG", btnProduct);
                    break;
                case "CASHIER":
                    OpenChildForm(new FormPOS(), "HỆ THỐNG QUẦY BÁN HÀNG & THU NGÂN (POS)", btnPOS);
                    break;
            }
        }

        private void btnCategory_Click(object sender, EventArgs e)
        {
            if (!IsRole("Admin", "Warehouse")) { DenyAction(); return; }
            OpenChildForm(new FormCategoryManagement(), "QUẢN LÝ DANH MỤC NHÓM HÀNG", btnCategory);
        }

        private void btnPOS_Click(object sender, EventArgs e)
        {
            if (!IsRole("Admin", "Cashier")) { DenyAction(); return; }
            OpenChildForm(new FormPOS(), "HỆ THỐNG QUẦY BÁN HÀNG & THU NGÂN (POS)", btnPOS);
        }

        private void btnProduct_Click(object sender, EventArgs e)
        {
            if (!IsRole("Admin", "Warehouse", "Cashier")) { DenyAction(); return; }
            bool viewOnly = IsRole("Cashier");
            OpenChildForm(new FormProductManagement(viewOnly),
                viewOnly ? "DANH SÁCH SẢN PHẨM" : "QUẢN LÝ THÔNG TIN SẢN PHẨM & KHO HÀNG", btnProduct);
        }

        private void btnOrders_Click(object sender, EventArgs e)
        {
            if (!IsRole("Admin", "Cashier")) { DenyAction(); return; }
            OpenChildForm(new FormOrderHistory(), "LỊCH SỬ ĐƠN HÀNG", btnOrders);
        }

        private void btnCustomer_Click(object sender, EventArgs e)
        {
            if (!IsRole("Admin", "Cashier")) { DenyAction(); return; }
            OpenChildForm(new FormCustomerManagement(), "QUẢN LÝ KHÁCH HÀNG & TÍCH ĐIỂM", btnCustomer);
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            if (!IsRole("Admin"))
            {
                DenyAction("Bạn không có quyền xem dữ liệu tài chính của siêu thị!");
                return;
            }
            OpenChildForm(new FormQuickReport(), "BÁO CÁO DOANH THU & HIỆU SUẤT", btnReports);
        }

        private void btnUserManage_Click(object sender, EventArgs e)
        {
            if (!IsRole("Admin")) { DenyAction(); return; }
            OpenChildForm(new FormUserManagement(), "QUẢN TRỊ TÀI KHOẢN VÀ PHÂN QUYỀN HỆ THỐNG", btnUserManage);
        }

        private bool IsRole(params string[] roles) =>
            roles.Any(role => string.Equals(role, SessionManager.CurrentRole, StringComparison.OrdinalIgnoreCase));

        private void DenyAction(string message = "Bạn không có quyền truy cập chức năng này!") =>
            MessageBox.Show(message, "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);

        private void btnLogout_Click(object sender, EventArgs e)
        {
            var confirm = MessageBox.Show("Bạn có chắc chắn muốn đăng xuất phiên làm việc?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            SessionManager.JwtToken = string.Empty;
            SessionManager.CurrentUsername = string.Empty;
            SessionManager.CurrentRole = string.Empty;
            Hide();
            using var login = new FormLogin();
            login.ShowDialog();
            Close();
        }
    }
}
