namespace MiniSupermarket.WinForms;

public class MainForm : Form
{
    public MainForm()
    {
        Text = $"Đặc sản vùng miền & Đồ ăn vặt - Quyền: {SessionManager.CurrentRole}";
        StartPosition = FormStartPosition.CenterScreen;
        Width = 520; Height = 260;
        var title = new Label { Text = "ĐẶC SẢN & ĐỒ ĂN VẶT", Dock = DockStyle.Top, Height = 70, TextAlign = ContentAlignment.MiddleCenter, Font = new Font("Segoe UI", 18, FontStyle.Bold) };
        var categories = new Button { Text = "Quản lý nhóm hàng", Width = 190, Height = 55 };
        var customers = new Button { Text = "Quản lý khách hàng", Width = 190, Height = 55 };
        categories.Click += (_, _) => new CategoryForm().ShowDialog(this);
        customers.Click += (_, _) => new CustomerForm().ShowDialog(this);
        var panel = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight, WrapContents = false, Padding = new Padding(45, 35, 0, 0) };
        panel.Controls.Add(categories);
        if (SessionManager.CurrentRole is "Admin" or "Cashier") panel.Controls.Add(customers);
        Controls.Add(panel); Controls.Add(title);
    }
}
