namespace MiniSupermarket.WinForms
{
    partial class FormMainShell
    {
        private Panel panelSidebar = null!;
        private Panel panelTopHeader = null!;
        private Panel panelMainContent = null!;
        private Panel panelUserFooter = null!;
        private Label lblLogo = null!;
        private Label lblTitle = null!;
        private Label lblUserInfo = null!;
        private Button btnPOS = null!;
        private Button btnCategory = null!;
        private Button btnProduct = null!;
        private Button btnOrders = null!;
        private Button btnCustomer = null!;
        private Button btnReports = null!;
        private Button btnUserManage = null!;
        private Button btnLogout = null!;

        private void InitializeComponent()
        {
            panelSidebar = new Panel();
            panelTopHeader = new Panel();
            panelMainContent = new Panel();
            panelUserFooter = new Panel();
            lblLogo = new Label();
            lblTitle = new Label();
            lblUserInfo = new Label();
            btnPOS = new Button();
            btnCategory = new Button();
            btnProduct = new Button();
            btnOrders = new Button();
            btnCustomer = new Button();
            btnReports = new Button();
            btnUserManage = new Button();
            btnLogout = new Button();
            SuspendLayout();

            panelSidebar.Dock = DockStyle.Left;
            panelSidebar.Width = 230;
            panelSidebar.BackColor = Color.FromArgb(18, 48, 42);

            lblLogo.Text = "Bách hóa Tổng hợp\nThiên Ân";
            lblLogo.ForeColor = Color.White;
            lblLogo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblLogo.Dock = DockStyle.Top;
            lblLogo.Height = 86;
            lblLogo.TextAlign = ContentAlignment.MiddleCenter;

            Button[] buttons = { btnPOS, btnCategory, btnProduct, btnOrders, btnCustomer, btnReports, btnUserManage };
            string[] texts = { "🛒 Bán hàng (POS)", "📁 Quản lý Danh mục", "📦 Quản lý Sản phẩm",
                "🧾 Đơn hàng", "👥 Quản lý Khách hàng", "📊 Báo cáo Doanh thu", "🛡 Quản trị Tài khoản" };
            EventHandler[] handlers = { btnPOS_Click, btnCategory_Click, btnProduct_Click,
                btnOrders_Click, btnCustomer_Click, btnReports_Click, btnUserManage_Click };
            // WinForms docks Top controls from the last child to the first.
            for (int i = buttons.Length - 1; i >= 0; i--)
            {
                buttons[i].Text = texts[i];
                buttons[i].Dock = DockStyle.Top;
                buttons[i].Height = 45;
                buttons[i].FlatStyle = FlatStyle.Flat;
                buttons[i].FlatAppearance.BorderSize = 0;
                buttons[i].ForeColor = Color.White;
                buttons[i].BackColor = panelSidebar.BackColor;
                buttons[i].FlatAppearance.MouseOverBackColor = Color.FromArgb(24, 75, 59);
                buttons[i].TextAlign = ContentAlignment.MiddleLeft;
                buttons[i].Padding = new Padding(15, 0, 0, 0);
                buttons[i].Click += handlers[i];
                panelSidebar.Controls.Add(buttons[i]);
            }
            panelSidebar.Controls.Add(lblLogo);

            panelUserFooter.Dock = DockStyle.Bottom;
            panelUserFooter.Height = 60;
            btnLogout.Text = "🚪 Đăng xuất";
            btnLogout.Dock = DockStyle.Fill;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.ForeColor = Color.White;
            btnLogout.BackColor = panelSidebar.BackColor;
            btnLogout.FlatAppearance.MouseOverBackColor = Color.FromArgb(24, 75, 59);
            btnLogout.Click += btnLogout_Click;
            panelUserFooter.Controls.Add(btnLogout);
            panelSidebar.Controls.Add(panelUserFooter);

            panelTopHeader.Dock = DockStyle.Top;
            panelTopHeader.Height = 60;
            panelTopHeader.BackColor = Color.White;
            lblTitle.Text = "BÀN LÀM VIỆC HỆ THỐNG";
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.Location = new Point(20, 15);
            lblTitle.AutoSize = true;
            lblUserInfo.Text = "Xin chào:";
            lblUserInfo.Font = new Font("Segoe UI", 10F);
            lblUserInfo.Dock = DockStyle.Right;
            lblUserInfo.Width = 420;
            lblUserInfo.TextAlign = ContentAlignment.MiddleRight;
            lblUserInfo.Padding = new Padding(0, 0, 20, 0);
            panelTopHeader.Controls.Add(lblTitle);
            panelTopHeader.Controls.Add(lblUserInfo);

            panelMainContent.Dock = DockStyle.Fill;
            panelMainContent.BackColor = Color.FromArgb(243, 247, 244);
            Controls.Add(panelMainContent);
            Controls.Add(panelTopHeader);
            Controls.Add(panelSidebar);
            ClientSize = new Size(1280, 720);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Bách hóa Tổng hợp Thiên Ân | Quản lý bán lẻ và tồn kho";
            Load += FormMainShell_Load;
            ResumeLayout(false);
        }
    }
}
