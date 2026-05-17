using Do_an_1.DAL;
using Do_an_1.DTO;
using System.Data;
using System.Text.RegularExpressions;
using System.Globalization;

namespace Do_an_1.BLL
{
    internal class CustomerBLL
    {
        CustomerDAL customerDAL = new CustomerDAL();
        public DataTable GetCustomers()
        {
            return customerDAL.GetAllCustomers();
        }
        public void AddCustomer(CustomerDTO customer)
        {
            customerDAL.AddCustomer(customer);
        }
        public void UpdateCustomer(CustomerDTO customer)
        {
            customerDAL.UpdateCustomer(customer);
        }
        public void DeleteCustomer(int id)
        {
            customerDAL.DeleteCustomer(id);
        }
        public bool ValidateName(string name)
        {
            // kiểm tra rỗng
            if (string.IsNullOrWhiteSpace(name))
                return false;

            // không cho nhập số hoặc ký tự đặc biệt
            if (!Regex.IsMatch(name, @"^[a-zA-ZÀ-ỹ\s]+$"))
                return false;

            return true;
        }
        public bool ValidatePhone(string phone)
        {
            return Regex.IsMatch(phone, @"^0\d{9}$");
        }
        public bool ValidateAge(string ageText)
        {
            if (!int.TryParse(ageText, out int age))
                return false;

            return age >= 18 && age <= 70;
        }
        public bool ValidateSalary(string salaryText)
        {
            salaryText = salaryText.Replace(",", ".");

            if (!float.TryParse(
                salaryText,
                NumberStyles.Any,
                CultureInfo.InvariantCulture,
                out float salary))
            {
                return false;
            }

            if (salary <= 0)
                return false;

            if (salary > 1000000000)
                return false;

            return true;
        }
        public bool ValidateNetWorth(string netWorthText)
        {
            netWorthText = netWorthText.Replace(",", ".");

            if (!float.TryParse(
                netWorthText,
                NumberStyles.Any,
                CultureInfo.InvariantCulture,
                out float netWorth))
            {
                return false;
            }

            if (netWorth <= 0)
                return false;

            if (netWorth > 10000000000)
                return false;

            return true;
        }
        public bool ValidateCustomer(CustomerDTO customer)
        {
            return
                ValidateName(customer.FullName) &&
                ValidatePhone(customer.Phone) &&
                customer.Age >= 18 &&
                customer.Age <= 70 &&
                customer.Salary > 0 &&
                customer.NetWorth > 0;
        }
        public bool IsPhoneExists(string phone)
        {
            return customerDAL.CheckPhoneExists(phone);
        }

        public bool IsPhoneExistsForUpdate(string phone, int customerId)
        {
            return customerDAL.CheckPhoneExistsForUpdate(phone, customerId);
        }
    }
}
