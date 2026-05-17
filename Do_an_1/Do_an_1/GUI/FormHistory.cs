using Do_an_1.BLL;
using System;
using System.Windows.Forms;

namespace Do_an_1
{
    public partial class FormHistory : Form
    {
        HistoryBLL historyBLL = new HistoryBLL();
        public FormHistory()
        {
            InitializeComponent();
        }

        private void FormHistory_Load(object sender, EventArgs e)
        {
            LoadHistory();
        }

        private void LoadHistory()
        {
            try
            {
                dgvHistory.DataSource =
                    historyBLL.GetHistory();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error: " + ex.Message
                );
            }
        }
    }
}
