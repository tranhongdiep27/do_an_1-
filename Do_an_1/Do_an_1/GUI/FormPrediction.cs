using Do_an_1.BLL;
using System;
using System.Data;
using System.Windows.Forms;

namespace Do_an_1
{
    public partial class FormPrediction : Form
    {
        PredictionBLL predictionBLL = new PredictionBLL();
        public FormPrediction()
        {
            InitializeComponent();
            LoadCustomerCombo();
        }

        private void LoadCustomerCombo()
        {
            DataTable dt =
                predictionBLL.GetCustomers();

            cmbCustomer.DataSource = dt;
            cmbCustomer.DisplayMember = "FullName";
            cmbCustomer.ValueMember = "CustomerID";

            cmbCustomer.SelectedIndex = -1;
        }

        private async void btnPredict_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbCustomer.SelectedValue == null)
                {
                    MessageBox.Show(
                        "Please select customer first"
                    );
                    return;
                }
                int customerId =
                    Convert.ToInt32(
                        cmbCustomer.SelectedValue
                    );

                float result =
                    await predictionBLL
                        .PredictAmount(customerId);

                lblResult.Text =
                    "Predicted Amount: $" +
                    result.ToString("N2");

                MessageBox.Show(
                    "Prediction completed successfully!"
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error: " + ex.Message
                );
            }

        }

        private void cmbCustomer_SelectionChangeCommitted(object sender, EventArgs e)
        {
            try
            {
                if (cmbCustomer.SelectedValue == null)
                    return;

                int customerId =
                    Convert.ToInt32(
                        cmbCustomer.SelectedValue
                    );

                dgvCustomerInfo.DataSource =
                    predictionBLL
                    .GetCustomerInfo(customerId);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message
                );
            }
        }
    }
}
