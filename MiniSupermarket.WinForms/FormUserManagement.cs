using System.Net.Http.Json;

namespace MiniSupermarket.WinForms
{
    public partial class FormUserManagement : Form
    {
        public FormUserManagement()
        {
            InitializeComponent();
            cboRole.Items.AddRange(new object[] { "Admin", "Cashier", "Warehouse" });
            cboRole.SelectedIndex = 1;
        }

        private async void FormUserManagement_Load(object sender, EventArgs e) => await LoadUsersAsync();

        private async Task LoadUsersAsync()
        {
            try
            {
                dgvUsers.DataSource = await ApiClientService.Client.GetFromJsonAsync<List<UserDto>>("users");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lấy danh sách tài khoản: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnAddUser_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Tên đăng nhập và mật khẩu không được trống!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var request = new
            {
                Username = txtUsername.Text.Trim(),
                Password = txtPassword.Text.Trim(),
                FullName = txtFullName.Text.Trim(),
                Role = cboRole.SelectedItem?.ToString() ?? "Cashier"
            };
            var response = await ApiClientService.Client.PostAsJsonAsync("users", request);
            if (response.IsSuccessStatusCode)
            {
                MessageBox.Show("Tạo tài khoản mới thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadUsersAsync();
                txtUsername.Clear(); txtPassword.Clear(); txtFullName.Clear();
            }
            else MessageBox.Show(await response.Content.ReadAsStringAsync(), "Thất bại", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void dgvUsers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvUsers.Rows[e.RowIndex];
            txtUsername.Text = row.Cells["Username"].Value?.ToString() ?? "";
            txtFullName.Text = row.Cells["FullName"].Value?.ToString() ?? "";
            cboRole.Text = row.Cells["Role"].Value?.ToString() ?? "Cashier";
        }

        private async void btnResetPassword_Click(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow == null) return;
            int id = Convert.ToInt32(dgvUsers.CurrentRow.Cells["UserId"].Value);
            string password = txtPassword.Text.Trim();
            if (string.IsNullOrEmpty(password))
                password = "123456";
            if (string.IsNullOrWhiteSpace(password)) return;
            var response = await ApiClientService.Client.PutAsJsonAsync($"users/{id}/password", new { Password = password });
            if (response.IsSuccessStatusCode)
                MessageBox.Show("Đã đặt lại mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private async void btnToggleLock_Click(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow == null) return;
            int id = Convert.ToInt32(dgvUsers.CurrentRow.Cells["UserId"].Value);
            var response = await ApiClientService.Client.PutAsJsonAsync($"users/{id}/toggle-lock", new { });
            if (response.IsSuccessStatusCode)
            {
                await LoadUsersAsync();
                MessageBox.Show("Đã thay đổi trạng thái tài khoản!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }

    public class UserDto
    {
        public int UserId { get; set; }
        public string Username { get; set; } = "";
        public string FullName { get; set; } = "";
        public string Role { get; set; } = "";
        public bool IsActive { get; set; }
    }
}
