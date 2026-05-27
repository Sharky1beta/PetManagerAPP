using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using PetManagerApp.BLL;
using Sunny.UI;

namespace PetManagerApp
{
    public partial class FrmRegister: UIForm
    {
        public FrmRegister()
        {
            InitializeComponent();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            // 1. 收集界面上的信息
            string loginName = txtLoginName.Text.Trim();
            string pwd = txtPassword.Text.Trim();
            string realName = txtRealName.Text.Trim();

            // 2. 调用 BLL
            EmployeeBLL bll = new EmployeeBLL();
            string msg = bll.Register(loginName, pwd, realName);

            // 3. 弹窗并处理
            if (msg.Contains("成功"))
            {
                Sunny.UI.UIMessageBox.ShowSuccess(msg);
                this.DialogResult = DialogResult.OK; // 告诉登录页：注册完了，可以刷新
                this.Close();
            }
            else
            {
                Sunny.UI.UIMessageBox.ShowError(msg);
            }
        }
    }
}
