namespace MiniSupermarket.WinForms
{
    partial class FormPOS
    {
        private TextBox txtBarcode = null!;
        private TextBox txtCustomerPhone = null!;
        private TextBox txtCashReceived = null!;
        private Label lblCustomerName = null!;
        private Label lblTotalAmount = null!;
        private Label lblChange = null!;
        private Button btnCheckout = null!;
        private Button btnClearCart = null!;
        private DataGridView dgvCart = null!;

        private void InitializeComponent()
        {
            txtBarcode = new TextBox();
            txtCustomerPhone = new TextBox();
            txtCashReceived = new TextBox();
            lblCustomerName = new Label();
            lblTotalAmount = new Label();
            lblChange = new Label();
            btnCheckout = new Button();
            btnClearCart = new Button();
            dgvCart = new DataGridView();
            SuspendLayout();

            dgvCart.Location = new Point(20, 60);
            dgvCart.Size = new Size(700, 520);
            dgvCart.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvCart.AllowUserToAddRows = false;
            dgvCart.ReadOnly = true;
            dgvCart.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            txtBarcode.Location = new Point(20, 20);
            txtBarcode.Size = new Size(300, 23);
            txtBarcode.PlaceholderText = "Quét mã vạch rồi nhấn Enter";
            txtBarcode.KeyDown += txtBarcode_KeyDown;

            txtCustomerPhone.Location = new Point(760, 60);
            txtCustomerPhone.Size = new Size(240, 23);
            txtCustomerPhone.PlaceholderText = "Số điện thoại khách hàng (Enter)";
            txtCustomerPhone.KeyDown += txtCustomerPhone_KeyDown;
            txtCustomerPhone.TextChanged += (_, _) => lblCustomerName.Text =
                string.IsNullOrWhiteSpace(txtCustomerPhone.Text) ? "Khách vãng lai" : "Nhấn Enter để tra cứu";
            lblCustomerName.Text = "Khách vãng lai";
            lblCustomerName.Location = new Point(760, 95);
            lblCustomerName.Size = new Size(240, 30);
            lblCustomerName.Font = new Font("Segoe UI", 11F, FontStyle.Bold);

            lblTotalAmount.Text = "0 đ";
            lblTotalAmount.Location = new Point(760, 150);
            lblTotalAmount.Size = new Size(240, 50);
            lblTotalAmount.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblTotalAmount.ForeColor = Color.DarkRed;

            txtCashReceived.Location = new Point(760, 220);
            txtCashReceived.Size = new Size(240, 23);
            txtCashReceived.PlaceholderText = "Tiền khách đưa";
            txtCashReceived.TextChanged += txtCashReceived_TextChanged;
            lblChange.Text = "0 đ";
            lblChange.Location = new Point(760, 250);
            lblChange.Size = new Size(240, 30);
            lblChange.Font = new Font("Segoe UI", 14F, FontStyle.Bold);

            btnCheckout.Text = "THANH TOÁN (F9)";
            btnCheckout.Location = new Point(760, 320);
            btnCheckout.Size = new Size(240, 50);
            btnCheckout.BackColor = Color.FromArgb(35, 150, 70);
            btnCheckout.ForeColor = Color.White;
            btnCheckout.Click += btnCheckout_Click;

            btnClearCart.Text = "HỦY GIỎ HÀNG";
            btnClearCart.Location = new Point(760, 380);
            btnClearCart.Size = new Size(240, 50);
            btnClearCart.BackColor = Color.IndianRed;
            btnClearCart.ForeColor = Color.White;
            btnClearCart.Click += btnClearCart_Click;

            Controls.Add(dgvCart);
            Controls.Add(txtBarcode);
            Controls.Add(txtCustomerPhone);
            Controls.Add(lblCustomerName);
            Controls.Add(lblTotalAmount);
            Controls.Add(txtCashReceived);
            Controls.Add(lblChange);
            Controls.Add(btnCheckout);
            Controls.Add(btnClearCart);
            ClientSize = new Size(1050, 660);
            Name = "FormPOS";
            Text = "POS";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
