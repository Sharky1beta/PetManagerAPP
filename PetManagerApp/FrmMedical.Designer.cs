namespace PetManagerApp
{
    partial class FrmMedical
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle11 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle12 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle13 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle14 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle15 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle16 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle17 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle18 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle19 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle20 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dgvPets = new Sunny.UI.UIDataGridView();
            this.dgvMedical = new Sunny.UI.UIDataGridView();
            this.btnAIMedical = new Sunny.UI.UIButton();
            this.txtSymptom = new Sunny.UI.UITextBox();
            this.txtDiagnosis = new Sunny.UI.UITextBox();
            this.txtTreatment = new Sunny.UI.UITextBox();
            this.dpRecordDate = new Sunny.UI.UIDatetimePicker();
            this.btnSaveMedical = new Sunny.UI.UIButton();
            this.btnExport = new Sunny.UI.UIButton();
            this.uiLabel1 = new Sunny.UI.UILabel();
            this.uiLabel2 = new Sunny.UI.UILabel();
            this.uiLabel3 = new Sunny.UI.UILabel();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPets)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMedical)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvPets
            // 
            dataGridViewCellStyle11.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.dgvPets.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle11;
            this.dgvPets.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPets.BackgroundColor = System.Drawing.Color.White;
            this.dgvPets.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle12.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(160)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle12.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            dataGridViewCellStyle12.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle12.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle12.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle12.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvPets.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle12;
            this.dgvPets.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle13.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle13.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle13.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            dataGridViewCellStyle13.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            dataGridViewCellStyle13.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle13.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle13.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvPets.DefaultCellStyle = dataGridViewCellStyle13;
            this.dgvPets.EnableHeadersVisualStyles = false;
            this.dgvPets.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.dgvPets.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(160)))), ((int)(((byte)(255)))));
            this.dgvPets.Location = new System.Drawing.Point(26, 79);
            this.dgvPets.Name = "dgvPets";
            this.dgvPets.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle14.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle14.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle14.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            dataGridViewCellStyle14.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            dataGridViewCellStyle14.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(160)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle14.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle14.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvPets.RowHeadersDefaultCellStyle = dataGridViewCellStyle14;
            this.dgvPets.RowHeadersWidth = 62;
            dataGridViewCellStyle15.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle15.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.dgvPets.RowsDefaultCellStyle = dataGridViewCellStyle15;
            this.dgvPets.RowTemplate.Height = 30;
            this.dgvPets.SelectedIndex = -1;
            this.dgvPets.Size = new System.Drawing.Size(1014, 327);
            this.dgvPets.StripeOddColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.dgvPets.TabIndex = 2;
            this.dgvPets.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPets_CellClick);
            // 
            // dgvMedical
            // 
            dataGridViewCellStyle16.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.dgvMedical.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle16;
            this.dgvMedical.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMedical.BackgroundColor = System.Drawing.Color.White;
            this.dgvMedical.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle17.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle17.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(160)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle17.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            dataGridViewCellStyle17.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle17.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle17.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle17.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvMedical.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle17;
            this.dgvMedical.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle18.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle18.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle18.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            dataGridViewCellStyle18.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            dataGridViewCellStyle18.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle18.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle18.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvMedical.DefaultCellStyle = dataGridViewCellStyle18;
            this.dgvMedical.EnableHeadersVisualStyles = false;
            this.dgvMedical.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.dgvMedical.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(160)))), ((int)(((byte)(255)))));
            this.dgvMedical.Location = new System.Drawing.Point(26, 473);
            this.dgvMedical.Name = "dgvMedical";
            this.dgvMedical.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle19.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle19.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle19.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            dataGridViewCellStyle19.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            dataGridViewCellStyle19.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(160)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle19.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle19.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvMedical.RowHeadersDefaultCellStyle = dataGridViewCellStyle19;
            this.dgvMedical.RowHeadersWidth = 62;
            dataGridViewCellStyle20.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle20.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.dgvMedical.RowsDefaultCellStyle = dataGridViewCellStyle20;
            this.dgvMedical.RowTemplate.Height = 30;
            this.dgvMedical.SelectedIndex = -1;
            this.dgvMedical.Size = new System.Drawing.Size(559, 373);
            this.dgvMedical.StripeOddColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(243)))), ((int)(((byte)(255)))));
            this.dgvMedical.TabIndex = 4;
            // 
            // btnAIMedical
            // 
            this.btnAIMedical.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAIMedical.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnAIMedical.Location = new System.Drawing.Point(707, 932);
            this.btnAIMedical.MinimumSize = new System.Drawing.Size(1, 1);
            this.btnAIMedical.Name = "btnAIMedical";
            this.btnAIMedical.Size = new System.Drawing.Size(333, 35);
            this.btnAIMedical.TabIndex = 5;
            this.btnAIMedical.Text = "✨ AI 辅助诊断与报告解读";
            this.btnAIMedical.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnAIMedical.Click += new System.EventHandler(this.btnAIMedical_Click);
            // 
            // txtSymptom
            // 
            this.txtSymptom.AcceptsReturn = true;
            this.txtSymptom.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtSymptom.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.txtSymptom.Location = new System.Drawing.Point(683, 473);
            this.txtSymptom.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtSymptom.MinimumSize = new System.Drawing.Size(1, 16);
            this.txtSymptom.Multiline = true;
            this.txtSymptom.Name = "txtSymptom";
            this.txtSymptom.Padding = new System.Windows.Forms.Padding(5);
            this.txtSymptom.ShowText = false;
            this.txtSymptom.Size = new System.Drawing.Size(357, 80);
            this.txtSymptom.TabIndex = 6;
            this.txtSymptom.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txtSymptom.Watermark = "";
            // 
            // txtDiagnosis
            // 
            this.txtDiagnosis.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtDiagnosis.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.txtDiagnosis.Location = new System.Drawing.Point(683, 579);
            this.txtDiagnosis.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtDiagnosis.MinimumSize = new System.Drawing.Size(1, 16);
            this.txtDiagnosis.Multiline = true;
            this.txtDiagnosis.Name = "txtDiagnosis";
            this.txtDiagnosis.Padding = new System.Windows.Forms.Padding(5);
            this.txtDiagnosis.ShowText = false;
            this.txtDiagnosis.Size = new System.Drawing.Size(357, 80);
            this.txtDiagnosis.TabIndex = 7;
            this.txtDiagnosis.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txtDiagnosis.Watermark = "";
            // 
            // txtTreatment
            // 
            this.txtTreatment.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtTreatment.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.txtTreatment.Location = new System.Drawing.Point(683, 682);
            this.txtTreatment.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtTreatment.MinimumSize = new System.Drawing.Size(1, 16);
            this.txtTreatment.Multiline = true;
            this.txtTreatment.Name = "txtTreatment";
            this.txtTreatment.Padding = new System.Windows.Forms.Padding(5);
            this.txtTreatment.ShowText = false;
            this.txtTreatment.Size = new System.Drawing.Size(357, 80);
            this.txtTreatment.TabIndex = 7;
            this.txtTreatment.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.txtTreatment.Watermark = "";
            // 
            // dpRecordDate
            // 
            this.dpRecordDate.DateCultureInfo = new System.Globalization.CultureInfo("zh-CN");
            this.dpRecordDate.FillColor = System.Drawing.Color.White;
            this.dpRecordDate.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.dpRecordDate.Location = new System.Drawing.Point(840, 769);
            this.dpRecordDate.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dpRecordDate.MaxLength = 19;
            this.dpRecordDate.MinimumSize = new System.Drawing.Size(63, 0);
            this.dpRecordDate.Name = "dpRecordDate";
            this.dpRecordDate.Padding = new System.Windows.Forms.Padding(0, 0, 30, 2);
            this.dpRecordDate.Size = new System.Drawing.Size(200, 29);
            this.dpRecordDate.SymbolDropDown = 61555;
            this.dpRecordDate.SymbolNormal = 61555;
            this.dpRecordDate.SymbolSize = 24;
            this.dpRecordDate.TabIndex = 8;
            this.dpRecordDate.Text = "2026-04-30 17:28:02";
            this.dpRecordDate.TextAlignment = System.Drawing.ContentAlignment.MiddleLeft;
            this.dpRecordDate.Value = new System.DateTime(2026, 4, 30, 17, 28, 2, 180);
            this.dpRecordDate.Watermark = "";
            // 
            // btnSaveMedical
            // 
            this.btnSaveMedical.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSaveMedical.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnSaveMedical.Location = new System.Drawing.Point(817, 815);
            this.btnSaveMedical.MinimumSize = new System.Drawing.Size(1, 1);
            this.btnSaveMedical.Name = "btnSaveMedical";
            this.btnSaveMedical.Size = new System.Drawing.Size(223, 35);
            this.btnSaveMedical.TabIndex = 9;
            this.btnSaveMedical.Text = "💾 存档今日病历";
            this.btnSaveMedical.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnSaveMedical.Click += new System.EventHandler(this.btnSaveMedical_Click);
            // 
            // btnExport
            // 
            this.btnExport.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExport.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnExport.Location = new System.Drawing.Point(783, 872);
            this.btnExport.MinimumSize = new System.Drawing.Size(1, 1);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(257, 35);
            this.btnExport.TabIndex = 10;
            this.btnExport.Text = "📊 导出病历至 Excel";
            this.btnExport.TipsFont = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            // 
            // uiLabel1
            // 
            this.uiLabel1.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel1.Location = new System.Drawing.Point(611, 473);
            this.uiLabel1.Name = "uiLabel1";
            this.uiLabel1.Size = new System.Drawing.Size(65, 23);
            this.uiLabel1.TabIndex = 11;
            this.uiLabel1.Text = "症状";
            // 
            // uiLabel2
            // 
            this.uiLabel2.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel2.Location = new System.Drawing.Point(611, 579);
            this.uiLabel2.Name = "uiLabel2";
            this.uiLabel2.Size = new System.Drawing.Size(65, 23);
            this.uiLabel2.TabIndex = 12;
            this.uiLabel2.Text = "诊断";
            // 
            // uiLabel3
            // 
            this.uiLabel3.Font = new System.Drawing.Font("宋体", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.uiLabel3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(48)))), ((int)(((byte)(48)))), ((int)(((byte)(48)))));
            this.uiLabel3.Location = new System.Drawing.Point(611, 682);
            this.uiLabel3.Name = "uiLabel3";
            this.uiLabel3.Size = new System.Drawing.Size(65, 23);
            this.uiLabel3.TabIndex = 13;
            this.uiLabel3.Text = "处方";
            // 
            // FrmMedical
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1065, 1032);
            this.Controls.Add(this.uiLabel3);
            this.Controls.Add(this.uiLabel2);
            this.Controls.Add(this.uiLabel1);
            this.Controls.Add(this.txtTreatment);
            this.Controls.Add(this.txtDiagnosis);
            this.Controls.Add(this.btnExport);
            this.Controls.Add(this.btnSaveMedical);
            this.Controls.Add(this.dpRecordDate);
            this.Controls.Add(this.txtSymptom);
            this.Controls.Add(this.btnAIMedical);
            this.Controls.Add(this.dgvMedical);
            this.Controls.Add(this.dgvPets);
            this.Name = "FrmMedical";
            this.Text = "医疗记录页";
            this.ZoomScaleRect = new System.Drawing.Rectangle(22, 22, 800, 450);
            this.Load += new System.EventHandler(this.FrmMedical_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPets)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMedical)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Sunny.UI.UIDataGridView dgvPets;
        private Sunny.UI.UIDataGridView dgvMedical;
        private Sunny.UI.UIButton btnAIMedical;
        private Sunny.UI.UITextBox txtSymptom;
        private Sunny.UI.UITextBox txtDiagnosis;
        private Sunny.UI.UITextBox txtTreatment;
        private Sunny.UI.UIDatetimePicker dpRecordDate;
        private Sunny.UI.UIButton btnSaveMedical;
        private Sunny.UI.UIButton btnExport;
        private Sunny.UI.UILabel uiLabel1;
        private Sunny.UI.UILabel uiLabel2;
        private Sunny.UI.UILabel uiLabel3;
    }
}