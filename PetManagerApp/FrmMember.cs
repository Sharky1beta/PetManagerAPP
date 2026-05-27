using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using PetManagerApp.BLL;    // 引入业务逻辑层
using PetManagerApp.Models; // 引入实体模型
using Sunny.UI;

namespace PetManagerApp
{
    public partial class FrmMember : UIForm
    {
        // 记住当前正在编辑的会员ID
        private int currentEditMemberId = 0;
        // 实例化
        private MemberBLL bll = new MemberBLL();

        public FrmMember()
        {
            InitializeComponent();
        }

        // 窗体加载时，自动刷新数据
        private void FrmMember_Load(object sender, EventArgs e)
        {
            btnRefresh_Click(null, null);
        }

        // ================= 1. 刷新与展示 (Read) =================
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            List<Member> list = bll.GetAllMembers();
            dgvMembers.DataSource = list;

            // 表格美化和中文表头
            if (dgvMembers.Columns.Count > 0)
            {
                dgvMembers.Columns["MemberId"].Visible = false; // 隐藏ID列
                dgvMembers.Columns["RealName"].HeaderText = "会员姓名";
                dgvMembers.Columns["Phone"].HeaderText = "手机号码";
                dgvMembers.Columns["Balance"].HeaderText = "账户余额(元)";
                dgvMembers.Columns["RegisterTime"].HeaderText = "开卡时间";

                dgvMembers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvMembers.AllowUserToAddRows = false;
                dgvMembers.ReadOnly = true;
                dgvMembers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvMembers.BackgroundColor = Color.White;
                dgvMembers.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245);
            }
        }

        // ================= 2. 添加会员 (Create) =================
        private void btnAdd_Click(object sender, EventArgs e)
        {
            Member newMember = new Member();
            newMember.RealName = txtRealName.Text;
            newMember.Phone = txtPhone.Text;

            // 把填写的余额转换成可以计算的钱(decimal)，如果填了字母或者没填，默认为0
            decimal balance = 0;
            decimal.TryParse(txtBalance.Text, out balance);
            newMember.Balance = balance;

            string msg = bll.AddMember(newMember);
            MessageBox.Show(msg, "系统提示");

            if (msg.Contains("成功"))
            {
                ClearInput();
                btnRefresh_Click(null, null);
            }
        }

        // ================= 3. 数据回填 (点击表格) =================
        private void dgvMembers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvMembers.CurrentRow != null)
            {
                currentEditMemberId = Convert.ToInt32(dgvMembers.CurrentRow.Cells["MemberId"].Value);
                txtRealName.Text = dgvMembers.CurrentRow.Cells["RealName"].Value.ToString();
                txtPhone.Text = dgvMembers.CurrentRow.Cells["Phone"].Value.ToString();
                txtBalance.Text = dgvMembers.CurrentRow.Cells["Balance"].Value.ToString();
            }
        }

        // ================= 4. 保存修改 (Update) =================
        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (currentEditMemberId == 0)
            {
                MessageBox.Show("请先在表格中选中要修改的会员！");
                return;
            }

            Member updateMember = new Member();
            updateMember.MemberId = currentEditMemberId;
            updateMember.RealName = txtRealName.Text;
            updateMember.Phone = txtPhone.Text;

            decimal balance = 0;
            decimal.TryParse(txtBalance.Text, out balance);
            updateMember.Balance = balance;

            string msg = bll.UpdateMember(updateMember);
            MessageBox.Show(msg);

            if (msg.Contains("成功"))
            {
                ClearInput();
                btnRefresh_Click(null, null);
            }
        }

        // ================= 5. 删除会员 (Delete) =================
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvMembers.CurrentRow != null)
            {
                DialogResult res = MessageBox.Show("确定要删除这个会员吗？他的余额也会被清空哦！", "高危操作", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (res == DialogResult.Yes)
                {
                    int id = Convert.ToInt32(dgvMembers.CurrentRow.Cells["MemberId"].Value);
                    MessageBox.Show(bll.DeleteMember(id));
                    ClearInput();
                    btnRefresh_Click(null, null);
                }
            }
        }

        // ================= 辅助方法：清空输入框 =================
        private void ClearInput()
        {
            currentEditMemberId = 0;
            txtRealName.Text = "";
            txtPhone.Text = "";
            txtBalance.Text = "0";
        }

        private void btnCashier_Click(object sender, EventArgs e)
        {
            // 确保你在表格里选中了一个人
            if (dgvMembers.CurrentRow != null)
            {
                int id = Convert.ToInt32(dgvMembers.CurrentRow.Cells["MemberId"].Value);
                string name = dgvMembers.CurrentRow.Cells["RealName"].Value.ToString();
                decimal balance = Convert.ToDecimal(dgvMembers.CurrentRow.Cells["Balance"].Value);
         
                FrmCashier cashierForm = new FrmCashier(id, name, balance);

               if (cashierForm.ShowDialog() == DialogResult.OK)
                {
                   btnRefresh_Click(null, null);
                }
            }
            else
            {
                MessageBox.Show("请先在下面的表格中选中要操作的会员！", "提示");
            }
        }
    }
}