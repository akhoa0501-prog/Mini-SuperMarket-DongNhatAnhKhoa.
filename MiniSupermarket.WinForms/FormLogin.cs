namespace MiniSupermarket.WinForms;

public sealed class FormLogin : Form
{
    private readonly TextBox txtUser = new();
    private readonly TextBox txtPass = new();
    private readonly Button btnLogin = new();

    public FormLogin()
    {
        Text = "Đăng nhập hệ thống";
        Width = 430;
        Height = 260;
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;

        var title = new Label
        {
            Text = "ĐẶC SẢN & ĐỒ ĂN VẶT",
            Dock = DockStyle.Top,
            Height = 60,
            TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font("Segoe UI", 16, FontStyle.Bold)
        };

        txtUser.PlaceholderText = "Tên đăng nhập";
        txtPass.PlaceholderText = "Mật khẩu";
        txtPass.UseSystemPasswordChar = true;

        btnLogin.Text = "Đăng nhập hệ thống";
        btnLogin.Height = 40;
        btnLogin.Dock = DockStyle.Bottom;
        btnLogin.Click += async (_, _) => await LoginAsync();

        var fields = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 2,
            Padding = new Padding(30, 20, 30, 10)
        };
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120));
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        fields.Controls.Add(new Label
        {
            Text = "Tài khoản",
            TextAlign = ContentAlignment.MiddleLeft,
            Dock = DockStyle.Fill
        }, 0, 0);
        fields.Controls.Add(txtUser, 1, 0);
        fields.Controls.Add(new Label
        {
            Text = "Mật khẩu",
            TextAlign = ContentAlignment.MiddleLeft,
            Dock = DockStyle.Fill
        }, 0, 1);
        fields.Controls.Add(txtPass, 1, 1);

        Controls.Add(fields);
        Controls.Add(btnLogin);
        Controls.Add(title);
        AcceptButton = btnLogin;
    }

    private async Task LoginAsync()
    {
        var username = txtUser.Text.Trim();
        var password = txtPass.Text;

        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
        {
            MessageBox.Show(
                "Vui lòng nhập đầy đủ tài khoản và mật khẩu!",
                "Cảnh báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        btnLogin.Enabled = false;

        try
        {
            if (!await ApiClient.LoginAsync(username, password))
            {
                MessageBox.Show(
                    "Sai tài khoản hoặc mật khẩu!",
                    "Đăng nhập thất bại",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show(
                $"Đăng nhập thành công với quyền: {SessionManager.CurrentRole}",
                "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            Hide();
            using var mainForm = new MainForm();
            mainForm.ShowDialog(this);
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Lỗi kết nối đến Server: {ex.Message}",
                "Lỗi hệ thống",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        finally
        {
            btnLogin.Enabled = true;
        }
    }
}
