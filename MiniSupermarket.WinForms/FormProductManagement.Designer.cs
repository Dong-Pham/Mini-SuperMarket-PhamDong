namespace MiniSupermarket.WinForms
{
    partial class FormProductManagement
    {
        private TextBox txtSearchBarcode = null!;
        private ComboBox cboFilterCategory = null!;
        private Button btnSearch = null!;
        private DataGridView dgvProducts = null!;
        private TextBox txtId = null!;
        private TextBox txtBarcode = null!;
        private TextBox txtProductName = null!;
        private NumericUpDown nudPrice = null!;
        private NumericUpDown nudStock = null!;
        private ComboBox cboCategory = null!;
        private Button btnLoad = null!;
        private Button btnAdd = null!;
        private Button btnUpdate = null!;
        private Button btnDelete = null!;

        private void InitializeComponent()
        {
            txtSearchBarcode = new TextBox();
            cboFilterCategory = new ComboBox();
            btnSearch = new Button();
            dgvProducts = new DataGridView();
            txtId = new TextBox();
            txtBarcode = new TextBox();
            txtProductName = new TextBox();
            nudPrice = new NumericUpDown();
            nudStock = new NumericUpDown();
            cboCategory = new ComboBox();
            btnLoad = new Button();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            SuspendLayout();

            txtSearchBarcode.Location = new Point(20, 20); txtSearchBarcode.Size = new Size(240, 23); txtSearchBarcode.PlaceholderText = "Tìm theo mã vạch/tên";
            cboFilterCategory.Location = new Point(270, 20); cboFilterCategory.Size = new Size(180, 23);
            btnSearch.Text = "Tìm kiếm"; btnSearch.Location = new Point(460, 18); btnSearch.Size = new Size(100, 28); btnSearch.Click += btnSearch_Click;

            dgvProducts.Location = new Point(20, 60); dgvProducts.Size = new Size(650, 480);
            dgvProducts.AllowUserToAddRows = false; dgvProducts.ReadOnly = true;
            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProducts.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            dgvProducts.CellClick += dgvProducts_CellClick;

            int x = 690;
            Label[] labels =
            {
                new Label { Text = "Mã SP", Location = new Point(x, 65) },
                new Label { Text = "Mã vạch", Location = new Point(x, 105) },
                new Label { Text = "Tên sản phẩm", Location = new Point(x, 145) },
                new Label { Text = "Đơn giá", Location = new Point(x, 185) },
                new Label { Text = "Tồn kho", Location = new Point(x, 225) },
                new Label { Text = "Nhóm hàng", Location = new Point(x, 265) }
            };
            foreach (var label in labels) { label.AutoSize = true; Controls.Add(label); }
            txtId.Location = new Point(x + 90, 62); txtId.Size = new Size(180, 23); txtId.ReadOnly = true;
            txtBarcode.Location = new Point(x + 90, 102); txtBarcode.Size = new Size(180, 23);
            txtProductName.Location = new Point(x + 90, 142); txtProductName.Size = new Size(180, 23);
            nudPrice.Location = new Point(x + 90, 182); nudPrice.Size = new Size(180, 23); nudPrice.Maximum = 999999999;
            nudStock.Location = new Point(x + 90, 222); nudStock.Size = new Size(180, 23); nudStock.Maximum = int.MaxValue;
            cboCategory.Location = new Point(x + 90, 262); cboCategory.Size = new Size(180, 23); cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;

            btnLoad.Text = "Tải lại"; btnLoad.Location = new Point(x + 90, 310); btnLoad.Size = new Size(85, 32); btnLoad.Click += btnLoad_Click;
            btnAdd.Text = "Thêm"; btnAdd.Location = new Point(x + 185, 310); btnAdd.Size = new Size(85, 32); btnAdd.Click += btnAdd_Click;
            btnUpdate.Text = "Cập nhật"; btnUpdate.Location = new Point(x + 90, 350); btnUpdate.Size = new Size(85, 32); btnUpdate.Click += btnUpdate_Click;
            btnDelete.Text = "Xóa"; btnDelete.Location = new Point(x + 185, 350); btnDelete.Size = new Size(85, 32); btnDelete.Click += btnDelete_Click;

            Controls.Add(txtSearchBarcode); Controls.Add(cboFilterCategory); Controls.Add(btnSearch); Controls.Add(dgvProducts);
            Controls.Add(txtId); Controls.Add(txtBarcode); Controls.Add(txtProductName); Controls.Add(nudPrice);
            Controls.Add(nudStock); Controls.Add(cboCategory); Controls.Add(btnLoad); Controls.Add(btnAdd); Controls.Add(btnUpdate); Controls.Add(btnDelete);
            Name = "FormProductManagement";
            Text = "Quản lý Sản phẩm";
            Load += FormProductManagement_Load;
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
