using System;
using System.Drawing;
using System.Windows.Forms;
using PetManagerApp.BLL;
using PetManagerApp.Models;
using Sunny.UI;

namespace PetManagerApp
{
    public partial class FrmLogin : UIForm
    {
        // 实例化业务层对象
        private EmployeeBLL employeeBLL = new EmployeeBLL();

        public FrmLogin()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            // 获取输入的账号和密码
            string username = txtLoginName.Text;
            string password = txtPassword.Text;

            // 调用登录验证
            Employee emp = employeeBLL.Login(username, password);

            if (emp != null)
            {
                // 登录成功，保存当前用户信息
                UserSession.CurrentEmployeeId = emp.EmployeeId;
                UserSession.CurrentRealName = emp.RealName;
                UserSession.CurrentRole = emp.Role;

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show(
                    "账号或密码错误，请重新输入！",
                    "登录失败",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void uiTextBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void uiButton1_Click(object sender, EventArgs e)
        {
            // 打开注册窗口
            FrmRegister FrmRegister = new FrmRegister();
            FrmRegister.ShowDialog();
        }
    }
}