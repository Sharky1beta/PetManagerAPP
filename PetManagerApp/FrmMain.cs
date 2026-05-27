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
using System.IO;   // 文件读写
using System.Text; // 防止中文乱码
using Sunny.UI;

namespace PetManagerApp
{
    public partial class FrmMain : UIForm
    {
        // 实例化业务层对象
        private DashboardBLL dashboardBLL = new DashboardBLL();

        public FrmMain()
        {
            InitializeComponent();
            this.Style = Sunny.UI.UIStyle.Custom;
        }

        // 初始化主页柱状图
        private void InitExpenseChart()
        {
            try
            {
                Sunny.UI.UIBarOption option = new Sunny.UI.UIBarOption();

                option.Title = new Sunny.UI.UITitle();
                option.Title.Text = "2026 年度各月净利润趋势";
                option.Title.Left = Sunny.UI.UILeftAlignment.Center;

                // 设置 X 轴（月）
                option.XAxis.Data.Clear();
                option.XAxis.Data.AddRange(new string[]
                {
                    "1月", "2月", "3月", "4月", "5月", "6月",
                    "7月", "8月", "9月", "10月", "11月", "12月"
                });

                // 盈利数据
                var seriesProfit = new Sunny.UI.UIBarSeries();
                seriesProfit.Name = "盈利 (元)";

                // 亏损数据
                var seriesLoss = new Sunny.UI.UIBarSeries();
                seriesLoss.Name = "亏损 (元)";

                // 获取年度利润数据
                Dictionary<int, decimal> monthlyProfits = dashboardBLL.GetMonthlyProfits(2026);

                // 按月处理数据
                for (int month = 1; month <= 12; month++)
                {
                    double profit = Convert.ToDouble(monthlyProfits[month]);

                    if (profit >= 0)
                    {
                        seriesProfit.AddData(profit);
                        seriesLoss.AddData(0);
                    }
                    else
                    {
                        seriesProfit.AddData(0);
                        seriesLoss.AddData(profit);
                    }
                }

                // 添加到图表
                option.Series.Add(seriesProfit);
                option.Series.Add(seriesLoss);

                // 设置图表
                chartExpense.SetOption(option);
                chartExpense.Refresh();
            }
            catch (Exception ex)
            {
                Sunny.UI.UIMessageBox.ShowError("利润图表渲染失败：" + ex.Message);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            FrmMember memberForm = new FrmMember();
            memberForm.Show();

            LoadReminders();
            LoadDashboardData();
        }

        private void FrmMain_Load(object sender, EventArgs e)
        {
            lblCurrentUser.Text = $"当前操作员：【{UserSession.CurrentRealName}】  身份：[{UserSession.CurrentRole}]";

            LoadDashboardData(); // 刷新顶部数据
            InitExpenseChart();  // 初始化图表
        }

        private void LoadReminders()
        {
            MedicalBLL bll = new MedicalBLL();

            // 查询未来 7 天提醒
            // dgvReminders.DataSource = bll.GetUpcomingReminders(7);
        }

        private void btnStore_Click(object sender, EventArgs e)
        {
            FrmStore storeForm = new FrmStore();
            storeForm.ShowDialog();

            LoadReminders();
            LoadDashboardData();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            // 退出确认
            DialogResult result = MessageBox.Show(
                "您确定要退出当前账号并返回登录界面吗？",
                "退出提示",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                // 重启程序并返回登录页
                Application.Restart();
            }
        }

        // 刷新顶部数据卡片
        private void LoadDashboardData()
        {
            try
            {
                // 获取收入和支出
                decimal weekIncome = dashboardBLL.GetWeekIncome();
                decimal weekExpense = dashboardBLL.GetWeekExpense();

                // 计算利润
                decimal weekProfit = weekIncome - weekExpense;

                // 收入显示
                lblIncome.Text = "¥" + weekIncome.ToString("N2");
                lblIncome.ForeColor = Color.MediumSeaGreen;

                // 支出显示
                lblExpense.Text = "¥" + weekExpense.ToString("N2");
                lblExpense.ForeColor = Color.IndianRed;

                // 利润显示
                lblProfit.Text = "¥" + weekProfit.ToString("N2");

                if (weekProfit >= 0)
                {
                    lblProfit.ForeColor = Color.MediumSeaGreen;
                }
                else
                {
                    lblProfit.ForeColor = Color.IndianRed;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("获取看板数据失败：" + ex.Message);
            }
        }

        private void btnFinance_Click(object sender, EventArgs e)
        {
            // 打开财务中心
            FrmFinance frmFinance = new FrmFinance();
            frmFinance.ShowDialog();

            LoadReminders();
            LoadDashboardData();
        }

        private void uiButton1_Click(object sender, EventArgs e)
        {
            FrmPetArchive frmArchive = new FrmPetArchive();
            frmArchive.ShowDialog();

            LoadReminders();
            LoadDashboardData();
        }

        private void uiButton3_Click(object sender, EventArgs e)
        {
            FrmFeeding frmFeeding = new FrmFeeding();
            frmFeeding.ShowDialog();

            LoadReminders();
            LoadDashboardData();
        }

        private void uiButton2_Click(object sender, EventArgs e)
        {
            FrmMedical frmMedical = new FrmMedical();
            frmMedical.ShowDialog();

            LoadReminders();
            LoadDashboardData();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            try
            {
                // 刷新顶部数据
                LoadDashboardData();

                // 刷新图表
                InitExpenseChart();

                Sunny.UI.UIMessageBox.ShowSuccess("数据及图表已更新！");
            }
            catch (Exception ex)
            {
                Sunny.UI.UIMessageBox.ShowError("刷新失败，请检查数据库连接：" + ex.Message);
            }
        }
    }
}