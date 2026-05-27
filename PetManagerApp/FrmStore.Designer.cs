namespace PetManagerApp
{
    partial class FrmStore
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.dgvOrders = new Sunny.UI.UIDataGridView();
            this.txtPlatformOrderId = new Sunny.UI.UITextBox();
            this.uiTextBox1 = new Sunny.UI.UITextBox();
            this.txtTotalCost = new Sunny.UI.UITextBox();
            this.uiTextBox3 = new Sunny.UI.UITextBox();
            this.txtQuantity = new Sunny.UI.UITextBox();
            this.uiTextBox4 = new Sunny.UI.UITextBox();
            this.txtItemName = new Sunny.UI.UITextBox();
            this.uiTextBox5 = new Sunny.UI.UITextBox();
            this.cmbPlatform = new Sunny.UI.UIComboBox();
            this.btnAddOrder = new Sunny.UI.UIButton();
            this.uiPanel1 = new Sunny.UI.UIPanel();
            this.btnTM = new System.Windows.Forms.Button();
            this.btnXY = new System.Windows.Forms.Button();
            this.btnAmazon = new System.Windows.Forms.Button();
            this.pic1688 = new System.Windows.Forms.Button();
            this.btnJD = new System.Windows.Forms.Button();
            this.btnPDD = new System.Windows.Forms.Button();
            this.btnTaobao = new System.Windows.Forms.Button();
            this.uiPanel2 = new Sunny.UI.UIPanel();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrders)).BeginInit();
            this.txtPlatformOrderId.SuspendLayout();
            this.txtTotalCost.SuspendLayout();
            this.txtQuantity.SuspendLayout();
            this.txtItemName.SuspendLayout();
            this.uiPanel1.SuspendLayout();
            this.uiPanel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(49, 93);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(58, 24);
            this.label2.TabIndex = 9;
            this.label2.Text = "用途";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(49, 224);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(58, 24);
            this.label3.TabIndex = 10;
            this.label3.Text = "金额";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(49, 161);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(58, 24);
            this.label4.TabIndex = 11;
            this.label4.Text = "数量";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(49, 24);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(58, 24);
            this.label5.TabIndex = 12;
            this.label5.Text = "来源";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(24, 286);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(106, 24);
            this.label6.TabIndex = 15;
            this.label6.Text = "平台单号";
            // 
            // dgvOrders
            // 
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.dgvOrders.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvOrders.BackgroundColor = System.Drawing.Color.White;
            this.dgvOrders.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(160)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvOrders.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvOrders.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvOrders.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvOrders.EnableHeadersVisualStyles = false;
            this.dgvOrders.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.dgvOrders.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(160)))), ((int)(((byte)(255)))));
            this.dgvOrders.Location = new System.Drawing.Point(608, 43);
            this.dgvOrders.Name = "dgvOrders";
            this.dgvOrders.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle4.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(160)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvOrders.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.dgvOrders.RowHeadersWidth = 62;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.dgvOrders.RowsDefaultCellStyle = dataGridViewCellStyle5;
            this.dgvOrders.RowTemplate.Height = 30;
            this.dgvOrders.SelectedIndex = -1;
            this.dgvOrders.Size = new System.Drawing.Size(768, 902);
            this.dgvOrders.StripeOddColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.dgvOrders.TabIndex = 17;
            // 
            // txtPlatformOrderId
            // 
            this.txtPlatformOrderId.Controls.Add(this.uiTextBox1);
            this.txtPlatformOrderId.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtPlatformOrderId.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.txtPlatformOrderId.Location = new System.Drawing.Point(152, 275);
            this.txtPlatformOrderId.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtPlatformOrderId.MinimumSize = new System.Drawing.Size(1, 16);
            this.txtPlatformOrderId.Name = "txtPlatformOrderId";
            this.txtPlatformOrderId.Padding = new System.Windows.Forms.Padding(5);
            this.txtPlatformOrderId.ShowText = false;
            this.txtPlatformOrderId.Size = new System.Drawing.Size(150, 35);
            this.txtPlatformOrderId.TabIndex = 17;
            this.txtPlatformOrderId.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txtPlatformOrderId.Watermark = "";
            // 
            // uiTextBox1
            // 
            this.uiTextBox1.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.uiTextBox1.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiTextBox1.Location = new System.Drawing.Point(8, 35);
            this.uiTextBox1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.uiTextBox1.MinimumSize = new System.Drawing.Size(1, 16);
            this.uiTextBox1.Name = "uiTextBox1";
            this.uiTextBox1.Padding = new System.Windows.Forms.Padding(5);
            this.uiTextBox1.ShowText = false;
            this.uiTextBox1.Size = new System.Drawing.Size(150, 35);
            this.uiTextBox1.TabIndex = 18;
            this.uiTextBox1.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.uiTextBox1.Watermark = "";
            // 
            // txtTotalCost
            // 
            this.txtTotalCost.Controls.Add(this.uiTextBox3);
            this.txtTotalCost.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtTotalCost.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.txtTotalCost.Location = new System.Drawing.Point(152, 213);
            this.txtTotalCost.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtTotalCost.MinimumSize = new System.Drawing.Size(1, 16);
            this.txtTotalCost.Name = "txtTotalCost";
            this.txtTotalCost.Padding = new System.Windows.Forms.Padding(5);
            this.txtTotalCost.ShowText = false;
            this.txtTotalCost.Size = new System.Drawing.Size(150, 35);
            this.txtTotalCost.TabIndex = 19;
            this.txtTotalCost.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txtTotalCost.Watermark = "";
            // 
            // uiTextBox3
            // 
            this.uiTextBox3.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.uiTextBox3.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiTextBox3.Location = new System.Drawing.Point(8, 35);
            this.uiTextBox3.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.uiTextBox3.MinimumSize = new System.Drawing.Size(1, 16);
            this.uiTextBox3.Name = "uiTextBox3";
            this.uiTextBox3.Padding = new System.Windows.Forms.Padding(5);
            this.uiTextBox3.ShowText = false;
            this.uiTextBox3.Size = new System.Drawing.Size(150, 35);
            this.uiTextBox3.TabIndex = 18;
            this.uiTextBox3.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.uiTextBox3.Watermark = "";
            // 
            // txtQuantity
            // 
            this.txtQuantity.Controls.Add(this.uiTextBox4);
            this.txtQuantity.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtQuantity.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.txtQuantity.Location = new System.Drawing.Point(153, 150);
            this.txtQuantity.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtQuantity.MinimumSize = new System.Drawing.Size(1, 16);
            this.txtQuantity.Name = "txtQuantity";
            this.txtQuantity.Padding = new System.Windows.Forms.Padding(5);
            this.txtQuantity.ShowText = false;
            this.txtQuantity.Size = new System.Drawing.Size(150, 35);
            this.txtQuantity.TabIndex = 20;
            this.txtQuantity.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txtQuantity.Watermark = "";
            // 
            // uiTextBox4
            // 
            this.uiTextBox4.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.uiTextBox4.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiTextBox4.Location = new System.Drawing.Point(8, 35);
            this.uiTextBox4.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.uiTextBox4.MinimumSize = new System.Drawing.Size(1, 16);
            this.uiTextBox4.Name = "uiTextBox4";
            this.uiTextBox4.Padding = new System.Windows.Forms.Padding(5);
            this.uiTextBox4.ShowText = false;
            this.uiTextBox4.Size = new System.Drawing.Size(150, 35);
            this.uiTextBox4.TabIndex = 18;
            this.uiTextBox4.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.uiTextBox4.Watermark = "";
            // 
            // txtItemName
            // 
            this.txtItemName.Controls.Add(this.uiTextBox5);
            this.txtItemName.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtItemName.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.txtItemName.Location = new System.Drawing.Point(152, 82);
            this.txtItemName.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtItemName.MinimumSize = new System.Drawing.Size(1, 16);
            this.txtItemName.Name = "txtItemName";
            this.txtItemName.Padding = new System.Windows.Forms.Padding(5);
            this.txtItemName.ShowText = false;
            this.txtItemName.Size = new System.Drawing.Size(150, 35);
            this.txtItemName.TabIndex = 21;
            this.txtItemName.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txtItemName.Watermark = "";
            // 
            // uiTextBox5
            // 
            this.uiTextBox5.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.uiTextBox5.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiTextBox5.Location = new System.Drawing.Point(8, 35);
            this.uiTextBox5.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.uiTextBox5.MinimumSize = new System.Drawing.Size(1, 16);
            this.uiTextBox5.Name = "uiTextBox5";
            this.uiTextBox5.Padding = new System.Windows.Forms.Padding(5);
            this.uiTextBox5.ShowText = false;
            this.uiTextBox5.Size = new System.Drawing.Size(150, 35);
            this.uiTextBox5.TabIndex = 18;
            this.uiTextBox5.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.uiTextBox5.Watermark = "";
            // 
            // cmbPlatform
            // 
            this.cmbPlatform.DataSource = null;
            this.cmbPlatform.FillColor = System.Drawing.Color.White;
            this.cmbPlatform.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cmbPlatform.ItemHoverColor = System.Drawing.Color.FromArgb(((int)(((byte)(155)))), ((int)(((byte)(200)))), ((int)(((byte)(255)))));
            this.cmbPlatform.Items.AddRange(new object[] {
            "淘宝",
            "京东",
            "拼多多",
            "1688",
            "亚马逊",
            "闲鱼",
            "天猫",
            "线下批发"});
            this.cmbPlatform.ItemSelectForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.cmbPlatform.Location = new System.Drawing.Point(152, 13);
            this.cmbPlatform.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cmbPlatform.MinimumSize = new System.Drawing.Size(63, 0);
            this.cmbPlatform.Name = "cmbPlatform";
            this.cmbPlatform.Padding = new System.Windows.Forms.Padding(0, 0, 30, 2);
            this.cmbPlatform.Size = new System.Drawing.Size(150, 35);
            this.cmbPlatform.SymbolSize = 24;
            this.cmbPlatform.TabIndex = 22;
            this.cmbPlatform.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.cmbPlatform.Watermark = "";
            // 
            // btnAddOrder
            // 
            this.btnAddOrder.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddOrder.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnAddOrder.Location = new System.Drawing.Point(88, 386);
            this.btnAddOrder.MinimumSize = new System.Drawing.Size(1, 1);
            this.btnAddOrder.Name = "btnAddOrder";
            this.btnAddOrder.Size = new System.Drawing.Size(172, 76);
            this.btnAddOrder.TabIndex = 23;
            this.btnAddOrder.Text = "记入账本";
            this.btnAddOrder.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnAddOrder.Click += new System.EventHandler(this.btnAddOrder_Click);
            // 
            // uiPanel1
            // 
            this.uiPanel1.Controls.Add(this.btnTM);
            this.uiPanel1.Controls.Add(this.btnXY);
            this.uiPanel1.Controls.Add(this.btnAmazon);
            this.uiPanel1.Controls.Add(this.pic1688);
            this.uiPanel1.Controls.Add(this.btnJD);
            this.uiPanel1.Controls.Add(this.btnPDD);
            this.uiPanel1.Controls.Add(this.btnTaobao);
            this.uiPanel1.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiPanel1.Location = new System.Drawing.Point(4, 40);
            this.uiPanel1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.uiPanel1.MinimumSize = new System.Drawing.Size(1, 1);
            this.uiPanel1.Name = "uiPanel1";
            this.uiPanel1.Size = new System.Drawing.Size(115, 903);
            this.uiPanel1.TabIndex = 27;
            this.uiPanel1.Text = null;
            this.uiPanel1.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnTM
            // 
            this.btnTM.BackgroundImage = global::PetManagerApp.Properties.Resources.屏幕截图_2026_05_02_011009;
            this.btnTM.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnTM.Location = new System.Drawing.Point(3, 618);
            this.btnTM.Name = "btnTM";
            this.btnTM.Size = new System.Drawing.Size(111, 104);
            this.btnTM.TabIndex = 33;
            this.btnTM.UseVisualStyleBackColor = true;
            this.btnTM.Click += new System.EventHandler(this.btnTM_Click);
            // 
            // btnXY
            // 
            this.btnXY.BackgroundImage = global::PetManagerApp.Properties.Resources.b380b5d9c7dc2cc06882837a1b04e550;
            this.btnXY.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnXY.Location = new System.Drawing.Point(5, 515);
            this.btnXY.Name = "btnXY";
            this.btnXY.Size = new System.Drawing.Size(107, 97);
            this.btnXY.TabIndex = 32;
            this.btnXY.UseVisualStyleBackColor = true;
            this.btnXY.Click += new System.EventHandler(this.btnXY_Click);
            // 
            // btnAmazon
            // 
            this.btnAmazon.BackgroundImage = global::PetManagerApp.Properties.Resources.social;
            this.btnAmazon.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnAmazon.Location = new System.Drawing.Point(5, 420);
            this.btnAmazon.Name = "btnAmazon";
            this.btnAmazon.Size = new System.Drawing.Size(107, 89);
            this.btnAmazon.TabIndex = 31;
            this.btnAmazon.UseVisualStyleBackColor = true;
            this.btnAmazon.Click += new System.EventHandler(this.btnAmazon_Click);
            // 
            // pic1688
            // 
            this.pic1688.BackgroundImage = global::PetManagerApp.Properties.Resources.屏幕截图_2_5_2026_101_www_bing_com;
            this.pic1688.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pic1688.Location = new System.Drawing.Point(9, 313);
            this.pic1688.Name = "pic1688";
            this.pic1688.Size = new System.Drawing.Size(105, 101);
            this.pic1688.TabIndex = 30;
            this.pic1688.UseVisualStyleBackColor = true;
            this.pic1688.Click += new System.EventHandler(this.pic1688_Click);
            // 
            // btnJD
            // 
            this.btnJD.BackgroundImage = global::PetManagerApp.Properties.Resources.微信图片_20260430112314_358_77;
            this.btnJD.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnJD.Location = new System.Drawing.Point(7, 106);
            this.btnJD.Name = "btnJD";
            this.btnJD.Size = new System.Drawing.Size(103, 99);
            this.btnJD.TabIndex = 29;
            this.btnJD.UseVisualStyleBackColor = true;
            this.btnJD.Click += new System.EventHandler(this.btnJD_Click);
            // 
            // btnPDD
            // 
            this.btnPDD.BackgroundImage = global::PetManagerApp.Properties.Resources.t11cede5e7b869e3e78ec72a47a;
            this.btnPDD.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnPDD.Location = new System.Drawing.Point(7, 211);
            this.btnPDD.Name = "btnPDD";
            this.btnPDD.Size = new System.Drawing.Size(107, 99);
            this.btnPDD.TabIndex = 28;
            this.btnPDD.UseVisualStyleBackColor = true;
            this.btnPDD.Click += new System.EventHandler(this.btnPDD_Click);
            // 
            // btnTaobao
            // 
            this.btnTaobao.BackgroundImage = global::PetManagerApp.Properties.Resources.alibaba;
            this.btnTaobao.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnTaobao.Location = new System.Drawing.Point(3, 0);
            this.btnTaobao.Name = "btnTaobao";
            this.btnTaobao.Size = new System.Drawing.Size(107, 100);
            this.btnTaobao.TabIndex = 27;
            this.btnTaobao.UseVisualStyleBackColor = true;
            this.btnTaobao.Click += new System.EventHandler(this.btnTaobao_Click);
            // 
            // uiPanel2
            // 
            this.uiPanel2.Controls.Add(this.btnAddOrder);
            this.uiPanel2.Controls.Add(this.label2);
            this.uiPanel2.Controls.Add(this.label3);
            this.uiPanel2.Controls.Add(this.cmbPlatform);
            this.uiPanel2.Controls.Add(this.label4);
            this.uiPanel2.Controls.Add(this.txtItemName);
            this.uiPanel2.Controls.Add(this.label5);
            this.uiPanel2.Controls.Add(this.txtQuantity);
            this.uiPanel2.Controls.Add(this.label6);
            this.uiPanel2.Controls.Add(this.txtTotalCost);
            this.uiPanel2.Controls.Add(this.txtPlatformOrderId);
            this.uiPanel2.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiPanel2.Location = new System.Drawing.Point(205, 43);
            this.uiPanel2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.uiPanel2.MinimumSize = new System.Drawing.Size(1, 1);
            this.uiPanel2.Name = "uiPanel2";
            this.uiPanel2.Size = new System.Drawing.Size(360, 900);
            this.uiPanel2.TabIndex = 28;
            this.uiPanel2.Text = null;
            this.uiPanel2.TextAlignment = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // FrmStore
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1379, 948);
            this.Controls.Add(this.uiPanel2);
            this.Controls.Add(this.uiPanel1);
            this.Controls.Add(this.dgvOrders);
            this.Name = "FrmStore";
            this.Text = "采购中心";
            this.ZoomScaleRect = new System.Drawing.Rectangle(22, 22, 1379, 948);
            this.Load += new System.EventHandler(this.FrmStore_Load_1);
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrders)).EndInit();
            this.txtPlatformOrderId.ResumeLayout(false);
            this.txtTotalCost.ResumeLayout(false);
            this.txtQuantity.ResumeLayout(false);
            this.txtItemName.ResumeLayout(false);
            this.uiPanel1.ResumeLayout(false);
            this.uiPanel2.ResumeLayout(false);
            this.uiPanel2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private Sunny.UI.UIDataGridView dgvOrders;
        private Sunny.UI.UITextBox txtPlatformOrderId;
        private Sunny.UI.UITextBox uiTextBox1;
        private Sunny.UI.UITextBox txtTotalCost;
        private Sunny.UI.UITextBox uiTextBox3;
        private Sunny.UI.UITextBox txtQuantity;
        private Sunny.UI.UITextBox uiTextBox4;
        private Sunny.UI.UITextBox txtItemName;
        private Sunny.UI.UITextBox uiTextBox5;
        private Sunny.UI.UIComboBox cmbPlatform;
        private Sunny.UI.UIButton btnAddOrder;
        private Sunny.UI.UIPanel uiPanel1;
        private Sunny.UI.UIPanel uiPanel2;
        private System.Windows.Forms.Button btnTaobao;
        private System.Windows.Forms.Button btnJD;
        private System.Windows.Forms.Button btnPDD;
        private System.Windows.Forms.Button btnTM;
        private System.Windows.Forms.Button btnXY;
        private System.Windows.Forms.Button btnAmazon;
        private System.Windows.Forms.Button pic1688;
    }
}