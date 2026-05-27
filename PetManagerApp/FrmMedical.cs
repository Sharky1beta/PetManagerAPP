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
    public partial class FrmMedical : UIForm
    {
        private BLL.PetBLL petBLL = new BLL.PetBLL();
        private BLL.MedicalBLL medicalBLL = new BLL.MedicalBLL();

        public FrmMedical()
        {
            InitializeComponent();
        }

        // 美化宠物列表
        private void BeautifyPetsGrid()
        {
            // 隐藏无关字段
            string[] hideCols =
            {
                "PetId", "MemberId", "CreatedByEmployeeId",
                "CreateTime", "NextVaccineDate", "NextCheckupDate"
            };

            foreach (var col in hideCols)
            {
                if (dgvPets.Columns.Contains(col))
                    dgvPets.Columns[col].Visible = false;
            }

            // 修改表头名称
            if (dgvPets.Columns.Contains("PetName")) dgvPets.Columns["PetName"].HeaderText = "宠物昵称";
            if (dgvPets.Columns.Contains("Species")) dgvPets.Columns["Species"].HeaderText = "物种";
            if (dgvPets.Columns.Contains("Breed")) dgvPets.Columns["Breed"].HeaderText = "品种";
            if (dgvPets.Columns.Contains("BirthDate")) dgvPets.Columns["BirthDate"].HeaderText = "出生日期";
            if (dgvPets.Columns.Contains("Gender")) dgvPets.Columns["Gender"].HeaderText = "性别";
            if (dgvPets.Columns.Contains("OwnerName")) dgvPets.Columns["OwnerName"].HeaderText = "家长姓名";
            if (dgvPets.Columns.Contains("Phone")) dgvPets.Columns["Phone"].HeaderText = "联系电话";

            // 设置表格样式
            dgvPets.DefaultCellStyle.ForeColor = Color.Black;
            dgvPets.AllowUserToAddRows = false;
        }

        // 美化病历表
        private void BeautifyMedicalGrid()
        {
            if (dgvMedical.Columns.Contains("RecordId"))
                dgvMedical.Columns["RecordId"].Visible = false;

            if (dgvMedical.Columns.Contains("PetId"))
                dgvMedical.Columns["PetId"].Visible = false;

            dgvMedical.DefaultCellStyle.ForeColor = Color.Black;
            dgvMedical.AllowUserToAddRows = false;
        }

        private void FrmMedical_Load(object sender, EventArgs e)
        {
            // 加载宠物列表
            dgvPets.DataSource = petBLL.GetAllPets();

            // 表格美化
            BeautifyPetsGrid();

            if (dgvPets.Columns["PetId"] != null)
                dgvPets.Columns["PetId"].Visible = false;

            // 初始化日期
            dpRecordDate.Value = DateTime.Now;
        }

        private void dgvPets_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            // 获取宠物ID
            int petId = Convert.ToInt32(
                dgvPets.Rows[e.RowIndex].Cells["PetId"].Value
            );

            // 加载病历记录
            dgvMedical.DataSource = medicalBLL.GetMedicalRecords(petId);

            // 美化病历表
            BeautifyMedicalGrid();

            if (dgvMedical.Columns["RecordId"] != null)
                dgvMedical.Columns["RecordId"].Visible = false;

            if (dgvMedical.Columns["PetId"] != null)
                dgvMedical.Columns["PetId"].Visible = false;
        }

        private async void btnAIMedical_Click(object sender, EventArgs e)
        {
            // 判断是否选中病历
            if (dgvMedical.CurrentRow == null)
            {
                UIMessageBox.ShowWarning("请先在右侧选中一条病历！");
                return;
            }

            // 获取病历信息
            string date = dgvMedical.CurrentRow.Cells["就诊日期"].Value?.ToString() ?? "未知日期";
            string symptom = dgvMedical.CurrentRow.Cells["症状/项目"].Value?.ToString() ?? "无";
            string diagnosis = dgvMedical.CurrentRow.Cells["诊断结果"].Value?.ToString() ?? "无";
            string treatment = dgvMedical.CurrentRow.Cells["处方/建议"].Value?.ToString() ?? "无";

            // 获取宠物名称
            string petName = dgvPets.CurrentRow.Cells["PetName"].Value.ToString();

            // AI 提示词
            string prompt = $@"
你现在是顶级三甲宠物医院的主治医师。
宠物（名字叫 {petName}）在 {date} 进行了一次诊疗。

病历如下：
- 症状：{symptom}
- 诊断结果：{diagnosis}
- 处方建议：{treatment}

请用通俗易懂的话：
1. 翻译病历内容
2. 简单解释原因
3. 给出护理建议

语气专业温和，控制在350字内。";

            btnAIMedical.Enabled = false;
            btnAIMedical.Text = "AI 医生分析中...";

            string result = await AIHelper.GetAIResponse(prompt);

            UIMessageBox.Show(result, $"✨ {petName} 的病历解读");

            btnAIMedical.Enabled = true;
            btnAIMedical.Text = "✨ AI 辅助诊断";
        }

        private void btnSaveMedical_Click(object sender, EventArgs e)
        {
            // 判断是否选中宠物
            if (dgvPets.CurrentRow == null)
            {
                UIMessageBox.ShowWarning("请先选择宠物！");
                return;
            }

            string symptom = txtSymptom.Text.Trim();
            string diag = txtDiagnosis.Text.Trim();
            string treat = txtTreatment.Text.Trim();

            // 必填项检查
            if (string.IsNullOrEmpty(symptom) || string.IsNullOrEmpty(diag))
            {
                UIMessageBox.ShowError("症状和诊断结果不能为空！");
                return;
            }

            int petId = Convert.ToInt32(
                dgvPets.CurrentRow.Cells["PetId"].Value
            );

            // 保存病历
            if (medicalBLL.AddMedicalRecord(
                petId,
                dpRecordDate.Value,
                symptom,
                diag,
                treat))
            {
                UIMessageBox.ShowSuccess("病历保存成功！");

                txtSymptom.Text = "";
                txtDiagnosis.Text = "";
                txtTreatment.Text = "";

                // 刷新病历表
                dgvMedical.DataSource = medicalBLL.GetMedicalRecords(petId);

                if (dgvMedical.Columns["RecordId"] != null)
                    dgvMedical.Columns["RecordId"].Visible = false;

                if (dgvMedical.Columns["PetId"] != null)
                    dgvMedical.Columns["PetId"].Visible = false;
            }
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            if (dgvMedical.Rows.Count == 0)
            {
                UIMessageBox.ShowWarning("当前没有可导出的病历数据！");
                return;
            }

            try
            {
                SaveFileDialog sfd = new SaveFileDialog();
                sfd.Filter = "Excel CSV工作表 (*.csv)|*.csv";
                sfd.FileName = "病历报表_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".csv";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    using (System.IO.StreamWriter sw =
                        new System.IO.StreamWriter(
                            sfd.FileName,
                            false,
                            new System.Text.UTF8Encoding(true)))
                    {
                        // 写入表头
                        string header = "";

                        for (int i = 0; i < dgvMedical.Columns.Count; i++)
                        {
                            if (dgvMedical.Columns[i].Visible)
                            {
                                header += dgvMedical.Columns[i].HeaderText + ",";
                            }
                        }

                        sw.WriteLine(header.TrimEnd(','));

                        // 写入数据
                        for (int i = 0; i < dgvMedical.Rows.Count; i++)
                        {
                            string rowStr = "";

                            for (int j = 0; j < dgvMedical.Columns.Count; j++)
                            {
                                if (dgvMedical.Columns[j].Visible)
                                {
                                    string cellValue =
                                        dgvMedical.Rows[i].Cells[j].Value?
                                        .ToString()
                                        .Replace(",", "，") ?? "";

                                    rowStr += cellValue + ",";
                                }
                            }

                            sw.WriteLine(rowStr.TrimEnd(','));
                        }
                    }

                    UIMessageBox.ShowSuccess(
                        "导出成功！\n文件位置：" + sfd.FileName
                    );
                }
            }
            catch (Exception ex)
            {
                UIMessageBox.ShowError(
                    "导出失败：" + ex.Message
                );
            }
        }
    }
}