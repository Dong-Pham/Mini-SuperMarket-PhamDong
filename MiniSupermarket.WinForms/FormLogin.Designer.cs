namespace MiniSupermarket.WinForms
{
    partial class FormLogin
    {
        private Label lblTitle = null!;
        private TextBox txtUser = null!;
        private TextBox txtPass = null!;
        private CheckBox chkShowPassword = null!;
        private Button btnLogin = null!;
        private Label lblStatus = null!;

        private void InitializeComponent()
        {
            var forest = Color.FromArgb(18, 48, 42);
            var green = Color.FromArgb(24, 106, 80);
            var muted = Color.FromArgb(74, 96, 88);
            var fieldColor = Color.FromArgb(238, 245, 241);

            var brandPanel = new Panel
            {
                Location = Point.Empty,
                Size = new Size(280, 436),
                BackColor = forest
            };
            var brandIcon = new Label
            {
                Location = new Point(30, 72),
                Size = new Size(56, 56),
                BackColor = Color.FromArgb(240, 192, 108),
                ForeColor = forest,
                Font = new Font("Segoe UI Emoji", 21F),
                TextAlign = ContentAlignment.MiddleCenter,
                Text = "🛒"
            };
            var brandCategory = new Label
            {
                Location = new Point(28, 151),
                Size = new Size(224, 25),
                ForeColor = Color.FromArgb(240, 192, 108),
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                Text = "Bách hóa Tổng hợp"
            };
            var brandName = new Label
            {
                Location = new Point(26, 176),
                Size = new Size(228, 58),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 30F, FontStyle.Bold),
                Text = "Thiên Ân"
            };
            var brandDescription = new Label
            {
                Location = new Point(28, 253),
                Size = new Size(224, 126),
                ForeColor = Color.FromArgb(215, 232, 223),
                Font = new Font("Segoe UI", 11F),
                Text = "Phát triển Hệ thống Quản lý Bán lẻ và Theo dõi Hàng tồn kho theo thời gian thực"
            };
            brandPanel.Controls.AddRange(new Control[] { brandIcon, brandCategory, brandName, brandDescription });

            lblTitle = new Label
            {
                Location = new Point(318, 42),
                AutoSize = true,
                Font = new Font("Segoe UI", 23F, FontStyle.Bold),
                ForeColor = forest,
                Text = "Đăng nhập"
            };

            var lblUser = new Label
            {
                Location = new Point(322, 108),
                AutoSize = true,
                ForeColor = forest,
                Text = "Tài khoản",
                TabIndex = 0
            };
            txtUser = new TextBox
            {
                Location = new Point(334, 144),
                Width = 322,
                BackColor = fieldColor,
                ForeColor = forest,
                BorderStyle = BorderStyle.None,
                AccessibleName = "Tài khoản",
                PlaceholderText = "Nhập tên tài khoản",
                TabIndex = 1
            };
            var lblPass = new Label
            {
                Location = new Point(322, 189),
                AutoSize = true,
                ForeColor = forest,
                Text = "Mật khẩu",
                TabIndex = 2
            };
            txtPass = new TextBox
            {
                Location = new Point(334, 225),
                Width = 322,
                BackColor = fieldColor,
                ForeColor = forest,
                BorderStyle = BorderStyle.None,
                AccessibleName = "Mật khẩu",
                UseSystemPasswordChar = true,
                TabIndex = 3
            };
            chkShowPassword = new CheckBox
            {
                Location = new Point(322, 267),
                AutoSize = true,
                Text = "Hiện mật khẩu",
                ForeColor = muted,
                TabIndex = 4
            };
            chkShowPassword.CheckedChanged += (_, _) => txtPass.UseSystemPasswordChar = !chkShowPassword.Checked;

            btnLogin = new Button
            {
                Location = new Point(322, 307),
                Size = new Size(346, 46),
                FlatStyle = FlatStyle.Flat,
                BackColor = green,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                Text = "Đăng nhập",
                TabIndex = 5
            };
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.Click += btnLogin_Click;

            lblStatus = new Label
            {
                Location = new Point(322, 365),
                Size = new Size(346, 52),
                ForeColor = Color.FromArgb(165, 38, 44),
                AccessibleName = "Trạng thái đăng nhập"
            };

            SuspendLayout();
            AcceptButton = btnLogin;
            Font = new Font("Segoe UI", 10F);
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(710, 436);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FormLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Đăng nhập - Bách hóa Tổng hợp Thiên Ân";
            Controls.AddRange(new Control[]
            {
                brandPanel, lblTitle, lblUser, txtUser, lblPass, txtPass, chkShowPassword, btnLogin, lblStatus
            });
            Controls.Add(new Panel { Bounds = new Rectangle(322, 134, 346, 42), BackColor = fieldColor });
            Controls.Add(new Panel { Bounds = new Rectangle(322, 215, 346, 42), BackColor = fieldColor });
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
