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
    public partial class FrmFeeding : UIForm
    {
        private BLL.PetBLL petBLL = new BLL.PetBLL();              // 获取宠物列表
        private BLL.FeedingBLL feedingBLL = new BLL.FeedingBLL();  // 获取喂养记录

        public FrmFeeding()
        {
            InitializeComponent();
        }

        // 美化左侧宠物列表
        private void BeautifyPetsGrid()
        {
            // 隐藏无关字段
            string[] hideCols = { "PetId", "MemberId", "CreatedByEmployeeId", "CreateTime", "NextVaccineDate", "NextCheckupDate" };
            foreach (var col in hideCols)
            {
                if (dgvPets.Columns.Contains(col))
                    dgvPets.Columns[col].Visible = false;
            }

            // 修改表头名称
            if (dgvPets.Columns.Contains("PetName")) dgvPets.Columns["PetName"].HeaderText = "宠物昵称";
            if (dgvPets.Columns.Contains("Species")) dgvPets.Columns["Species"].HeaderText = "物种";
            if (dgvPets.Columns.Contains("Breed")) dgvPets.Columns["Breed"].HeaderText = "品种";
            if (dgvPets.Columns.Contains("Gender")) dgvPets.Columns["Gender"].HeaderText = "性别";

            // 设置表格样式
            dgvPets.DefaultCellStyle.ForeColor = Color.Black;
            dgvPets.AllowUserToAddRows = false;
        }

        // 美化右侧喂养记录表
        private void BeautifyFeedingGrid()
        {
            // 隐藏主键字段
            if (dgvFeeding.Columns.Contains("RecordId")) dgvFeeding.Columns["RecordId"].Visible = false;
            if (dgvFeeding.Columns.Contains("PetId")) dgvFeeding.Columns["PetId"].Visible = false;

            // 修改列名
            if (dgvFeeding.Columns.Contains("FeedTime")) dgvFeeding.Columns["FeedTime"].HeaderText = "喂食时间";
            if (dgvFeeding.Columns.Contains("FoodType")) dgvFeeding.Columns["FoodType"].HeaderText = "食物/品牌";
            if (dgvFeeding.Columns.Contains("Amount")) dgvFeeding.Columns["Amount"].HeaderText = "分量";
            if (dgvFeeding.Columns.Contains("Reaction")) dgvFeeding.Columns["Reaction"].HeaderText = "宠物反应";

            // 设置表格样式
            dgvFeeding.DefaultCellStyle.ForeColor = Color.Black;
            dgvFeeding.AllowUserToAddRows = false;
        }

        private void FrmFeeding_Load(object sender, EventArgs e)
        {
            // 加载宠物列表
            dgvPets.DataSource = petBLL.GetAllPets();
            BeautifyPetsGrid();

            // 初始化时间控件
            dpFeedTime.Value = DateTime.Now;
        }

        private void dgvPets_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            // 获取当前宠物ID
            int petId = Convert.ToInt32(dgvPets.Rows[e.RowIndex].Cells["PetId"].Value);

            // 加载喂养记录
            dgvFeeding.DataSource = feedingBLL.GetFeedingRecords(petId);
            BeautifyFeedingGrid();
        }

        private void btnSaveFeeding_Click(object sender, EventArgs e)
        {
            if (dgvPets.CurrentRow == null)
            {
                Sunny.UI.UIMessageBox.ShowWarning("请先在左边选中要喂食的宠物！");
                return;
            }

            string foodType = txtFoodType.Text.Trim();
            string amount = txtAmount.Text.Trim();
            string reaction = txtReaction.Text.Trim();

            // 必填项检查
            if (string.IsNullOrEmpty(foodType) || string.IsNullOrEmpty(amount))
            {
                Sunny.UI.UIMessageBox.ShowError("食物和分量是必填项！");
                return;
            }

            int petId = Convert.ToInt32(dgvPets.CurrentRow.Cells["PetId"].Value);

            // 保存喂养记录
            if (feedingBLL.AddFeedingRecord(petId, dpFeedTime.Value, foodType, amount, reaction))
            {
                Sunny.UI.UIMessageBox.ShowSuccess("喂养记录已保存！");

                txtFoodType.Text = "";
                txtAmount.Text = "";
                txtReaction.Text = "";

                // 刷新右侧表格
                dgvFeeding.DataSource = feedingBLL.GetFeedingRecords(petId);
                BeautifyFeedingGrid();
            }
        }

        private async void btnAIFeedingPlan_Click(object sender, EventArgs e)
        {
            if (dgvPets.CurrentRow == null)
            {
                Sunny.UI.UIMessageBox.ShowWarning("请先在左侧选择需要生成方案的宠物！");
                return;
            }

            // 获取宠物信息
            int petId = Convert.ToInt32(dgvPets.CurrentRow.Cells["PetId"].Value);
            string petName = dgvPets.CurrentRow.Cells["PetName"].Value.ToString();
            string breed = dgvPets.CurrentRow.Cells["Breed"].Value?.ToString() ?? "未知品种";

            DataTable dtFeeding = feedingBLL.GetFeedingRecords(petId);
            string feedingHistory = "";
            int count = 0;

            // 提取最近5条记录
            foreach (DataRow row in dtFeeding.Rows)
            {
                if (count >= 5) break;

                DateTime time = Convert.ToDateTime(row["喂食时间"]);
                feedingHistory += $"- {time.ToString("MM-dd HH:mm")}：吃了 {row["分量"]} 的 {row["食物/品牌"]}。反应：{row["宠物反应"]}\n";
                count++;
            }

            if (string.IsNullOrWhiteSpace(feedingHistory))
                feedingHistory = "该宠物暂无近期记录。";

            // 生成 AI 提示词
            string prompt = $@"你现在是顶级宠物营养师。请为宠物【{petName}】({breed})制定喂养方案。近期记录如下：{feedingHistory}。请分析饮食结构并给出食谱建议，专业且温暖，300字内。";

            btnAIFeedingPlan.Enabled = false;
            btnAIFeedingPlan.Text = "AI 营养师正在分析中...";

            string result = await AIHelper.GetAIResponse(prompt);

            Sunny.UI.UIMessageBox.Show(result, $"✨ {petName} 的专属喂养方案");

            btnAIFeedingPlan.Enabled = true;
            btnAIFeedingPlan.Text = "✨ 获取 AI 专属喂养方案";
        }
    }
}