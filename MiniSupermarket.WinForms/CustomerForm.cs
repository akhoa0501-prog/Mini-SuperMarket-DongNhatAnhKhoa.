
using System.Net.Http.Json;

namespace MiniSupermarket.WinForms;

public class CustomerForm : Form
{
    private readonly Button deleteButton;

    private readonly DataGridView grid = new()
    {
        Dock = DockStyle.Bottom,
        Height = 260,
        ReadOnly = true,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        MultiSelect = false
    };

    private readonly TextBox id = new(), name = new(), phone = new(),
        address = new(), points = new(), keyword = new();

    private readonly ComboBox rank = new()
    {
        DropDownStyle = ComboBoxStyle.DropDownList
    };

    public CustomerForm()
    {
        Text = "Quản lý khách hàng";
        Width = 1000;
        Height = 680;
        StartPosition = FormStartPosition.CenterParent;

        rank.Items.AddRange(["Chuẩn", "Bạc", "Vàng", "Bạch Kim"]);
        rank.SelectedIndex = 0;

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 290,
            ColumnCount = 2,
            RowCount = 8,
            Padding = new Padding(12)
        };

        layout.ColumnStyles.Add(
            new ColumnStyle(SizeType.Absolute, 150));

        layout.ColumnStyles.Add(
            new ColumnStyle(SizeType.Percent, 100));

        AddRow(layout, 0, "Mã khách hàng", id);
        id.ReadOnly = true;

        AddRow(layout, 1, "Họ tên", name);
        AddRow(layout, 2, "Số điện thoại", phone);
        AddRow(layout, 3, "Địa chỉ", address);
        AddRow(layout, 4, "Điểm tích lũy", points);
        AddRow(layout, 5, "Hạng thành viên", rank);
        AddRow(layout, 6, "Từ khóa tìm", keyword);

        var buttons = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill
        };

        AddButton(buttons, "Tải lại", LoadCustomers);
        AddButton(buttons, "Thêm", Add);
        AddButton(buttons, "Cập nhật", UpdateCustomer);
        deleteButton = AddButton(buttons, "Xóa", Delete);
        AddButton(buttons, "Tìm", Search);

        layout.Controls.Add(buttons, 1, 7);

        if (SessionManager.CurrentRole != "Admin")
        {
            deleteButton.Enabled = false;
            deleteButton.Text = "Xóa (Chỉ Admin)";
        }

        Controls.Add(grid);
        Controls.Add(layout);

        grid.CellClick += (_, e) =>
        {
            if (e.RowIndex >= 0)
            {
                var r = grid.Rows[e.RowIndex];

                id.Text = Val(r, "CustomerId");
                name.Text = Val(r, "CustomerName");
                phone.Text = Val(r, "PhoneNumber");
                address.Text = Val(r, "Address");
                points.Text = Val(r, "RewardPoints");
                rank.Text = Val(r, "MembershipRank");
            }
        };

        this.Load += async (_, _) =>
        {
            try
            {
                await LoadCustomers();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi tải khách hàng");
            }
        };
    }

    private static string Val(DataGridViewRow r, string col)
    {
        return r.Cells[col].Value?.ToString() ?? "";
    }

    private static void AddRow(
        TableLayoutPanel p,
        int row,
        string label,
        Control control)
    {
        p.Controls.Add(
            new Label
            {
                Text = label,
                TextAlign = ContentAlignment.MiddleLeft,
                Dock = DockStyle.Fill
            },
            0,
            row
        );

        control.Dock = DockStyle.Fill;
        p.Controls.Add(control, 1, row);
    }

    private static Button AddButton(
        FlowLayoutPanel p,
        string text,
        Func<Task> action)
    {
        var b = new Button
        {
            Text = text,
            Width = 100,
            Height = 32
        };

        b.Click += async (_, _) =>
        {
            try
            {
                await action();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi");
            }
        };

        p.Controls.Add(b);
        return b;
    }

    private async Task LoadCustomers()
    {
        grid.DataSource =
            await ApiClient.Get<List<CustomerDto>>("customers");
    }

    private object Payload()
    {
        return new
        {
            CustomerName = name.Text.Trim(),
            PhoneNumber = phone.Text.Trim(),
            Address = address.Text.Trim(),
            RewardPoints = int.TryParse(points.Text, out var p) ? p : 0,
            MembershipRank = rank.Text
        };
    }

    private async Task Add()
    {
        var res = await ApiClient.PostAsJsonAsync(
            "customers",
            Payload()
        );

        await Check(res);
        await LoadCustomers();
        Clear();
    }

    private async Task UpdateCustomer()
    {
        if (!int.TryParse(id.Text, out var key))
        {
            MessageBox.Show("Chọn khách hàng cần sửa.");
            return;
        }

        var res = await ApiClient.PutAsJsonAsync(
            $"customers/{key}",
            Payload()
        );

        await Check(res);
        await LoadCustomers();
        Clear();
    }

    private async Task Delete()
    {
        if (!int.TryParse(id.Text, out var key))
        {
            MessageBox.Show("Chọn khách hàng cần xóa.");
            return;
        }

        if (MessageBox.Show(
            "Xác nhận xóa?",
            "Xác nhận",
            MessageBoxButtons.YesNo) != DialogResult.Yes)
        {
            return;
        }

        var res = await ApiClient.DeleteAsync(
            $"customers/{key}"
        );

        await Check(res);
        await LoadCustomers();
        Clear();
    }

    private async Task Search()
    {
        var k = keyword.Text.Trim();

        grid.DataSource = string.IsNullOrEmpty(k)
            ? await ApiClient.Get<List<CustomerDto>>("customers")
            : await ApiClient.Get<List<CustomerDto>>(
                $"customers/search?keyword={Uri.EscapeDataString(k)}"
            );
    }

    private static async Task Check(HttpResponseMessage r)
    {
        if (!r.IsSuccessStatusCode)
        {
            MessageBox.Show(
                await r.Content.ReadAsStringAsync(),
                $"API lỗi {(int)r.StatusCode}"
            );
        }
    }

    private void Clear()
    {
        id.Clear();
        name.Clear();
        phone.Clear();
        address.Clear();
        points.Text = "0";
        rank.SelectedIndex = 0;
    }

    private sealed class CustomerDto
    {
        public int CustomerId { get; set; }
        public string CustomerName { get; set; } = "";
        public string PhoneNumber { get; set; } = "";
        public string? Address { get; set; }
        public int RewardPoints { get; set; }
        public string MembershipRank { get; set; } = "Chuẩn";
    }
}
