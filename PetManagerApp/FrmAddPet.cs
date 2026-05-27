using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Xml.Linq;
using PetManagerApp.DAL;
using PetManagerApp.Models;
using Sunny.UI;

namespace PetManagerApp
{
    public partial class FrmAddPet : UIForm
    {
        private int currentEditPetId = 0;
        private int currentBindMemberId = 0;

        public FrmAddPet()
        {
            InitializeComponent();
        }

        // 新增宠物档案
        private void button2_Click(object sender, EventArgs e)
        {
            // 必填项校验
            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(cmbSpecies.Text))
            {
                MessageBox.Show("宠物昵称和物种是必填项！", "提示");
                return;
            }

            // 组装宠物对象
            Pet newPet = new Pet();
            newPet.PetName = txtName.Text;
            newPet.Species = cmbSpecies.Text;
            newPet.Breed = txtBreed.Text;
            newPet.Gender = cmbGender.Text;
            newPet.BirthDate = dtpBirthDate.Value;
            newPet.OwnerName = txtOwnerName.Text;
            newPet.Phone = txtPhone.Text;

            // 绑定会员编号
            newPet.MemberId = currentBindMemberId;

            // 调用 BLL 保存数据
            PetManagerApp.BLL.PetBLL bll = new PetManagerApp.BLL.PetBLL();
            string resultMessage = bll.AddPet(newPet);

            MessageBox.Show(resultMessage, "系统提示");

            // 保存后刷新列表
            button3_Click(null, null);
        }

        // 刷新宠物列表
        private void button3_Click(object sender, EventArgs e)
        {
            PetManagerApp.BLL.PetBLL bll = new PetManagerApp.BLL.PetBLL();
            System.Data.DataTable dt = bll.GetAllPets();

            dgvPets.DataSource = dt;

            // 修改表头名称
            dgvPets.Columns["PetName"].HeaderText = "宠物昵称";
            dgvPets.Columns["Species"].HeaderText = "物种";
            dgvPets.Columns["Breed"].HeaderText = "品种";
            dgvPets.Columns["BirthDate"].HeaderText = "出生日期";
            dgvPets.Columns["Gender"].HeaderText = "性别";
            dgvPets.Columns["CreateTime"].HeaderText = "建档时间";
            dgvPets.Columns["OwnerName"].HeaderText = "家长姓名";
            dgvPets.Columns["Phone"].HeaderText = "联系电话";

            // 隐藏无关字段
            if (dgvPets.Columns.Contains("PetId")) dgvPets.Columns["PetId"].Visible = false;
            if (dgvPets.Columns.Contains("MemberId")) dgvPets.Columns["MemberId"].Visible = false;
            if (dgvPets.Columns.Contains("CreatedByEmployeeId")) dgvPets.Columns["CreatedByEmployeeId"].Visible = false;
            if (dgvPets.Columns.Contains("CreateTime")) dgvPets.Columns["CreateTime"].Visible = false;
            if (dgvPets.Columns.Contains("NextVaccineDate")) dgvPets.Columns["NextVaccineDate"].Visible = false;
            if (dgvPets.Columns.Contains("NextCheckupDate")) dgvPets.Columns["NextCheckupDate"].Visible = false;

            // 表格样式设置
            dgvPets.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPets.AllowUserToAddRows = false;
            dgvPets.ReadOnly = true;
            dgvPets.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPets.BackgroundColor = Color.White;
            dgvPets.DefaultCellStyle.ForeColor = Color.Black;
            dgvPets.RowsDefaultCellStyle.ForeColor = Color.Black;
        }

        // 删除宠物档案
        private void button4_Click(object sender, EventArgs e)
        {
            // 判断是否选中行
            if (dgvPets.CurrentRow != null)
            {
                // 删除确认
                DialogResult result = MessageBox.Show(
                    "你确定要彻底删除这条宠物档案吗？",
                    "删除确认",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    int selectedId = Convert.ToInt32(dgvPets.CurrentRow.Cells["PetId"].Value);

                    PetManagerApp.BLL.PetBLL bll = new PetManagerApp.BLL.PetBLL();

                    // 调用删除方法
                    string msg = bll.DeletePet(selectedId);

                    MessageBox.Show(msg, "操作结果");

                    // 刷新列表
                    button3_Click(null, null);
                }
            }
            else
            {
                MessageBox.Show("请先选择要删除的宠物！", "操作提示");
            }
        }

        // 点击表格行时回填数据
        private void dgvPets_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvPets.CurrentRow != null)
            {
                // 保存当前编辑的宠物ID
                currentEditPetId = Convert.ToInt32(dgvPets.CurrentRow.Cells["PetId"].Value);

                // 回填数据到输入框
                txtName.Text = dgvPets.CurrentRow.Cells["PetName"].Value.ToString();
                cmbSpecies.Text = dgvPets.CurrentRow.Cells["Species"].Value.ToString();
                txtBreed.Text = dgvPets.CurrentRow.Cells["Breed"].Value.ToString();

                txtOwnerName.Text = dgvPets.CurrentRow.Cells["OwnerName"].Value?.ToString();
                txtPhone.Text = dgvPets.CurrentRow.Cells["Phone"].Value?.ToString();
                cmbGender.Text = dgvPets.CurrentRow.Cells["Gender"].Value?.ToString();

                // 日期回填
                object dbDate = dgvPets.CurrentRow.Cells["BirthDate"].Value;
                if (dbDate != null && dbDate != DBNull.Value)
                {
                    dtpBirthDate.Value = Convert.ToDateTime(dbDate);
                }
                else
                {
                    dtpBirthDate.Value = DateTime.Now;
                }
            }
        }

        // 修改宠物档案
        private void button5_Click(object sender, EventArgs e)
        {
            if (currentEditPetId == 0)
            {
                MessageBox.Show("请先选择要修改的宠物！", "提示");
                return;
            }

            // 组装修改后的数据
            Pet updatedPet = new Pet();
            updatedPet.PetId = currentEditPetId;
            updatedPet.PetName = txtName.Text;
            updatedPet.Species = cmbSpecies.Text;
            updatedPet.Breed = txtBreed.Text;
            updatedPet.OwnerName = txtOwnerName.Text;
            updatedPet.Phone = txtPhone.Text;
            updatedPet.Gender = cmbGender.Text;
            updatedPet.BirthDate = dtpBirthDate.Value;

            // 调用更新方法
            PetManagerApp.BLL.PetBLL bll = new PetManagerApp.BLL.PetBLL();
            string msg = bll.UpdatePet(updatedPet);

            MessageBox.Show(msg);

            // 刷新并清空状态
            button3_Click(null, null);
            currentEditPetId = 0;
            txtName.Text = "";
            txtBreed.Text = "";
        }

        // 根据手机号查找会员
        private void btnSearchMember_Click(object sender, EventArgs e)
        {
            string phone = txtPhone.Text.Trim();

            if (string.IsNullOrEmpty(phone))
            {
                MessageBox.Show("请先输入手机号！");
                return;
            }

            PetManagerApp.BLL.MemberBLL memberBLL = new PetManagerApp.BLL.MemberBLL();
            Member foundMember = memberBLL.GetMemberByPhone(phone);

            if (foundMember != null)
            {
                // 已存在会员
                txtOwnerName.Text = foundMember.RealName;
                txtOwnerName.ReadOnly = true;

                currentBindMemberId = foundMember.MemberId;

                lblMemberStatus.Text = "当前状态：已关联会员";
                lblMemberStatus.ForeColor = Color.Green;
            }
            else
            {
                // 普通散客
                txtOwnerName.Text = "";
                txtOwnerName.ReadOnly = false;

                currentBindMemberId = 0;

                lblMemberStatus.Text = "当前状态：散客（无会员）";
                lblMemberStatus.ForeColor = Color.Gray;
            }
        }
    }
}