using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace MiniSupermarket.WinForms
{
    public partial class FormLogin : Form
    {
        private static readonly HttpClient _client = new()
        {
            BaseAddress = new Uri("https://localhost:7138/api/"),
            Timeout = TimeSpan.FromSeconds(15)
        };

        public FormLogin()
        {
            InitializeComponent();
            ActiveControl = txtUser;
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUser.Text.Trim();
            string password = txtPass.Text.Trim();

            if (username.Length == 0 || password.Length == 0)
            {
                lblStatus.Text = "Vui lòng nhập tài khoản và mật khẩu.";
                (username.Length == 0 ? txtUser : txtPass).Focus();
                return;
            }

            lblStatus.Text = string.Empty;
            btnLogin.Text = "Đang đăng nhập…";
            btnLogin.Enabled = txtUser.Enabled = txtPass.Enabled = chkShowPassword.Enabled = false;

            LoginResult? session = null;
            try
            {
                using var response = await _client.PostAsJsonAsync("auth/login", new { Username = username, Password = password });
                if (IsDisposed) return;

                if (response.StatusCode == HttpStatusCode.Unauthorized)
                {
                    lblStatus.Text = "Sai tài khoản hoặc mật khẩu.";
                    return;
                }

                if (!response.IsSuccessStatusCode)
                {
                    lblStatus.Text = $"Máy chủ báo lỗi (HTTP {(int)response.StatusCode}).";
                    return;
                }

                session = await response.Content.ReadFromJsonAsync<LoginResult>();
                if (IsDisposed) return;

                if (string.IsNullOrWhiteSpace(session?.Token) || string.IsNullOrWhiteSpace(session.Role))
                {
                    lblStatus.Text = "Máy chủ trả về phiên đăng nhập không hợp lệ.";
                    return;
                }
            }
            catch (HttpRequestException ex)
            {
                if (!IsDisposed)
                {
                    lblStatus.Text = ex.HttpRequestError == HttpRequestError.SecureConnectionError
                        ? "Không thiết lập được HTTPS. Hãy kiểm tra chứng chỉ của API."
                        : "Không kết nối được máy chủ. Hãy kiểm tra API đang chạy.";
                }
                return;
            }
            catch (OperationCanceledException)
            {
                if (!IsDisposed) lblStatus.Text = "Máy chủ phản hồi quá lâu. Vui lòng thử lại.";
                return;
            }
            catch (JsonException)
            {
                if (!IsDisposed) lblStatus.Text = "Máy chủ trả về dữ liệu đăng nhập không hợp lệ.";
                return;
            }
            finally
            {
                if (!IsDisposed)
                {
                    btnLogin.Text = "Đăng nhập";
                    btnLogin.Enabled = txtUser.Enabled = txtPass.Enabled = chkShowPassword.Enabled = true;
                }
            }

            SessionManager.JwtToken = session.Token;
            SessionManager.CurrentRole = session.Role;
            SessionManager.CurrentUsername = session.Username ?? username;

            using var mainForm = new FormMainShell();
            Hide();
            mainForm.ShowDialog();
            Close();
        }

        private sealed record LoginResult(string? Token, string? Role, string? Username);
    }
}
