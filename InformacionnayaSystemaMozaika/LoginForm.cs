using Microsoft.AspNetCore.Identity;
using System.Diagnostics;

namespace Предприятие_Мозайка
{
    public partial class LoginForm : Form
    {
        DataBaseContext context;
        public LoginForm()
        {
            InitializeComponent();
            context = new DataBaseContext();
            EnsureAdminUserExists();
        }
        public static void EnsureAdminUserExists()
        {
            using (var context = new DataBaseContext())
            {
                if (!context.Employee.Any(u => u.Role == "admin"))
                {
                    context.Employee.Add(new Employee
                    {
                        FullName = "Админ",
                        Login = "admin",
                        Role = "admin",
                        Password = "admin"
                    });
                    context.SaveChanges();
                }
            }
        }
        private void Login()
        {
            try
            {
                Employee user = context.Employee.FirstOrDefault(x => x.Login == txtLogin.Text);
                Debug.WriteLine(txtLogin.Text);
                Debug.WriteLine(txtPassword.Text);
                Debug.WriteLine(user);
                if (user == null)
                {
                    this.txtLogin.Focus();
                    MessageBox.Show("Введен неверный логин или пароль");
                    return;
                }
                else
                {
                    if (txtLogin.Text == user.Login && txtPassword.Text == user.Password)
                    {
                        var AdminForm = new MenuForm(user); // передаем user
                        this.Hide();
                        AdminForm.ShowDialog();
                    }
                    txtPassword.Text = string.Empty;
                    this.Show();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }
        private void LoginForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape) { this.Close(); }
            else if (e.KeyCode == Keys.Enter) { Login(); }
        }
        private void btnLogin_Click(object sender, EventArgs e)
        {
            Login();
        }
        private void txtPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (!string.IsNullOrEmpty(txtPassword.Text) && !string.IsNullOrEmpty(txtLogin.Text))
            {
                if (e.KeyCode == Keys.Enter)
                {
                    Login();
                }
            }
            else if (!string.IsNullOrEmpty(txtPassword.Text) && string.IsNullOrEmpty(txtLogin.Text))
            {
                if (e.KeyCode == Keys.Enter)
                {
                    this.txtLogin.Focus();
                }
            }
        }
        private void txtLogin_KeyDown(object sender, KeyEventArgs e)
        {
            if (string.IsNullOrEmpty(txtPassword.Text))
            {
                if (e.KeyCode == Keys.Enter)
                {
                    this.txtPassword.Focus();
                }
            }
            else if (!string.IsNullOrEmpty(txtPassword.Text) && !string.IsNullOrEmpty(txtLogin.Text))
            {
                if (e.KeyCode == Keys.Enter)
                {
                    Login();
                }
            }
        }
    }
}
