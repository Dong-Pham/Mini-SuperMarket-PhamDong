namespace MiniSupermarket.WinForms
{
    partial class FormUserManagement
    {
        private DataGridView dgvUsers = null!;
        private TextBox txtUsername = null!;
        private TextBox txtFullName = null!;
        private TextBox txtPassword = null!;
        private ComboBox cboRole = null!;
        private Button btnAddUser = null!;
        private Button btnResetPassword = null!;
        private Button btnToggleLock = null!;

        private void InitializeComponent()
        {
            dgvUsers = new DataGridView();
            txtUsername = new TextBox();
            txtFullName = new TextBox();
            txtPassword = new TextBox();
            cboRole = new ComboBox();
            btnAddUser = new Button();
            btnResetPassword = new Button();
            btnToggleLock = new Button();
            SuspendLayout();

            dgvUsers.Location = new Point(20, 20);
            dgvUsers.Size = new Size(700, 400);
            dgvUsers.AllowUserToAddRows = false;
            dgvUsers.ReadOnly = true;
            dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUsers.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Bottom;
            dgvUsers.CellClick += dgvUsers_CellClick;

            int x = 740;
            txtUsername.Location = new Point(x, 40); txtUsername.Size = new Size(250, 23);
            txtFullName.Location = new Point(x, 90); txtFullName.Size = new Size(250, 23);
            txtPassword.Location = new Point(x, 140); txtPassword.Size = new Size(250, 23); txtPassword.UseSystemPasswordChar = true;
            cboRole.Location = new Point(x, 190); cboRole.Size = new Size(250, 23); cboRole.DropDownStyle = ComboBoxStyle.DropDownList;
            btnAddUser.Text = "Thêm tài khoản"; btnAddUser.Location = new Point(x, 240); btnAddUser.Size = new Size(250, 36); btnAddUser.Click += btnAddUser_Click;
            btnResetPassword.Text = "Đặt lại mật khẩu"; btnResetPassword.Location = new Point(x, 290); btnResetPassword.Size = new Size(250, 36); btnResetPassword.Click += btnResetPassword_Click;
            btnToggleLock.Text = "Khóa/Mở khóa"; btnToggleLock.Location = new Point(x, 340); btnToggleLock.Size = new Size(250, 36); btnToggleLock.Click += btnToggleLock_Click;

            Controls.Add(dgvUsers); Controls.Add(txtUsername); Controls.Add(txtFullName);
            Controls.Add(txtPassword); Controls.Add(cboRole); Controls.Add(btnAddUser);
            Controls.Add(btnResetPassword); Controls.Add(btnToggleLock);
            Name = "FormUserManagement";
            Text = "Quản trị Tài khoản";
            Load += FormUserManagement_Load;
            ResumeLayout(false);
        }
    }
}
