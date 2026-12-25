
namespace CurrencyConverter.Forms
{
    partial class HistoryForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            sqlCommand1 = new Microsoft.Data.SqlClient.SqlCommand();
            folderBrowserDialog1 = new FolderBrowserDialog();
            lblHistoryTitle = new Label();
            cmbHistoryCurrency = new ComboBox();
            lblStartDate = new Label();
            lblEndDate = new Label();
            dtpStartDate = new DateTimePicker();
            dtpEndDate = new DateTimePicker();
            lblCurrency = new Label();
            btnAnalyze = new Button();
            lblDays = new Label();
            lblMax = new Label();
            lblMin = new Label();
            lblAverage = new Label();
            SuspendLayout();
            // 
            // sqlCommand1
            // 
            sqlCommand1.CommandTimeout = 30;
            sqlCommand1.Connection = null;
            sqlCommand1.Notification = null;
            sqlCommand1.Transaction = null;
            // 
            // lblHistoryTitle
            // 
            lblHistoryTitle.AutoSize = true;
            lblHistoryTitle.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblHistoryTitle.ForeColor = Color.Purple;
            lblHistoryTitle.Location = new Point(93, 9);
            lblHistoryTitle.Name = "lblHistoryTitle";
            lblHistoryTitle.Size = new Size(427, 46);
            lblHistoryTitle.TabIndex = 0;
            lblHistoryTitle.Text = "التحليل التاريخي مقابل الدولار";
            // 
            // cmbHistoryCurrency
            // 
            cmbHistoryCurrency.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbHistoryCurrency.FormattingEnabled = true;
            cmbHistoryCurrency.Location = new Point(433, 72);
            cmbHistoryCurrency.Name = "cmbHistoryCurrency";
            cmbHistoryCurrency.Size = new Size(126, 28);
            cmbHistoryCurrency.TabIndex = 1;
            // 
            // lblStartDate
            // 
            lblStartDate.AutoSize = true;
            lblStartDate.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStartDate.Location = new Point(39, 73);
            lblStartDate.Name = "lblStartDate";
            lblStartDate.Size = new Size(75, 23);
            lblStartDate.TabIndex = 2;
            lblStartDate.Text = "من تاريخ ";
            lblStartDate.Click += lblStartDate_Click;
            // 
            // lblEndDate
            // 
            lblEndDate.AutoSize = true;
            lblEndDate.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEndDate.Location = new Point(39, 117);
            lblEndDate.Name = "lblEndDate";
            lblEndDate.Size = new Size(73, 23);
            lblEndDate.TabIndex = 3;
            lblEndDate.Text = "إلى تاريخ";
            // 
            // dtpStartDate
            // 
            dtpStartDate.CustomFormat = "yyyy-MM-dd";
            dtpStartDate.Format = DateTimePickerFormat.Custom;
            dtpStartDate.Location = new Point(120, 69);
            dtpStartDate.Name = "dtpStartDate";
            dtpStartDate.Size = new Size(250, 27);
            dtpStartDate.TabIndex = 4;
            dtpStartDate.ValueChanged += dtpStartDate_ValueChanged;
            // 
            // dtpEndDate
            // 
            dtpEndDate.CustomFormat = "yyyy-MM-dd";
            dtpEndDate.Format = DateTimePickerFormat.Custom;
            dtpEndDate.Location = new Point(120, 114);
            dtpEndDate.Name = "dtpEndDate";
            dtpEndDate.Size = new Size(250, 27);
            dtpEndDate.TabIndex = 5;
            dtpEndDate.ValueChanged += dtpEndDate_ValueChanged;
            // 
            // lblCurrency
            // 
            lblCurrency.AutoSize = true;
            lblCurrency.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCurrency.Location = new Point(372, 72);
            lblCurrency.Name = "lblCurrency";
            lblCurrency.Size = new Size(55, 23);
            lblCurrency.TabIndex = 6;
            lblCurrency.Text = "العملة";
            // 
            // btnAnalyze
            // 
            btnAnalyze.BackColor = Color.Purple;
            btnAnalyze.ForeColor = Color.White;
            btnAnalyze.Location = new Point(381, 109);
            btnAnalyze.Name = "btnAnalyze";
            btnAnalyze.Size = new Size(178, 40);
            btnAnalyze.TabIndex = 7;
            btnAnalyze.Text = "عرض الرسم";
            btnAnalyze.UseVisualStyleBackColor = false;
            btnAnalyze.Click += btnAnalyze_Click;
            // 
            // lblDays
            // 
            lblDays.AutoSize = true;
            lblDays.Location = new Point(16, 399);
            lblDays.Name = "lblDays";
            lblDays.Size = new Size(73, 20);
            lblDays.TabIndex = 8;
            lblDays.Text = "عدد الأيام ";
            // 
            // lblMax
            // 
            lblMax.AutoSize = true;
            lblMax.Location = new Point(145, 399);
            lblMax.Name = "lblMax";
            lblMax.Size = new Size(40, 20);
            lblMax.TabIndex = 9;
            lblMax.Text = "أعلى";
            // 
            // lblMin
            // 
            lblMin.AutoSize = true;
            lblMin.Location = new Point(331, 399);
            lblMin.Name = "lblMin";
            lblMin.Size = new Size(39, 20);
            lblMin.TabIndex = 10;
            lblMin.Text = "أدنى";
            // 
            // lblAverage
            // 
            lblAverage.AutoSize = true;
            lblAverage.Location = new Point(458, 399);
            lblAverage.Name = "lblAverage";
            lblAverage.Size = new Size(66, 20);
            lblAverage.TabIndex = 11;
            lblAverage.Text = "المتوسط";
            // 
            // HistoryForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            BackColor = Color.White;
            ClientSize = new Size(559, 450);
            Controls.Add(lblAverage);
            Controls.Add(lblMin);
            Controls.Add(lblMax);
            Controls.Add(lblDays);
            Controls.Add(btnAnalyze);
            Controls.Add(lblCurrency);
            Controls.Add(dtpEndDate);
            Controls.Add(dtpStartDate);
            Controls.Add(lblEndDate);
            Controls.Add(lblStartDate);
            Controls.Add(cmbHistoryCurrency);
            Controls.Add(lblHistoryTitle);
            Name = "HistoryForm";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "التحليل التاريخي";
            Load += HistoryForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Microsoft.Data.SqlClient.SqlCommand sqlCommand1;
        private FolderBrowserDialog folderBrowserDialog1;
        private Label lblHistoryTitle;
        private ComboBox cmbHistoryCurrency;
        private Label lblStartDate;
        private Label lblEndDate;
        private DateTimePicker dtpStartDate;
        private DateTimePicker dtpEndDate;
        private Label lblCurrency;
        private Button btnAnalyze;
        private Label lblDays;
        private Label lblMax;
        private Label lblMin;
        private Label lblAverage;
    }
}
