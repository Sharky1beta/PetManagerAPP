namespace PetManagerApp
{
    partial class FrmFeeding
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dgvPets = new Sunny.UI.UIDataGridView();
            this.dgvFeeding = new Sunny.UI.UIDataGridView();
            this.dpFeedTime = new Sunny.UI.UITimePicker();
            this.txtAmount = new Sunny.UI.UITextBox();
            this.txtReaction = new Sunny.UI.UITextBox();
            this.txtFoodType = new Sunny.UI.UITextBox();
            this.uiLabel1 = new Sunny.UI.UILabel();
            this.uiLabel2 = new Sunny.UI.UILabel();
            this.uiLabel3 = new Sunny.UI.UILabel();
            this.btnSaveFeeding = new Sunny.UI.UIButton();
            this.btnAIFeedingPlan = new Sunny.UI.UIButton();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPets)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFeeding)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvPets
            // 
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.dgvPets.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvPets.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPets.BackgroundColor = System.Drawing.Color.White;
            this.dgvPets.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(160)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvPets.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvPets.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvPets.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvPets.EnableHeadersVisualStyles = false;
            this.dgvPets.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.dgvPets.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(160)))), ((int)(((byte)(255)))));
            this.dgvPets.Location = new System.Drawing.Point(27, 75);
            this.dgvPets.Name = "dgvPets";
            this.dgvPets.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle4.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(160)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvPets.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.dgvPets.RowHeadersWidth = 62;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.dgvPets.RowsDefaultCellStyle = dataGridViewCellStyle5;
            this.dgvPets.RowTemplate.Height = 30;
            this.dgvPets.SelectedIndex = -1;
            this.dgvPets.Size = new System.Drawing.Size(893, 301);
            this.dgvPets.StripeOddColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.dgvPets.TabIndex = 1;
            this.dgvPets.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPets_CellClick);
            // 
            // dgvFeeding
            // 
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.dgvFeeding.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle6;
            this.dgvFeeding.BackgroundColor = System.Drawing.Color.White;
            this.dgvFeeding.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(160)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle7.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            dataGridViewCellStyle7.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvFeeding.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
            this.dgvFeeding.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle8.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            dataGridViewCellStyle8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvFeeding.DefaultCellStyle = dataGridViewCellStyle8;
            this.dgvFeeding.EnableHeadersVisualStyles = false;
            this.dgvFeeding.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.dgvFeeding.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(160)))), ((int)(((byte)(255)))));
            this.dgvFeeding.Location = new System.Drawing.Point(27, 411);
            this.dgvFeeding.Name = "dgvFeeding";
            this.dgvFeeding.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle9.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            dataGridViewCellStyle9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            dataGridViewCellStyle9.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(160)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle9.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvFeeding.RowHeadersDefaultCellStyle = dataGridViewCellStyle9;
            this.dgvFeeding.RowHeadersWidth = 62;
            dataGridViewCellStyle10.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle10.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.dgvFeeding.RowsDefaultCellStyle = dataGridViewCellStyle10;
            this.dgvFeeding.RowTemplate.Height = 30;
            this.dgvFeeding.SelectedIndex = -1;
            this.dgvFeeding.Size = new System.Drawing.Size(442, 415);
            this.dgvFeeding.StripeOddColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.dgvFeeding.TabIndex = 2;
            // 
            // dpFeedTime
            // 
            this.dpFeedTime.FillColor = System.Drawing.Color.White;
            this.dpFeedTime.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.dpFeedTime.Location = new System.Drawing.Point(625, 559);
            this.dpFeedTime.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dpFeedTime.MaxLength = 8;
            this.dpFeedTime.MinimumSize = new System.Drawing.Size(63, 0);
            this.dpFeedTime.Name = "dpFeedTime";
            this.dpFeedTime.Padding = new System.Windows.Forms.Padding(0, 0, 30, 2);
            this.dpFeedTime.Size = new System.Drawing.Size(275, 29);
            this.dpFeedTime.SymbolDropDown = 61555;
            this.dpFeedTime.SymbolNormal = 61555;
            this.dpFeedTime.SymbolSize = 24;
            this.dpFeedTime.TabIndex = 3;
            this.dpFeedTime.Text = "16:52:46";
            this.dpFeedTime.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.dpFeedTime.TimeCultureInfo = new System.Globalization.CultureInfo("zh-CN");
            this.dpFeedTime.Value = new System.DateTime(2026, 4, 30, 16, 52, 46, 394);
            this.dpFeedTime.Watermark = "";
            // 
            // txtAmount
            // 
            this.txtAmount.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtAmount.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.txtAmount.Location = new System.Drawing.Point(750, 672);
            this.txtAmount.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtAmount.MinimumSize = new System.Drawing.Size(1, 16);
            this.txtAmount.Name = "txtAmount";
            this.txtAmount.Padding = new System.Windows.Forms.Padding(5);
            this.txtAmount.ShowText = false;
            this.txtAmount.Size = new System.Drawing.Size(150, 29);
            this.txtAmount.TabIndex = 4;
            this.txtAmount.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txtAmount.Watermark = "";
            // 
            // txtReaction
            // 
            this.txtReaction.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtReaction.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.txtReaction.Location = new System.Drawing.Point(750, 742);
            this.txtReaction.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtReaction.MinimumSize = new System.Drawing.Size(1, 16);
            this.txtReaction.Name = "txtReaction";
            this.txtReaction.Padding = new System.Windows.Forms.Padding(5);
            this.txtReaction.ShowText = false;
            this.txtReaction.Size = new System.Drawing.Size(150, 29);
            this.txtReaction.TabIndex = 5;
            this.txtReaction.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txtReaction.Watermark = "";
            // 
            // txtFoodType
            // 
            this.txtFoodType.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtFoodType.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.txtFoodType.Location = new System.Drawing.Point(750, 608);
            this.txtFoodType.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtFoodType.MinimumSize = new System.Drawing.Size(1, 16);
            this.txtFoodType.Name = "txtFoodType";
            this.txtFoodType.Padding = new System.Windows.Forms.Padding(5);
            this.txtFoodType.ShowText = false;
            this.txtFoodType.Size = new System.Drawing.Size(150, 29);
            this.txtFoodType.TabIndex = 5;
            this.txtFoodType.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txtFoodType.Watermark = "";
            // 
            // uiLabel1
            // 
            this.uiLabel1.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel1.Location = new System.Drawing.Point(591, 614);
            this.uiLabel1.Name = "uiLabel1";
            this.uiLabel1.Size = new System.Drawing.Size(125, 23);
            this.uiLabel1.TabIndex = 6;
            this.uiLabel1.Text = "食物/品牌";
            // 
            // uiLabel2
            // 
            this.uiLabel2.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel2.Location = new System.Drawing.Point(589, 672);
            this.uiLabel2.Name = "uiLabel2";
            this.uiLabel2.Size = new System.Drawing.Size(115, 23);
            this.uiLabel2.TabIndex = 7;
            this.uiLabel2.Text = "分量";
            // 
            // uiLabel3
            // 
            this.uiLabel3.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel3.Location = new System.Drawing.Point(589, 742);
            this.uiLabel3.Name = "uiLabel3";
            this.uiLabel3.Size = new System.Drawing.Size(115, 23);
            this.uiLabel3.TabIndex = 8;
            this.uiLabel3.Text = "宠物反应";
            // 
            // btnSaveFeeding
            // 
            this.btnSaveFeeding.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSaveFeeding.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnSaveFeeding.Location = new System.Drawing.Point(668, 804);
            this.btnSaveFeeding.MinimumSize = new System.Drawing.Size(1, 1);
            this.btnSaveFeeding.Name = "btnSaveFeeding";
            this.btnSaveFeeding.Size = new System.Drawing.Size(232, 35);
            this.btnSaveFeeding.TabIndex = 9;
            this.btnSaveFeeding.Text = "🍖 记录今日伙食";
            this.btnSaveFeeding.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnSaveFeeding.Click += new System.EventHandler(this.btnSaveFeeding_Click);
            // 
            // btnAIFeedingPlan
            // 
            this.btnAIFeedingPlan.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAIFeedingPlan.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnAIFeedingPlan.Location = new System.Drawing.Point(595, 865);
            this.btnAIFeedingPlan.MinimumSize = new System.Drawing.Size(1, 1);
            this.btnAIFeedingPlan.Name = "btnAIFeedingPlan";
            this.btnAIFeedingPlan.Size = new System.Drawing.Size(305, 35);
            this.btnAIFeedingPlan.TabIndex = 10;
            this.btnAIFeedingPlan.Text = "✨ 获取 AI 专属喂养方案";
            this.btnAIFeedingPlan.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnAIFeedingPlan.Click += new System.EventHandler(this.btnAIFeedingPlan_Click);
            // 
            // FrmFeeding
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(943, 990);
            this.Controls.Add(this.btnAIFeedingPlan);
            this.Controls.Add(this.btnSaveFeeding);
            this.Controls.Add(this.uiLabel3);
            this.Controls.Add(this.uiLabel2);
            this.Controls.Add(this.uiLabel1);
            this.Controls.Add(this.txtReaction);
            this.Controls.Add(this.txtFoodType);
            this.Controls.Add(this.txtAmount);
            this.Controls.Add(this.dpFeedTime);
            this.Controls.Add(this.dgvFeeding);
            this.Controls.Add(this.dgvPets);
            this.Name = "FrmFeeding";
            this.Text = "喂食记录页";
            this.ZoomScaleRect = new System.Drawing.Rectangle(22, 22, 800, 450);
            this.Load += new System.EventHandler(this.FrmFeeding_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPets)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFeeding)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Sunny.UI.UIDataGridView dgvPets;
        private Sunny.UI.UIDataGridView dgvFeeding;
        private Sunny.UI.UITimePicker dpFeedTime;
        private Sunny.UI.UITextBox txtAmount;
        private Sunny.UI.UITextBox txtReaction;
        private Sunny.UI.UITextBox txtFoodType;
        private Sunny.UI.UILabel uiLabel1;
        private Sunny.UI.UILabel uiLabel2;
        private Sunny.UI.UILabel uiLabel3;
        private Sunny.UI.UIButton btnSaveFeeding;
        private Sunny.UI.UIButton btnAIFeedingPlan;
    }
}