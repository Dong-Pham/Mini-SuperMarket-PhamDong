using System.Net.Http.Json;

namespace MiniSupermarket.WinForms
{
    public partial class FormPOS : Form
    {
        private readonly List<CartItemDto> _cart = new();
        private bool _checkoutInProgress;
        private bool _barcodeLookupInProgress;

        public FormPOS()
        {
            InitializeComponent();
            SetupCartGrid();
        }

        private void SetupCartGrid()
        {
            dgvCart.AutoGenerateColumns = false;
            dgvCart.Columns.Clear();
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ProductId", HeaderText = "Mã SP", Width = 80 });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ProductName", HeaderText = "Tên Sản Phẩm", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "UnitPrice", HeaderText = "Đơn Giá", Width = 110 });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Quantity", HeaderText = "SL", Width = 70 });
            dgvCart.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TotalPrice", HeaderText = "Thành Tiền", Width = 120 });
        }

        private async void txtBarcode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            string barcode = txtBarcode.Text.Trim();
            if (_barcodeLookupInProgress || _checkoutInProgress || barcode.Length == 0) return;
            txtBarcode.Clear();
            _barcodeLookupInProgress = true;
            try
            {
                await AddProductToCartAsync(barcode);
            }
            finally
            {
                _barcodeLookupInProgress = false;
            }
        }

        private async void txtCustomerPhone_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            string phone = txtCustomerPhone.Text.Trim();
            if (phone.Length == 0) return;

            try
            {
                var customers = await ApiClientService.Client.GetFromJsonAsync<List<PosCustomer>>(
                    $"customers/search?keyword={Uri.EscapeDataString(phone)}");
                if (IsDisposed || txtCustomerPhone.Text.Trim() != phone) return;
                var customer = customers?.FirstOrDefault(item => item.PhoneNumber == phone);
                lblCustomerName.Text = customer == null
                    ? "Không tìm thấy thành viên"
                    : $"{customer.CustomerName} · {customer.MembershipRank}";
            }
            catch (Exception)
            {
                if (!IsDisposed && txtCustomerPhone.Text.Trim() == phone)
                    lblCustomerName.Text = "Không tra cứu được thành viên";
            }
        }

        private async Task AddProductToCartAsync(string barcode)
        {
            try
            {
                var product = await ApiClientService.Client
                    .GetFromJsonAsync<ProductDto>($"products/barcode/{Uri.EscapeDataString(barcode)}");
                if (IsDisposed) return;
                if (product == null)
                {
                    MessageBox.Show("Không tìm thấy sản phẩm có mã vạch này!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                var item = _cart.FirstOrDefault(entry => entry.ProductId == product.ProductId);
                if (item != null) item.Quantity++;
                else _cart.Add(new CartItemDto { ProductId = product.ProductId, ProductName = product.ProductName, UnitPrice = product.Price, Quantity = 1 });
                UpdateCartDisplay();
            }
            catch (Exception ex)
            {
                if (!IsDisposed)
                    MessageBox.Show("Không tra cứu được sản phẩm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateCartDisplay()
        {
            dgvCart.DataSource = null;
            dgvCart.DataSource = _cart;
            lblTotalAmount.Text = $"{_cart.Sum(item => item.TotalPrice):N0} đ";
            CalculateChange();
        }

        private void txtCashReceived_TextChanged(object sender, EventArgs e) => CalculateChange();

        private void CalculateChange()
        {
            decimal total = _cart.Sum(item => item.TotalPrice);
            if (decimal.TryParse(txtCashReceived.Text, out decimal cash))
            {
                decimal change = cash - total;
                lblChange.Text = change >= 0 ? $"{change:N0} đ" : "Chưa đủ tiền!";
                lblChange.ForeColor = change >= 0 ? Color.Black : Color.Red;
            }
            else lblChange.Text = "0 đ";
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData != Keys.F9) return base.ProcessCmdKey(ref msg, keyData);
            btnCheckout.PerformClick();
            return true;
        }

        private async void btnCheckout_Click(object sender, EventArgs e)
        {
            if (_checkoutInProgress || _barcodeLookupInProgress) return;
            if (_cart.Count == 0)
            {
                MessageBox.Show("Giỏ hàng đang trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!decimal.TryParse(txtCashReceived.Text, out decimal cash) || cash < _cart.Sum(item => item.TotalPrice))
            {
                MessageBox.Show("Nhập đủ số tiền khách đưa trước khi thanh toán.", "Thanh toán",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCashReceived.Focus();
                return;
            }

            var request = new
            {
                CashReceived = cash,
                CustomerPhone = txtCustomerPhone.Text.Trim(),
                Items = _cart.Select(item => new { item.ProductId, item.Quantity }).ToList()
            };
            _checkoutInProgress = true;
            btnCheckout.Enabled = btnClearCart.Enabled = false;
            try
            {
                using var response = await ApiClientService.Client.PostAsJsonAsync("orders/checkout", request);
                if (IsDisposed) return;
                if (!response.IsSuccessStatusCode)
                {
                    string detail = await response.Content.ReadAsStringAsync();
                    MessageBox.Show("Thanh toán thất bại: " + detail, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                MessageBox.Show("Thanh toán thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _cart.Clear();
                UpdateCartDisplay();
                txtCashReceived.Clear();
                txtCustomerPhone.Clear();
                lblCustomerName.Text = "Khách vãng lai";
            }
            catch (HttpRequestException ex)
            {
                if (!IsDisposed)
                    MessageBox.Show("Không nhận được kết quả thanh toán: " + ex.Message, "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (TaskCanceledException)
            {
                if (!IsDisposed)
                    MessageBox.Show("Máy chủ phản hồi quá chậm. Hãy kiểm tra hóa đơn trước khi thử lại.", "Thanh toán",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                _checkoutInProgress = false;
                if (!IsDisposed) btnCheckout.Enabled = btnClearCart.Enabled = true;
            }
        }

        private sealed record PosCustomer(string CustomerName, string PhoneNumber, string MembershipRank);

        private void btnClearCart_Click(object sender, EventArgs e)
        {
            _cart.Clear();
            UpdateCartDisplay();
        }
    }

    public class CartItemDto
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public decimal TotalPrice => UnitPrice * Quantity;
    }

    public class ProductDto
    {
        public int ProductId { get; set; }
        public string Barcode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
    }
}
