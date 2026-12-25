
using CurrencyConverter.Forms;
using CurrencyConverter.Services;
using System;
using System.Windows.Forms;

namespace CurrencyConverter
{
    public partial class Form1 : Form
    {
        private ArchiveManager manager =
            new ArchiveManager();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                manager.LoadAllFiles();

                MessageBox.Show(
                    "تم تحميل ملفات العملات بنجاح!",
                    "نجاح",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "خطأ في تحميل الملفات",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {
        }

        private void labelTitle_Click(object sender, EventArgs e)
        {
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (username == "Admin" && password == "123")
            {
                MainForm main = new MainForm();

                this.Hide();

              main.FormClosed += (s, args) =>
              {
               this.Show();

               txtUsername.Clear();
                txtPassword.Clear();

                txtUsername.Focus();
              };
                main.Show();
            }
            else
            {
                MessageBox.Show(
                    "اسم المستخدم أو كلمة المرور غير صحيحة",
                    "خطأ في تسجيل الدخول",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                txtPassword.Clear();
                txtPassword.Focus();
            }
        }

        private void labelPass_Click(object sender, EventArgs e)
        {
        }
    }
}
