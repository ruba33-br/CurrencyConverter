namespace CurrencyConverter
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            labelTitle = new Label();
            labelUser = new Label();
            txtUsername = new TextBox();
            labelPass = new Label();
            txtPassword = new TextBox();
            btnLogin = new Button();
            SuspendLayout();
            // 
            // labelTitle
            // 
            labelTitle.AutoSize = true;
            labelTitle.BackColor = Color.Transparent;
            labelTitle.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelTitle.ForeColor = Color.Purple;
            labelTitle.Location = new Point(261, 21);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(302, 46);
            labelTitle.TabIndex = 0;
            labelTitle.Text = "نظام تحويل العملات";
            labelTitle.Click += labelTitle_Click;
            // 
            // labelUser
            // 
            labelUser.AutoSize = true;
            labelUser.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelUser.Location = new Point(89, 123);
            labelUser.Name = "labelUser";
            labelUser.Size = new Size(112, 23);
            labelUser.TabIndex = 1;
            labelUser.Text = "\tاسم المستخدم";
            labelUser.Click += label2_Click;
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(272, 122);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(392, 27);
            txtUsername.TabIndex = 2;
            // 
            // labelPass
            // 
            labelPass.AutoSize = true;
            labelPass.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelPass.Location = new Point(89, 195);
            labelPass.Name = "labelPass";
            labelPass.Size = new Size(91, 23);
            labelPass.TabIndex = 3;
            labelPass.Text = "كلمة المرور";
            labelPass.Click += labelPass_Click;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(272, 195);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '*';
            txtPassword.Size = new Size(392, 27);
            txtPassword.TabIndex = 4;
            txtPassword.TextChanged += textBox1_TextChanged;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.Purple;
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(58, 280);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(684, 40);
            btnLogin.TabIndex = 5;
            btnLogin.Text = "تسجيل الدخول";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(800, 450);
            Controls.Add(btnLogin);
            Controls.Add(txtPassword);
            Controls.Add(labelPass);
            Controls.Add(txtUsername);
            Controls.Add(labelUser);
            Controls.Add(labelTitle);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "تسجيل الدخول";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelTitle;
        private Label labelUser;
        private TextBox txtUsername;
        private Label labelPass;
        private TextBox txtPassword;
        private Button btnLogin;
    }
}
