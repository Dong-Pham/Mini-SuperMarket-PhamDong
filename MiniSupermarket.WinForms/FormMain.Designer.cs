namespace MiniSupermarket.WinForms
{
    partial class FormMain
    {
        private System.ComponentModel.IContainer? components = null;
        private Label lblTitle = null!;
        private Button btnCategories = null!;
        private Button btnCustomers = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle = new Label();
            btnCategories = new Button();
            btnCustomers = new Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = false;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.Location = new Point(20, 24);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(380, 40);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "HỆ THỐNG QUẢN LÝ SIÊU THỊ MINI";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnCategories
            // 
            btnCategories.Font = new Font("Segoe UI", 11F);
            btnCategories.Location = new Point(60, 90);
            btnCategories.Name = "btnCategories";
            btnCategories.Size = new Size(300, 50);
            btnCategories.TabIndex = 1;
            btnCategories.Text = "Quản lý Nhóm hàng (Categories)";
            btnCategories.UseVisualStyleBackColor = true;
            btnCategories.Click += btnCategories_Click;
            // 
            // btnCustomers
            // 
            btnCustomers.Font = new Font("Segoe UI", 11F);
            btnCustomers.Location = new Point(60, 160);
            btnCustomers.Name = "btnCustomers";
            btnCustomers.Size = new Size(300, 50);
            btnCustomers.TabIndex = 2;
            btnCustomers.Text = "Quản lý Khách hàng (Customers)";
            btnCustomers.UseVisualStyleBackColor = true;
            btnCustomers.Click += btnCustomers_Click;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(420, 250);
            Controls.Add(btnCustomers);
            Controls.Add(btnCategories);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Mini Supermarket - Trang chủ";
            ResumeLayout(false);
        }
    }
}
