namespace CurrencyConverter.Forms
{
    partial class FavoritesForm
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
            lblFavoritesTitle = new Label();
            dgvFavorites = new DataGridView();
            btnDelete = new Button();
            btnUse = new Button();
            lblHint = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvFavorites).BeginInit();
            SuspendLayout();
            // 
            // lblFavoritesTitle
            // 
            lblFavoritesTitle.AutoSize = true;
            lblFavoritesTitle.BackColor = Color.Transparent;
            lblFavoritesTitle.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFavoritesTitle.ForeColor = Color.DarkMagenta;
            lblFavoritesTitle.Location = new Point(12, 9);
            lblFavoritesTitle.Name = "lblFavoritesTitle";
            lblFavoritesTitle.Size = new Size(281, 46);
            lblFavoritesTitle.TabIndex = 0;
            lblFavoritesTitle.Text = "التحويلات المفضلة";
            // 
            // dgvFavorites
            // 
            dgvFavorites.AllowUserToAddRows = false;
            dgvFavorites.AllowUserToDeleteRows = false;
            dgvFavorites.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvFavorites.BackgroundColor = Color.White;
            dgvFavorites.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvFavorites.Location = new Point(28, 145);
            dgvFavorites.MultiSelect = false;
            dgvFavorites.Name = "dgvFavorites";
            dgvFavorites.ReadOnly = true;
            dgvFavorites.RowHeadersVisible = false;
            dgvFavorites.RowHeadersWidth = 51;
            dgvFavorites.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvFavorites.Size = new Size(502, 245);
            dgvFavorites.TabIndex = 1;
            dgvFavorites.CellContentClick += dgvFavorites_CellContentClick;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.FromArgb(96, 44, 144);
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(44, 69);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(174, 37);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "حذف من المفضلة";
            btnDelete.UseVisualStyleBackColor = false;
            // 
            // btnUse
            // 
            btnUse.BackColor = Color.FromArgb(96, 44, 144);
            btnUse.FlatStyle = FlatStyle.Flat;
            btnUse.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnUse.ForeColor = Color.White;
            btnUse.Location = new Point(259, 69);
            btnUse.Name = "btnUse";
            btnUse.Size = new Size(174, 37);
            btnUse.TabIndex = 3;
            btnUse.Text = "\tاستخدام الزوج";
            btnUse.UseVisualStyleBackColor = false;
            // 
            // lblHint
            // 
            lblHint.AutoSize = true;
            lblHint.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblHint.ForeColor = Color.Purple;
            lblHint.Location = new Point(28, 403);
            lblHint.Name = "lblHint";
            lblHint.Size = new Size(282, 23);
            lblHint.TabIndex = 4;
            lblHint.Text = "انقر مزدوجاً على الصف لاستخدام الزوج";
            // 
            // FavoritesForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            BackColor = Color.White;
            ClientSize = new Size(559, 450);
            Controls.Add(lblHint);
            Controls.Add(btnUse);
            Controls.Add(btnDelete);
            Controls.Add(dgvFavorites);
            Controls.Add(lblFavoritesTitle);
            Name = "FavoritesForm";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "العملات المفضلة";
            WindowState = FormWindowState.Maximized;
            Load += FavoritesForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvFavorites).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblFavoritesTitle;
        private DataGridView dgvFavorites;
        private Button btnDelete;
        private Button btnUse;
        private Label lblHint;
    }
}