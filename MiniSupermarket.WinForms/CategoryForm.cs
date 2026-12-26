
using System.Net.Http.Json;

namespace MiniSupermarket.WinForms;

public class CategoryForm : Form
{
    private readonly DataGridView grid = new()
    {
        Dock = DockStyle.Bottom,
        Height = 260,
        ReadOnly = true,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        MultiSelect = false
    };

    private readonly TextBox id = new(), name = new(), description = new(), keyword = new();

    public CategoryForm()
    {
        Text = "Quản lý nhóm hàng";
        Width = 900;
        Height = 600;
        StartPosition = FormStartPosition.CenterParent;

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            Height = 210,
            ColumnCount = 2,
            RowCount = 5,
            Padding = new Padding(12)
        };

        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        AddRow(layout, 0, "Mã nhóm hàng", id);
        id.ReadOnly = true;

        AddRow(layout, 1, "Tên nhóm hàng", name);
        AddRow(layout, 2, "Mô tả", description);
        AddRow(layout, 3, "Từ khóa tìm", keyword);

        var buttons = new FlowLayoutPanel { Dock = DockStyle.Fill };

        AddButton(buttons, "Tải lại", LoadCategories);
        if (SessionManager.CurrentRole == "Admin")
        {
            AddButton(buttons, "Thêm", Add);
            AddButton(buttons, "Cập nhật", UpdateCategory);
            AddButton(buttons, "Xóa", Delete);
        }
        AddButton(buttons, "Tìm", Search);

        layout.Controls.Add(buttons, 1, 4);

        Controls.Add(grid);
        Controls.Add(layout);

        grid.CellClick += (_, e) =>
        {
            if (e.RowIndex >= 0)
            {
                var r = grid.Rows[e.RowIndex];
                id.Text = Val(r, "CategoryId");
                name.Text = Val(r, "CategoryName");
                description.Text = Val(r, "Description");
            }
        };

        this.Load += async (_, _) =>
        {
            try
            {
                await LoadCategories();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi tải nhóm hàng");
            }
        };
    }

    private static string Val(DataGridViewRow r, string col)
        => r.Cells[col].Value?.ToString() ?? "";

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

    private static void AddButton(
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
    }

    private async Task LoadCategories()
    {
        grid.DataSource =
            await ApiClient.Get<List<CategoryDto>>("categories");
    }

    private async Task Add()
    {
        var res = await ApiClient.PostAsJsonAsync(
            "categories",
            new
            {
                CategoryName = name.Text.Trim(),
                Description = description.Text.Trim()
            }
        );

        await Check(res);
        await LoadCategories();
        Clear();
    }

    private async Task UpdateCategory()
    {
        if (!int.TryParse(id.Text, out var key))
        {
            MessageBox.Show("Chọn nhóm hàng cần sửa.");
            return;
        }

        var res = await ApiClient.PutAsJsonAsync(
            $"categories/{key}",
            new
            {
                CategoryName = name.Text.Trim(),
                Description = description.Text.Trim()
            }
        );

        await Check(res);
        await LoadCategories();
        Clear();
    }

    private async Task Delete()
    {
        if (!int.TryParse(id.Text, out var key))
        {
            MessageBox.Show("Chọn nhóm hàng cần xóa.");
            return;
        }

        if (MessageBox.Show(
            "Xác nhận xóa?",
            "Xác nhận",
            MessageBoxButtons.YesNo) != DialogResult.Yes)
        {
            return;
        }

        var res = await ApiClient.DeleteAsync($"categories/{key}");

        await Check(res);
        await LoadCategories();
        Clear();
    }

    private async Task Search()
    {
        var k = keyword.Text.Trim();

        grid.DataSource = string.IsNullOrEmpty(k)
            ? await ApiClient.Get<List<CategoryDto>>("categories")
            : await ApiClient.Get<List<CategoryDto>>(
                $"categories/search?keyword={Uri.EscapeDataString(k)}"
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
        description.Clear();
    }

    private sealed class CategoryDto
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = "";
        public string? Description { get; set; }
    }
}
