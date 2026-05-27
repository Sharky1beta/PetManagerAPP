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
using System.IO;
using System.Text;

namespace PetManagerApp
{
    public partial class FrmFinance : UIForm
    {
        private BLL.FinanceBLL financeBLL = new BLL.FinanceBLL();

        public FrmFinance()
        {
            InitializeComponent();
        }

        private void FrmFinance_Load(object sender, EventArgs e)
        {
            FrmFinance frmFinance = new FrmFinance();
            // frmFinance.ShowDialog();

            // 获取当前日期
            DateTime now = DateTime.Now;

            // 设置开始日期为本月第一天
            dpStart.Value = new DateTime(now.Year, now.Month, 1);

            // 设置结束日期为今天
            dpEnd.Value = now;

            // 默认加载报表
            btnSearch_Click(null, null);
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            // 获取查询时间段
            DateTime start = dpStart.Value;
            DateTime end = dpEnd.Value;

            if (start > end)
            {
                UIMessageBox.ShowWarning("开始时间不能晚于结束时间！");
                return;
            }

            // 获取财务流水数据
            DataTable dtFlow = financeBLL.GetFinancialFlow(start, end);

            // 绑定表格
            dgvFinance.DataSource = dtFlow;

            // 统计收入和支出
            decimal totalIncome = 0;
            decimal totalExpense = 0;

            foreach (DataRow row in dtFlow.Rows)
            {
                decimal amount = Convert.ToDecimal(row["交易金额"]);
                string type = row["收支类型"].ToString();

                if (type == "收入")
                {
                    totalIncome += amount;
                }
                else if (type == "支出")
                {
                    totalExpense += Math.Abs(amount);
                }
            }

            // 计算净利润
            decimal totalProfit = totalIncome - totalExpense;

            lblIncome.Text = "本期总收入：+ ¥" + totalIncome.ToString("N2");
            lblExpense.Text = "本期总支出：- ¥" + totalExpense.ToString("N2");
            lblProfit.Text = "本期净利润：= ¥" + totalProfit.ToString("N2");

            // 设置利润颜色
            lblProfit.ForeColor = totalProfit >= 0
                ? Color.FromArgb(180, 50, 50)
                : Color.FromArgb(43, 91, 77);
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            // 检查是否有数据可导出
            if (dgvFinance.Rows.Count == 0 || dgvFinance.DataSource == null)
            {
                UIMessageBox.ShowWarning("当前没有可导出的财务数据！");
                return;
            }

            // 保存文件对话框
            SaveFileDialog saveDialog = new SaveFileDialog();
            saveDialog.Filter = "Excel CSV表格文件 (*.csv)|*.csv";
            saveDialog.Title = "导出财务流水";
            saveDialog.FileName = "PETS_MANAGER_财务账本_" + DateTime.Now.ToString("yyyyMMdd");

            if (saveDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    StringBuilder sb = new StringBuilder();

                    // 写入表头
                    for (int i = 0; i < dgvFinance.Columns.Count; i++)
                    {
                        if (dgvFinance.Columns[i].Visible)
                        {
                            sb.Append(dgvFinance.Columns[i].HeaderText + ",");
                        }
                    }
                    sb.AppendLine();

                    // 写入数据行
                    for (int i = 0; i < dgvFinance.Rows.Count; i++)
                    {
                        for (int j = 0; j < dgvFinance.Columns.Count; j++)
                        {
                            if (dgvFinance.Columns[j].Visible)
                            {
                                string cellValue = dgvFinance.Rows[i].Cells[j].Value?.ToString() ?? "";

                                // 防止 CSV 格式被逗号破坏
                                cellValue = cellValue.Replace(",", " ");

                                sb.Append(cellValue + ",");
                            }
                        }
                        sb.AppendLine();
                    }

                    // 保存文件（防止中文乱码）
                    File.WriteAllText(saveDialog.FileName, sb.ToString(), Encoding.UTF8);

                    UIMessageBox.ShowSuccess("账本导出成功！");
                }
                catch (Exception ex)
                {
                    UIMessageBox.ShowError("导出失败：" + ex.Message);
                }
            }
        }
    }
}