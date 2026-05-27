using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Sunny.UI;

namespace PetManagerApp
{
    public partial class FrmPetArchive : UIForm
    {
        private BLL.PetBLL petBLL = new BLL.PetBLL();

        public FrmPetArchive()
        {
            InitializeComponent();
        }

        // 刷新宠物列表
        private void RefreshPetList()
        {
            DataTable dt = petBLL.GetAllPets();
            dgvPets.DataSource = dt;

            // 隐藏无关字段
            string[] hideColumns =
            {
                "PetId", "MemberId", "CreatedByEmployeeId",
                "CreateTime", "NextVaccineDate", "NextCheckupDate"
            };

            foreach (string colName in hideColumns)
            {
                if (dgvPets.Columns.Contains(colName))
                    dgvPets.Columns[colName].Visible = false;
            }

            // 修改表头名称
            if (dgvPets.Columns.Contains("PetName")) dgvPets.Columns["PetName"].HeaderText = "宠物昵称";
            if (dgvPets.Columns.Contains("Species")) dgvPets.Columns["Species"].HeaderText = "物种";
            if (dgvPets.Columns.Contains("Breed")) dgvPets.Columns["Breed"].HeaderText = "品种";
            if (dgvPets.Columns.Contains("Gender")) dgvPets.Columns["Gender"].HeaderText = "性别";
            if (dgvPets.Columns.Contains("OwnerName")) dgvPets.Columns["OwnerName"].HeaderText = "家长";
            if (dgvPets.Columns.Contains("Phone")) dgvPets.Columns["Phone"].HeaderText = "联系电话";
        }

        private void FrmPetArchive_Load(object sender, EventArgs e)
        {
            // 加载宠物列表
            RefreshPetList();

            // 初始化日期
            dpRecordDate.Value = DateTime.Now;

            // 默认加载第一只宠物的成长记录
            if (dgvPets.Rows.Count > 0)
            {
                dgvPets_CellClick(null, new DataGridViewCellEventArgs(0, 0));
            }
        }

        private void uiButton1_Click(object sender, EventArgs e)
        {
            // 打开宠物档案管理窗口
            FrmAddPet nextForm = new FrmAddPet();

            if (nextForm.ShowDialog() == DialogResult.OK || true)
            {
                // 返回后刷新列表
                RefreshPetList();
            }
        }

        private void dgvPets_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // 防止点击表头报错
            if (e != null && e.RowIndex < 0) return;

            if (dgvPets.CurrentRow != null)
            {
                // 获取当前宠物ID
                int petId = Convert.ToInt32(
                    dgvPets.CurrentRow.Cells["PetId"].Value
                );

                // 查询成长记录
                DataTable dtGrowth = petBLL.GetGrowthRecords(petId);

                // 绑定右侧表格
                dgvGrowth.DataSource = dtGrowth;

                // 修改表头名称
                if (dgvGrowth.Columns.Contains("RecordDate"))
                    dgvGrowth.Columns["RecordDate"].HeaderText = "记录日期";

                if (dgvGrowth.Columns.Contains("Weight"))
                    dgvGrowth.Columns["Weight"].HeaderText = "体重(kg)";

                if (dgvGrowth.Columns.Contains("Length"))
                    dgvGrowth.Columns["Length"].HeaderText = "体长(cm)";

                // 隐藏无关字段
                if (dgvGrowth.Columns.Contains("RecordId"))
                    dgvGrowth.Columns["RecordId"].Visible = false;

                if (dgvGrowth.Columns.Contains("PetId"))
                    dgvGrowth.Columns["PetId"].Visible = false;
            }
        }

        // AI 成长报告
        private async void btnAIReport_Click(object sender, EventArgs e)
        {
            if (dgvPets.CurrentRow == null)
            {
                UIMessageBox.ShowWarning("请先选择需要生成报告的宠物！");
                return;
            }

            int petId = Convert.ToInt32(
                dgvPets.CurrentRow.Cells["PetId"].Value
            );

            string petName = dgvPets.CurrentRow.Cells["PetName"].Value.ToString();
            string breed = dgvPets.CurrentRow.Cells["Breed"].Value?.ToString() ?? "未知品种";

            // 计算年龄
            string ageInfo = "未知年龄";

            if (dgvPets.CurrentRow.Cells["BirthDate"].Value != DBNull.Value)
            {
                DateTime birth = Convert.ToDateTime(
                    dgvPets.CurrentRow.Cells["BirthDate"].Value
                );

                int months =
                    (DateTime.Now.Year - birth.Year) * 12 +
                    DateTime.Now.Month - birth.Month;

                ageInfo = $"{months} 个月大";
            }

            // 获取成长记录
            DataTable dtGrowth = petBLL.GetGrowthRecords(petId);
            string weightHistory = "";

            foreach (DataRow row in dtGrowth.Rows)
            {
                DateTime date = Convert.ToDateTime(row["RecordDate"]);

                weightHistory +=
                    $"- {date:yyyy年MM月dd日}：体重 {row["Weight"]} kg\n";
            }

            if (string.IsNullOrWhiteSpace(weightHistory))
                weightHistory = "暂无体重记录。";

            // AI 提示词
            string prompt = $@"
请作为宠物店营养师，为宠物【{petName}】
({breed}, {ageInfo})
生成健康周报。

数据如下：
{weightHistory}

要求：
排版清晰，专业且温暖，250字内。";

            btnAIReport.Enabled = false;
            btnAIReport.Text = "AI 正在分析中...";

            string result = await AIHelper.GetAIResponse(prompt);

            UIMessageBox.Show(
                result,
                $"✨ {petName} 的专属成长报告"
            );

            btnAIReport.Enabled = true;
            btnAIReport.Text = "✨ 生成 AI 成长报告";
        }

        private void btnSaveGrowth_Click(object sender, EventArgs e)
        {
            if (dgvPets.CurrentRow == null)
            {
                UIMessageBox.ShowWarning("请先选择宠物！");
                return;
            }

            // 验证输入
            if (!decimal.TryParse(txtWeight.Text.Trim(), out decimal weight) ||
                !decimal.TryParse(txtLength.Text.Trim(), out decimal length))
            {
                UIMessageBox.ShowError("体重和体长必须输入数字！");
                return;
            }

            int petId = Convert.ToInt32(
                dgvPets.CurrentRow.Cells["PetId"].Value
            );

            // 保存成长记录
            if (petBLL.AddGrowthRecord(
                petId,
                dpRecordDate.Value,
                weight,
                length))
            {
                UIMessageBox.ShowSuccess("成长数据保存成功！");

                txtWeight.Text = "";
                txtLength.Text = "";

                // 刷新右侧表格
                dgvPets_CellClick(null, null);
            }
        }
    }
}