namespace CurrencyConverter.Forms
{
    partial class RatesForm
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
            lblRatesTitle = new Label();
            dtpRatesDate = new DateTimePicker();
            label1 = new Label();
            dgvRates = new DataGridView();
            btnImportJson = new Button();
            lblCurrencyCount = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvRates).BeginInit();
            SuspendLayout();
            // 
            // lblRatesTitle
            // 
            lblRatesTitle.AutoSize = true;
            lblRatesTitle.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRatesTitle.ForeColor = Color.Purple;
            lblRatesTitle.Location = new Point(188, 9);
            lblRatesTitle.Name = "lblRatesTitle";
            lblRatesTitle.Size = new Size(220, 46);
            lblRatesTitle.TabIndex = 0;
            lblRatesTitle.Text = "أسعار العملات";
            // 
            // dtpRatesDate
            // 
            dtpRatesDate.CustomFormat = "yyyy-MM-dd";
            dtpRatesDate.Format = DateTimePickerFormat.Custom;
            dtpRatesDate.Location = new Point(82, 81);
            dtpRatesDate.Name = "dtpRatesDate";
            dtpRatesDate.Size = new Size(250, 27);
            dtpRatesDate.TabIndex = 1;
            dtpRatesDate.ValueChanged += dtpRatesDate_ValueChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(12, 84);
            label1.Name = "label1";
            label1.Size = new Size(54, 46);
            label1.TabIndex = 2;
            label1.Text = "التاريخ\r\n\r\n";
            // 
            // dgvRates
            // 
            dgvRates.AllowUserToAddRows = false;
            dgvRates.AllowUserToDeleteRows = false;
            dgvRates.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRates.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRates.Location = new Point(12, 133);
            dgvRates.MultiSelect = false;
            dgvRates.Name = "dgvRates";
            dgvRates.ReadOnly = true;
            dgvRates.RowHeadersVisible = false;
            dgvRates.RowHeadersWidth = 51;
            dgvRates.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRates.Size = new Size(527, 252);
            dgvRates.TabIndex = 3;
            dgvRates.CellContentClick += dgvRates_CellContentClick;
            // 
            // btnImportJson
            // 
            btnImportJson.BackColor = Color.Purple;
            btnImportJson.FlatStyle = FlatStyle.Flat;
            btnImportJson.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnImportJson.ForeColor = Color.White;
            btnImportJson.Location = new Point(353, 78);
            btnImportJson.Name = "btnImportJson";
            btnImportJson.Size = new Size(186, 33);
            btnImportJson.TabIndex = 4;
            btnImportJson.Text = "\tاستيراد";
            btnImportJson.UseVisualStyleBackColor = false;
            btnImportJson.Click += btnImportJson_Click;
            // 
            // lblCurrencyCount
            // 
            lblCurrencyCount.AutoSize = true;
            lblCurrencyCount.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCurrencyCount.ForeColor = Color.Purple;
            lblCurrencyCount.Location = new Point(12, 402);
            lblCurrencyCount.Name = "lblCurrencyCount";
            lblCurrencyCount.Size = new Size(125, 25);
            lblCurrencyCount.TabIndex = 5;
            lblCurrencyCount.Text = "عدد العملات: 0";
            // 
            // RatesForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(559, 450);
            Controls.Add(lblCurrencyCount);
            Controls.Add(btnImportJson);
            Controls.Add(dgvRates);
            Controls.Add(label1);
            Controls.Add(dtpRatesDate);
            Controls.Add(lblRatesTitle);
            Name = "RatesForm";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "أسعار العملات";
            Load += RatesForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvRates).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblRatesTitle;
        private DateTimePicker dtpRatesDate;
        private Label label1;
        private DataGridView dgvRates;
        private Button btnImportJson;
        private Label lblCurrencyCount;
    }
}