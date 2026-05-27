using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PetManagerApp
{
    static class Program
    {
        /// <summary>
        /// 应用程序的主入口点。
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // 1. 先把登录窗口造出来
            FrmLogin loginForm = new FrmLogin();

            // 2. 拦住程序！显示登录窗口，并等待它返回一个结果
            // 如果你在登录界面的 btnLogin_Click 里写了 this.DialogResult = DialogResult.OK; 这里就会收到 OK
            if (loginForm.ShowDialog() == DialogResult.OK)
            {
                // 3. 只有密码对了（收到 OK），才正式启动主界面！
                Application.Run(new FrmMain());
            }
            else
            {
                // 如果用户直接点了右上角的 X 关掉登录框，软件就直接退出，啥也不干
                Application.Exit();
            }
        }
    }
}
