using System.Net.Http.Json;

namespace MiniSupermarket.WinForms
{
    public partial class FormProductManagement : Form
    {
        public FormProductManagement()
        {
            InitializeComponent();
        }

        public FormProductManagement(bool viewOnly) : this()
        {
            if (!viewOnly) return;

            txtBarcode.ReadOnly = txtProductName.ReadOnly = true;
            nudPrice.Enabled = nudStock.Enabled = cboCategory.Enabled = false;
            btnAdd.Visible = btnUpdate.Visible = btnDelete.Visible = false;
        }

        private async void FormProductManagement_Load(object sender, EventArgs e)
        {
            await LoadCategoriesAsync();
            await LoadProductsAsync();
        }

        private async Task LoadCategoriesAsync()
        {
            try
            {
                var categories = await ApiClientService.Client.GetFromJsonAsync<List<CategoryDto>>("categories");
                cboCategory.DataSource = categories;
                cboCategory.DisplayMember = "CategoryName";
                cboCategory.ValueMember = "CategoryId";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi nạp danh mục: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task LoadProductsAsync()
        {
            try
            {
                var products = await ApiClientService.Client.GetFromJsonAsync<List<ProductManagementDto>>("products");
                dgvProducts.DataSource = products;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi nạp sản phẩm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvProducts.Rows[e.RowIndex];
            txtId.Text = row.Cells["ProductId"].Value?.ToString() ?? "";
            txtBarcode.Text = row.Cells["Barcode"].Value?.ToString() ?? "";
            txtProductName.Text = row.Cells["ProductName"].Value?.ToString() ?? "";
            nudPrice.Value = SafeDecimal(row.Cells["Price"].Value);
            nudStock.Value = SafeInt(row.Cells["StockQuantity"].Value);
            if (row.Cells["CategoryId"].Value != null)
                cboCategory.SelectedValue = row.Cells["CategoryId"].Value;
        }

        private async void btnLoad_Click(object sender, EventArgs e) => await LoadProductsAsync();

        private async void btnAdd_Click(object sender, EventArgs e)
        {
            if (cboCategory.SelectedValue == null) return;
            var request = new
            {
                Barcode = txtBarcode.Text.Trim(),
                ProductName = txtProductName.Text.Trim(),
                Price = nudPrice.Value,
                StockQuantity = (int)nudStock.Value,
                CategoryId = (int)cboCategory.SelectedValue
            };
            var response = await ApiClientService.Client.PostAsJsonAsync("products", request);
            if (response.IsSuccessStatusCode)
            {
                MessageBox.Show("Thêm mới sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadProductsAsync();
                ClearInputs();
            }
            else MessageBox.Show(await response.Content.ReadAsStringAsync(), "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id) || cboCategory.SelectedValue == null) return;
            var request = new
            {
                ProductId = id,
                Barcode = txtBarcode.Text.Trim(),
                ProductName = txtProductName.Text.Trim(),
                Price = nudPrice.Value,
                StockQuantity = (int)nudStock.Value,
                CategoryId = (int)cboCategory.SelectedValue
            };
            var response = await ApiClientService.Client.PutAsJsonAsync($"products/{id}", request);
            if (response.IsSuccessStatusCode)
            {
                MessageBox.Show("Cập nhật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadProductsAsync();
            }
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id)) return;
            if (MessageBox.Show($"Xác nhận xóa sản phẩm ID = {id}?", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            var response = await ApiClientService.Client.DeleteAsync($"products/{id}");
            if (response.IsSuccessStatusCode)
            {
                MessageBox.Show("Đã xóa sản phẩm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadProductsAsync();
                ClearInputs();
            }
            else MessageBox.Show(await response.Content.ReadAsStringAsync(), "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private async void btnSearch_Click(object sender, EventArgs e)
        {
            await LoadProductsAsync();
            if (dgvProducts.DataSource is List<ProductManagementDto> products)
            {
                string keyword = txtSearchBarcode.Text.Trim();
                if (!string.IsNullOrEmpty(keyword))
                    dgvProducts.DataSource = products.Where(product =>
                        product.Barcode.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                        product.ProductName.Contains(keyword, StringComparison.OrdinalIgnoreCase)).ToList();
            }
        }

        private void ClearInputs()
        {
            txtId.Clear();
            txtBarcode.Clear();
            txtProductName.Clear();
            nudPrice.Value = 0;
            nudStock.Value = 0;
        }

        private static decimal SafeDecimal(object? value) =>
            decimal.TryParse(value?.ToString(), out decimal result) ? result : 0;
        private static decimal SafeInt(object? value) =>
            int.TryParse(value?.ToString(), out int result) ? result : 0;
    }

    public class ProductManagementDto
    {
        public int ProductId { get; set; }
        public string Barcode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
    }
}
