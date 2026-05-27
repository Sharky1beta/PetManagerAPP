using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using PetManagerApp.BLL;
using PetManagerApp.Models;
using Sunny.UI;

namespace PetManagerApp
{
    public partial class FrmStore : UIForm
    {
        private PurchaseBLL bll = new PurchaseBLL();

        public FrmStore()
        {
            InitializeComponent();
        }

      

        // ====== 1. 网页跳转代码 ======
        private void btnTaobao_Click(object sender, EventArgs e) { OpenWebPage("https://www.taobao.com"); }
        private void btnJD_Click(object sender, EventArgs e) { OpenWebPage("https://www.jd.com"); }
        private void btnPDD_Click(object sender, EventArgs e) { OpenWebPage("https://pinduoduo.com/"); }
        private void pic1688_Click(object sender, EventArgs e)   {   Process.Start(new ProcessStartInfo("https://www.1688.com") { UseShellExecute = true });   }

        private void btnAmazon_Click(object sender, EventArgs e)
        {
            Process.Start(new ProcessStartInfo("https://www.amazon.com/-/zh/") { UseShellExecute = true });
        }

        private void btnXY_Click(object sender, EventArgs e)
        {
            Process.Start(new ProcessStartInfo("https://www.goofish.com/") { UseShellExecute = true });
        }

        private void btnTM_Click(object sender, EventArgs e)
        {
            Process.Start(new ProcessStartInfo("https://www.tmall.com/") { UseShellExecute = true });
        }

        private void OpenWebPage(string url)
        {
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo { FileName = url, UseShellExecute = true };
                Process.Start(psi);
            }
            catch (Exception ex) { MessageBox.Show("打开网页失败：" + ex.Message); }
        }

        // ====== 2. “记账”代码 ======
        private void btnAddOrder_Click(object sender, EventArgs e)
        {
            PurchaseOrder order = new PurchaseOrder();
            order.PlatformOrderId = txtPlatformOrderId.Text.Trim();
            order.Platform = cmbPlatform.Text;
            order.ItemName = txtItemName.Text;

            // 安全转换数字，防止店员填字母报错
            int qty = 1;
            int.TryParse(txtQuantity.Text, out qty);
            order.Quantity = qty;

            decimal cost = 0;
            decimal.TryParse(txtTotalCost.Text, out cost);
            order.TotalCost = cost;

            // 让 BLL 去处理
            string msg = bll.AddPurchaseOrder(order);
            MessageBox.Show(msg);

            // 如果记账成功，清空输入框并刷新表格
            if (msg.Contains("成功"))
            {
                txtPlatformOrderId.Text = ""; // 成功后清空
                txtItemName.Text = "";
                txtQuantity.Text = "1";
                txtTotalCost.Text = "";
                LoadOrders();
            }
        }

        // ====== 3. 刷新下半部分表格的方法 ======
        private void LoadOrders()
        {
            List<PurchaseOrder> list = bll.GetAllOrders();
            dgvOrders.DataSource = list;

            if (dgvOrders.Columns.Count > 0)
            {
                dgvOrders.Columns["OrderId"].Visible = false; // 隐藏ID
                dgvOrders.Columns["PlatformOrderId"].HeaderText = "平台单号";
                dgvOrders.Columns["Platform"].HeaderText = "采购平台";
                dgvOrders.Columns["ItemName"].HeaderText = "商品名称";
                dgvOrders.Columns["Quantity"].HeaderText = "数量";
                dgvOrders.Columns["TotalCost"].HeaderText = "总花费(元)";
                dgvOrders.Columns["OrderStatus"].HeaderText = "物流状态";
                dgvOrders.Columns["OrderDate"].HeaderText = "下单时间";
                dgvOrders.Columns["Remark"].Visible = false;

                dgvOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvOrders.AllowUserToAddRows = false;
                dgvOrders.ReadOnly = true;
                dgvOrders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvOrders.BackgroundColor = Color.White;
                dgvOrders.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245);
            }
        }

        private void FrmStore_Load_1(object sender, EventArgs e)
        {
            cmbPlatform.SelectedIndex = 0; // 默认选中第一个平台
            LoadOrders();
        }
    }
}