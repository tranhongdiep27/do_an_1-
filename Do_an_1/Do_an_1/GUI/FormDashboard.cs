using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Do_an_1
{
    public partial class FormDashboard : Form
    {
        private string userRole;
        private Form currentForm = null;
        public FormDashboard(string role)
        {
            InitializeComponent();
            userRole = role;
        }

        private void OpenChildForm(Form childForm)
        {
            if (currentForm != null)
            {
                currentForm.Close();
            }

            currentForm = childForm;

            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            panelMain.Controls.Clear();
            panelMain.Controls.Add(childForm);

            panelMain.Tag = childForm;

            childForm.BringToFront();
            childForm.Show();
        }

        private void btnCustomer_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FormCustomer());
        }

        private void btnPredict_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FormPrediction());
        }

        private void btnHistory_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FormHistory());
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to logout?",
                "Logout Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                FormLogin loginForm = new FormLogin();

                loginForm.Show();

                this.Close();
            }
        }
        // nếu user bấm X dashboard
        private void FormDashboard_FormClosing(
            object sender,
            FormClosingEventArgs e
        )
        {
            Application.Exit();
        }

        private void FormDashboard_Load(object sender, EventArgs e)
        {
            if (userRole == "Sales Staff")
            {
                btnCustomer.Visible= false;
            }
        }
    }
}
