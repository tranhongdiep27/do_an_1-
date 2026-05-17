using Do_an_1.BLL;
using Do_an_1.DTO;
using System;
using System.Windows.Forms;

namespace Do_an_1
{
    public partial class FormLogin : Form
    {
        LoginBLL loginBLL = new LoginBLL();
        public FormLogin()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                UserDTO user = new UserDTO()
                {
                    Username = txtUsername.Text,
                    Password = txtPassword.Text
                };

                UserDTO loginUser = loginBLL.Login(user);
                if (loginUser != null)
                {
                    MessageBox.Show("Login successful");

                    FormDashboard dashboard =
                        new FormDashboard(loginUser.Role);

                    dashboard.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Invalid account");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error: " + ex.Message
                );
            }
        }
        private void FormLogin_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }
    }
}
