using System;
using System.Windows.Forms;
using PetManagerApp.BLL;
using Sunny.UI;

namespace PetManagerApp
{
    public partial class FrmCashier : UIForm
    {
        private int _currentMemberId = 0; // 当前会员编号

        // 构造函数：接收会员信息
        public FrmCashier(int memberId, string memberName, decimal balance)
        {
            InitializeComponent();

            _currentMemberId = memberId;

            // 显示会员信息
            lblInfo.Text = $"正在为【{memberName}】办理业务\n当前账户余额：{balance} 元";
        }

        private void btnSubmit_Click_1(object sender, EventArgs e)
        {
            decimal amount = 0;

            // 金额校验
            if (!decimal.TryParse(txtAmount.Text, out amount) || amount <= 0)
            {
                MessageBox.Show("请输入正确的交易金额（必须大于0）！", "提示");
                return;
            }

            // 判断交易类型
            bool isRecharge = rdoRecharge.Checked;
            string remark = txtRemark.Text;

            // 调用业务层处理交易
            BalanceBLL bll = new BalanceBLL();
            string msg = bll.Process(_currentMemberId, amount, isRecharge, remark);

            MessageBox.Show(msg, "收银结果");

            // 成功后关闭窗口
            if (msg.Contains("成功"))
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }
    }
}