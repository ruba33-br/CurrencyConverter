namespace CurrencyConverter.Forms
{
    partial class MainForm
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
            panelSidebar = new Panel();
            btnMenu = new Button();
            btnRates = new Button();
            btnLogout = new Button();
            btnHistory = new Button();
            btnFavorites = new Button();
            btnConvert = new Button();
            btnHome = new Button();
            lblAppTitle = new Label();
            panelContent = new Panel();
            lblchoose = new Label();
            lblmanege = new Label();
            lblWelcome = new Label();
            panelSidebar.SuspendLayout();
            panelContent.SuspendLayout();
            SuspendLayout();
            // 
            // panelSidebar
            // 
            panelSidebar.BackColor = Color.MediumPurple;
            panelSidebar.Controls.Add(btnMenu);
            panelSidebar.Controls.Add(btnRates);
            panelSidebar.Controls.Add(btnLogout);
            panelSidebar.Controls.Add(btnHistory);
            panelSidebar.Controls.Add(btnFavorites);
            panelSidebar.Controls.Add(btnConvert);
            panelSidebar.Controls.Add(btnHome);
            panelSidebar.Dock = DockStyle.Left;
            panelSidebar.Location = new Point(0, 0);
            panelSidebar.Name = "panelSidebar";
            panelSidebar.Size = new Size(218, 450);
            panelSidebar.TabIndex = 0;
            panelSidebar.Paint += panelSidebar_Paint;
            // 
            // btnMenu
            // 
            btnMenu.BackColor = Color.BlueViolet;
            btnMenu.FlatAppearance.BorderSize = 0;
            btnMenu.FlatStyle = FlatStyle.Flat;
            btnMenu.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMenu.ForeColor = Color.White;
            btnMenu.Location = new Point(33, 17);
            btnMenu.Name = "btnMenu";
            btnMenu.Size = new Size(172, 45);
            btnMenu.TabIndex = 8;
            btnMenu.Text = "☰ القائمة";
            btnMenu.UseVisualStyleBackColor = false;
            btnMenu.Click += btnMenu_Click;
            // 
            // btnRates
            // 
            btnRates.BackColor = Color.BlueViolet;
            btnRates.FlatAppearance.BorderSize = 0;
            btnRates.FlatStyle = FlatStyle.Flat;
            btnRates.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRates.ForeColor = Color.White;
            btnRates.Location = new Point(33, 127);
            btnRates.Name = "btnRates";
            btnRates.Size = new Size(172, 45);
            btnRates.TabIndex = 7;
            btnRates.Text = "≡ أسعار العملات";
            btnRates.UseVisualStyleBackColor = false;
            btnRates.Click += button1_Click;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.BlueViolet;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(33, 348);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(172, 45);
            btnLogout.TabIndex = 6;
            btnLogout.Text = "↪ تسجيل الخروج";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // btnHistory
            // 
            btnHistory.BackColor = Color.BlueViolet;
            btnHistory.FlatAppearance.BorderSize = 0;
            btnHistory.FlatStyle = FlatStyle.Flat;
            btnHistory.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnHistory.ForeColor = Color.White;
            btnHistory.Location = new Point(33, 294);
            btnHistory.Name = "btnHistory";
            btnHistory.Size = new Size(172, 45);
            btnHistory.TabIndex = 5;
            btnHistory.Text = "↗ التحليل التاريخي";
            btnHistory.UseVisualStyleBackColor = false;
            btnHistory.Click += btnHistory_Click_1;
            // 
            // btnFavorites
            // 
            btnFavorites.BackColor = Color.BlueViolet;
            btnFavorites.FlatAppearance.BorderSize = 0;
            btnFavorites.FlatStyle = FlatStyle.Flat;
            btnFavorites.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnFavorites.ForeColor = Color.White;
            btnFavorites.Location = new Point(33, 236);
            btnFavorites.Name = "btnFavorites";
            btnFavorites.Size = new Size(172, 45);
            btnFavorites.TabIndex = 4;
            btnFavorites.Text = "★ المفضلة";
            btnFavorites.UseVisualStyleBackColor = false;
            btnFavorites.Click += btnFavorites_Click;
            // 
            // btnConvert
            // 
            btnConvert.BackColor = Color.BlueViolet;
            btnConvert.FlatAppearance.BorderSize = 0;
            btnConvert.FlatStyle = FlatStyle.Flat;
            btnConvert.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnConvert.ForeColor = Color.White;
            btnConvert.Location = new Point(33, 181);
            btnConvert.Name = "btnConvert";
            btnConvert.Size = new Size(172, 45);
            btnConvert.TabIndex = 3;
            btnConvert.Text = "⇄ تحويل العملات";
            btnConvert.UseVisualStyleBackColor = false;
            btnConvert.Click += btnConvert_Click;
            // 
            // btnHome
            // 
            btnHome.BackColor = Color.BlueViolet;
            btnHome.FlatAppearance.BorderSize = 0;
            btnHome.FlatStyle = FlatStyle.Flat;
            btnHome.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnHome.ForeColor = Color.White;
            btnHome.Location = new Point(33, 73);
            btnHome.Name = "btnHome";
            btnHome.Size = new Size(172, 45);
            btnHome.TabIndex = 2;
            btnHome.Text = "\t⌂ الرئيسية";
            btnHome.UseVisualStyleBackColor = false;
            btnHome.Click += btnHome_Click_1;
            // 
            // lblAppTitle
            // 
            lblAppTitle.AutoSize = true;
            lblAppTitle.BackColor = Color.White;
            lblAppTitle.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAppTitle.ForeColor = Color.Purple;
            lblAppTitle.Location = new Point(217, 28);
            lblAppTitle.Name = "lblAppTitle";
            lblAppTitle.Size = new Size(302, 46);
            lblAppTitle.TabIndex = 1;
            lblAppTitle.Text = "\tنظام تحويل العملات";
            lblAppTitle.Click += lblAppTitle_Click;
            // 
            // panelContent
            // 
            panelContent.Controls.Add(lblchoose);
            panelContent.Controls.Add(lblmanege);
            panelContent.Controls.Add(lblWelcome);
            panelContent.Controls.Add(lblAppTitle);
            panelContent.Dock = DockStyle.Left;
            panelContent.Location = new Point(218, 0);
            panelContent.Name = "panelContent";
            panelContent.Size = new Size(581, 450);
            panelContent.TabIndex = 1;
            panelContent.Paint += panelContent_Paint;
            // 
            // lblchoose
            // 
            lblchoose.AutoSize = true;
            lblchoose.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblchoose.ForeColor = Color.Purple;
            lblchoose.Location = new Point(143, 236);
            lblchoose.Name = "lblchoose";
            lblchoose.Size = new Size(373, 31);
            lblchoose.TabIndex = 3;
            lblchoose.Text = "اختر إحدى الوظائف من القائمة الجانبية";
            lblchoose.Click += this.lblchoose_Click;
            // 
            // lblmanege
            // 
            lblmanege.AutoSize = true;
            lblmanege.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblmanege.ForeColor = Color.Purple;
            lblmanege.Location = new Point(24, 184);
            lblmanege.Name = "lblmanege";
            lblmanege.Size = new Size(495, 31);
            lblmanege.TabIndex = 2;
            lblmanege.Text = "إدارة أسعار الصرف وتحويل العملات وتحليلها تاريخياً";
            lblmanege.Click += this.lblmanege_Click;
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblWelcome.ForeColor = Color.Purple;
            lblWelcome.Location = new Point(119, 125);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(400, 38);
            lblWelcome.TabIndex = 0;
            lblWelcome.Text = "مرحباً بك في نظام تحويل العملات";
            lblWelcome.Click += lblWelcome_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(800, 450);
            Controls.Add(panelContent);
            Controls.Add(panelSidebar);
            Name = "MainForm";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "نظام تحويل العملات";
            Load += MainForm_Load_1;
            panelSidebar.ResumeLayout(false);
            panelContent.ResumeLayout(false);
            panelContent.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelSidebar;
        private Label lblAppTitle;
        private Button btnHome;
        private Button btnLogout;
        private Button btnHistory;
        private Button btnFavorites;
        private Button btnConvert;
        private Panel panelContent;
        private Label lblWelcome;
        private Button btnRates;
        private Button btnMenu;
        private Label lblchoose;
        private Label lblmanege;
    }
}