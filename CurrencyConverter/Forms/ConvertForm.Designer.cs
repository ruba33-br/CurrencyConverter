namespace CurrencyConverter.Forms
{
    partial class ConvertForm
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
            lblConvertTitle = new Label();
            lblAmount = new Label();
            txtAmount = new TextBox();
            label1 = new Label();
            label2 = new Label();
            cmbSource = new ComboBox();
            cmbTarget = new ComboBox();
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            btnSwap = new Button();
            btnConvert = new Button();
            lblResultTitle = new Label();
            btnAddFavorite = new Button();
            lblLatestDate = new Label();
            lblSourceRate = new Label();
            lblResult = new TextBox();
            SuspendLayout();
            // 
            // lblConvertTitle
            // 
            lblConvertTitle.AutoSize = true;
            lblConvertTitle.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblConvertTitle.ForeColor = Color.Purple;
            lblConvertTitle.Location = new Point(-2, -6);
            lblConvertTitle.Name = "lblConvertTitle";
            lblConvertTitle.Size = new Size(225, 46);
            lblConvertTitle.TabIndex = 0;
            lblConvertTitle.Text = "\tتحويل العملات";
            // 
            // lblAmount
            // 
            lblAmount.AutoSize = true;
            lblAmount.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAmount.Location = new Point(110, 167);
            lblAmount.Name = "lblAmount";
            lblAmount.Size = new Size(50, 20);
            lblAmount.TabIndex = 1;
            lblAmount.Text = "المبلغ ";
            lblAmount.Click += lblAmount_Click;
            // 
            // txtAmount
            // 
            txtAmount.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtAmount.Location = new Point(251, 157);
            txtAmount.Name = "txtAmount";
            txtAmount.RightToLeft = RightToLeft.No;
            txtAmount.Size = new Size(233, 34);
            txtAmount.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(110, 108);
            label1.Name = "label1";
            label1.Size = new Size(67, 20);
            label1.TabIndex = 3;
            label1.Text = "من عملة ";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(111, 272);
            label2.Name = "label2";
            label2.Size = new Size(66, 20);
            label2.TabIndex = 4;
            label2.Text = "إلى عملة";
            // 
            // cmbSource
            // 
            cmbSource.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSource.FormattingEnabled = true;
            cmbSource.Location = new Point(251, 105);
            cmbSource.Name = "cmbSource";
            cmbSource.Size = new Size(233, 28);
            cmbSource.TabIndex = 5;
            // 
            // cmbTarget
            // 
            cmbTarget.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTarget.FormattingEnabled = true;
            cmbTarget.Location = new Point(251, 264);
            cmbTarget.Name = "cmbTarget";
            cmbTarget.Size = new Size(233, 28);
            cmbTarget.TabIndex = 6;
            cmbTarget.SelectedIndexChanged += cmbTarget_SelectedIndexChanged;
            // 
            // btnSwap
            // 
            btnSwap.BackColor = Color.DarkViolet;
            btnSwap.FlatStyle = FlatStyle.Flat;
            btnSwap.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSwap.ForeColor = Color.White;
            btnSwap.Location = new Point(251, 212);
            btnSwap.Name = "btnSwap";
            btnSwap.Size = new Size(233, 33);
            btnSwap.TabIndex = 7;
            btnSwap.Text = "⇄ تبديل العملات";
            btnSwap.UseVisualStyleBackColor = false;
            // 
            // btnConvert
            // 
            btnConvert.BackColor = Color.DarkViolet;
            btnConvert.FlatStyle = FlatStyle.Flat;
            btnConvert.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnConvert.ForeColor = Color.White;
            btnConvert.Location = new Point(328, 357);
            btnConvert.Name = "btnConvert";
            btnConvert.Size = new Size(156, 40);
            btnConvert.TabIndex = 8;
            btnConvert.Text = "⇅ تحويل العملات";
            btnConvert.UseVisualStyleBackColor = false;
            // 
            // lblResultTitle
            // 
            lblResultTitle.AutoSize = true;
            lblResultTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblResultTitle.Location = new Point(110, 315);
            lblResultTitle.Name = "lblResultTitle";
            lblResultTitle.Size = new Size(123, 20);
            lblResultTitle.TabIndex = 10;
            lblResultTitle.Text = "المبلغ بعد التحويل";
            // 
            // btnAddFavorite
            // 
            btnAddFavorite.BackColor = Color.DarkViolet;
            btnAddFavorite.FlatStyle = FlatStyle.Flat;
            btnAddFavorite.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAddFavorite.ForeColor = Color.White;
            btnAddFavorite.Location = new Point(110, 357);
            btnAddFavorite.Name = "btnAddFavorite";
            btnAddFavorite.Size = new Size(181, 40);
            btnAddFavorite.TabIndex = 11;
            btnAddFavorite.Text = "\t★ إضافة للمفضلة";
            btnAddFavorite.UseVisualStyleBackColor = false;
            // 
            // lblLatestDate
            // 
            lblLatestDate.AutoSize = true;
            lblLatestDate.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLatestDate.ForeColor = Color.Purple;
            lblLatestDate.Location = new Point(12, 51);
            lblLatestDate.Name = "lblLatestDate";
            lblLatestDate.Size = new Size(182, 25);
            lblLatestDate.TabIndex = 12;
            lblLatestDate.Text = "أحدث تاريخ للأسعار: --";
            lblLatestDate.Click += lblLatestDate_Click;
            // 
            // lblSourceRate
            // 
            lblSourceRate.AutoSize = true;
            lblSourceRate.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSourceRate.ForeColor = Color.Purple;
            lblSourceRate.Location = new Point(12, 416);
            lblSourceRate.Name = "lblSourceRate";
            lblSourceRate.Size = new Size(228, 25);
            lblSourceRate.TabIndex = 13;
            lblSourceRate.Text = "سعر وحدة العملة المصدر: --";
            lblSourceRate.Click += label3_Click;
            // 
            // lblResult
            // 
            lblResult.BorderStyle = BorderStyle.FixedSingle;
            lblResult.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblResult.Location = new Point(251, 315);
            lblResult.Name = "lblResult";
            lblResult.ReadOnly = true;
            lblResult.RightToLeft = RightToLeft.No;
            lblResult.Size = new Size(233, 34);
            lblResult.TabIndex = 14;
            lblResult.Text = "0.0000";
            lblResult.TextAlign = HorizontalAlignment.Right;
            // 
            // ConvertForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            BackColor = Color.White;
            ClientSize = new Size(559, 450);
            Controls.Add(lblResult);
            Controls.Add(lblSourceRate);
            Controls.Add(lblLatestDate);
            Controls.Add(btnAddFavorite);
            Controls.Add(lblResultTitle);
            Controls.Add(btnConvert);
            Controls.Add(btnSwap);
            Controls.Add(cmbTarget);
            Controls.Add(cmbSource);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtAmount);
            Controls.Add(lblAmount);
            Controls.Add(lblConvertTitle);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "ConvertForm";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "تحويل العملات";
            Load += ConvertForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblConvertTitle;
        private Label lblAmount;
        private TextBox txtAmount;
        private Label label1;
        private Label label2;
        private ComboBox cmbSource;
        private ComboBox cmbTarget;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private Button btnSwap;
        private Button btnConvert;
        private Label lblResultTitle;
        private Button btnAddFavorite;
        private Label lblLatestDate;
        private Label lblSourceRate;
        private TextBox lblResult;
    }
}