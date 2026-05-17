using Do_an_1.BLL;
using Do_an_1.DTO;
using System;
using System.Globalization;
using System.Windows.Forms;

namespace Do_an_1
{
    public partial class FormCustomer : Form
    {
        int selectedCustomerId = 0;
        CustomerBLL customerBLL = new CustomerBLL();
        public FormCustomer()
        {
            InitializeComponent();
            LoadCustomers();
        }
        private void LoadCustomers()
        {
            dgvCustomers.DataSource = customerBLL.GetCustomers();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                CustomerDTO customer = new CustomerDTO()
                {
                    FullName = txtName.Text,
                    Phone = txtPhone.Text,
                    Age = int.Parse(txtAge.Text),
                    Salary = float.Parse(
                                txtSalary.Text.Replace(",", "."),
                                CultureInfo.InvariantCulture
                            ),

                    NetWorth = float.Parse(
                                txtNetWorth.Text.Replace(",", "."),
                                CultureInfo.InvariantCulture
                            )
                };

                if (!customerBLL.ValidateCustomer(customer))
                    return;
                if (customerBLL.IsPhoneExists(customer.Phone))
                {
                    MessageBox.Show(
                        "Phone number already exists!"
                    );
                    return;
                }

                customerBLL.AddCustomer(customer);

                MessageBox.Show("Added successfully");

                LoadCustomers();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }       

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedCustomerId == 0)
            {
                MessageBox.Show("Please select a customer first!");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this customer?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );
            if (result == DialogResult.Yes)
            {
                try
                {
                    customerBLL.DeleteCustomer(selectedCustomerId);

                    MessageBox.Show("Customer deleted successfully!");

                    LoadCustomers();
                    ClearFields();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        private void dgvCustomers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvCustomers.Rows[e.RowIndex];

            // nếu row trống
            if (row.Cells["CustomerID"].Value == null ||
                row.Cells["CustomerID"].Value == DBNull.Value)
            {
                ClearFields();
                return;
            }

            selectedCustomerId = Convert.ToInt32(
                row.Cells["CustomerID"].Value
            );

            txtName.Text = row.Cells["FullName"].Value.ToString();
            txtPhone.Text = row.Cells["Phone"].Value.ToString();
            txtAge.Text = row.Cells["Age"].Value.ToString();
            txtSalary.Text = row.Cells["Salary"].Value.ToString();
            txtNetWorth.Text = row.Cells["NetWorth"].Value.ToString();
            
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedCustomerId == 0)
            {
                MessageBox.Show("Please select a customer first");
                return;
            }

            try
            {
                CustomerDTO customer = new CustomerDTO()
                {
                    CustomerID = selectedCustomerId,
                    FullName = txtName.Text,
                    Phone = txtPhone.Text,
                    Age = int.Parse(txtAge.Text),
                    Salary = float.Parse(
                                txtSalary.Text.Replace(",", "."),
                                CultureInfo.InvariantCulture
                            ),

                    NetWorth = float.Parse(
                                txtNetWorth.Text.Replace(",", "."),
                                CultureInfo.InvariantCulture
                            )
                };               
                if (!customerBLL.ValidateCustomer(customer))
                    return;
                if (customerBLL.IsPhoneExistsForUpdate(customer.Phone, customer.CustomerID))
                {
                    MessageBox.Show(
                        "Phone number already exists!"
                    );
                    return;
                }
              
                customerBLL.UpdateCustomer(customer);

                MessageBox.Show("Updated successfully");

                LoadCustomers();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void ClearFields()
        {
            txtName.Clear();
            txtPhone.Clear();
            txtAge.Clear();
            txtSalary.Clear();
            txtNetWorth.Clear();

            selectedCustomerId = 0;
        }

        private void txtName_TextChanged(object sender, EventArgs e)
        {
            if (!customerBLL.ValidateName(txtName.Text))
            {
                errorProvider1.SetError(
                    txtName,
                    "Name must contain letters only"
                );
            }
            else
            {
                errorProvider1.SetError(txtName, "");
            }
        }

        private void txtPhone_TextChanged(object sender, EventArgs e)
        {
            if (!customerBLL.ValidatePhone(txtPhone.Text))
            {
                errorProvider1.SetError(
                    txtPhone,
                    "Phone must start with 0 and have 10 digits"
                );
            }
            else
            {
                errorProvider1.SetError(txtPhone, "");
            }
        }

        private void txtAge_TextChanged(object sender, EventArgs e)
        {
            if (!customerBLL.ValidateAge(txtAge.Text))
            {
                errorProvider1.SetError(
                    txtAge,
                    "Age must be between 18 and 70"
                );
            }
            else
            {
                errorProvider1.SetError(txtAge, "");
            }
        }

        private void txtSalary_TextChanged(object sender, EventArgs e)
        {
            if (!customerBLL.ValidateSalary(txtSalary.Text))
            {
                errorProvider1.SetError(
                    txtSalary,
                    "Salary must be greater than 0"
                );
            }
            else
            {
                errorProvider1.SetError(txtSalary, "");
            }
        }

        private void txtNetWorth_TextChanged(object sender, EventArgs e)
        {
            if (!customerBLL.ValidateNetWorth(txtNetWorth.Text))
            {
                errorProvider1.SetError(
                    txtNetWorth,
                    "NetWorth must be greater than 0"
                );
            }
            else
            {
                errorProvider1.SetError(txtNetWorth, "");
            }
        }
    }
}
