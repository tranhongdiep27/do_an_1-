using Do_an_1.DAL;
using Do_an_1.DTO;
using System.Windows.Forms;

namespace Do_an_1.BLL
{
    internal class LoginBLL
    {
        LoginDAL loginDAL = new LoginDAL();

        public UserDTO Login(UserDTO user)
        {
            return loginDAL.Login(user);
        }
    }
}
