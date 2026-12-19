using System.Globalization;
using System.Net.Http.Json;

namespace MiniSupermarket.WinForms
{
    public sealed class FormOrderHistory : Form
    {
        private readonly DateTimePicker _datePicker = new() { Format = DateTimePickerFormat.Short, Width = 120 };
        private readonly Button _loadButton = new() { Text = "Xem đơn hàng", AutoSize = true };
        private readonly Label _status = new() { AutoSize = true, Margin = new Padding(12, 8, 0, 0) };
        private readonly DataGridView _orders = new()
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AutoGenerateColumns = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            RowHeadersVisible = false
        };

        public FormOrderHistory()
        {
            var toolbar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 42, WrapContents = false };
            toolbar.Controls.Add(new Label { Text = "Ngày bán", AutoSize = true, Margin = new Padding(0, 8, 4, 0) });
            toolbar.Controls.Add(_datePicker);
            toolbar.Controls.Add(_loadButton);
            toolbar.Controls.Add(_status);

            _orders.Columns.Add(CreateColumn(nameof(OrderSummary.OrderCode), "Mã đơn hàng", 180));
            _orders.Columns.Add(CreateColumn(nameof(OrderSummary.CreatedDate), "Thời gian", 110, "dd/MM/yyyy HH:mm"));
            _orders.Columns.Add(CreateColumn(nameof(OrderSummary.CashierUsername), "Thu ngân", 90));
            _orders.Columns.Add(CreateColumn(nameof(OrderSummary.TotalItems), "Số lượng", 60, "N0"));
            _orders.Columns.Add(CreateColumn(nameof(OrderSummary.FinalAmount), "Tổng tiền (đ)", 90, "N0"));

            Padding = new Padding(12);
            Controls.Add(_orders);
            Controls.Add(toolbar);
            Load += async (_, _) => await LoadOrdersAsync();
            _loadButton.Click += async (_, _) => await LoadOrdersAsync();
            _datePicker.ValueChanged += async (_, _) => await LoadOrdersAsync();
        }

        private async Task LoadOrdersAsync()
        {
            _datePicker.Enabled = _loadButton.Enabled = false;
            _orders.DataSource = null;
            _status.Text = "Đang tải…";

            try
            {
                string date = _datePicker.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                var orders = await ApiClientService.Client.GetFromJsonAsync<List<OrderSummary>>($"orders?date={date}");
                if (IsDisposed) return;

                _orders.DataSource = orders;
                _status.Text = orders is { Count: > 0 } ? $"{orders.Count:N0} đơn hàng" : "Không có đơn hàng";
            }
            catch (Exception ex)
            {
                if (IsDisposed) return;
                _status.Text = "Tải đơn hàng thất bại";
                MessageBox.Show(this, "Không thể tải đơn hàng: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (!IsDisposed)
                    _datePicker.Enabled = _loadButton.Enabled = true;
            }
        }

        private static DataGridViewTextBoxColumn CreateColumn(string property, string header, float weight, string format = "") =>
            new()
            {
                DataPropertyName = property,
                HeaderText = header,
                FillWeight = weight,
                DefaultCellStyle = new DataGridViewCellStyle { Format = format }
            };

        private sealed class OrderSummary
        {
            public string OrderCode { get; set; } = string.Empty;
            public DateTime CreatedDate { get; set; }
            public string CashierUsername { get; set; } = string.Empty;
            public int TotalItems { get; set; }
            public decimal FinalAmount { get; set; }
        }
    }
}
