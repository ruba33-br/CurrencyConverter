
using System;
using System.Drawing;
using System.Windows.Forms;

using CurrencyConverter.Services;
using CurrencyConverter.Models;

namespace CurrencyConverter.Forms
{
    public partial class MainForm : Form
    {
        private Form currentChildForm;

        private bool sidebarExpanded = true;

        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            HideHomeLabels();
        }

        private void MainForm_Load_1(object sender, EventArgs e)
        {
            HideHomeLabels();
        }

        private void ShowHomeLabels()
        {
            lblWelcome.Visible = true;
            lblmanege.Visible = true;
            lblchoose.Visible = true;
        }

        private void HideHomeLabels()
        {
            lblWelcome.Visible = false;
            lblmanege.Visible = false;
            lblchoose.Visible = false;
        }

        private void OpenChildForm(Form childForm)
        {
            if (currentChildForm != null)
            {
                panelContent.Controls.Remove(currentChildForm);

                currentChildForm.Close();
                currentChildForm.Dispose();

                currentChildForm = null;
            }

            HideHomeLabels();

            currentChildForm = childForm;

            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            panelContent.Controls.Add(childForm);

            childForm.BringToFront();
            childForm.Show();
        }

        private void ShowHomePage()
        {
            if (currentChildForm != null)
            {
                panelContent.Controls.Remove(currentChildForm);

                currentChildForm.Close();
                currentChildForm.Dispose();

                currentChildForm = null;
            }

            ShowHomeLabels();

            lblWelcome.BringToFront();
            lblmanege.BringToFront();
            lblchoose.BringToFront();
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            ShowHomePage();
        }

        private void btnHome_Click_1(object sender, EventArgs e)
        {
            ShowHomePage();
        }

        private void panelSidebar_Paint(object sender, PaintEventArgs e)
        {
        }

        private void panelContent_Paint(object sender, PaintEventArgs e)
        {
        }

        private void lblAppTitle_Click(object sender, EventArgs e)
        {
        }

        private void lblLatestRates_Click(object sender, EventArgs e)
        {
        }

        private void panelCard2_Paint(object sender, PaintEventArgs e)
        {
        }

        private void lblCardTitle2_Click(object sender, EventArgs e)
        {
        }

        private void lblCardValue2_Click(object sender, EventArgs e)
        {
        }

        private void lblCardTitle3_Click(object sender, EventArgs e)
        {
        }

        private void lblCardValue3_Click(object sender, EventArgs e)
        {
        }

        private void dgvHomeRates_CellContentClick(
            object sender, DataGridViewCellEventArgs e)
        {
        }

        private void dgvMainRates_CellContentClick(
            object sender, DataGridViewCellEventArgs e)
        {
        }

        private void button1_Click(object sender, EventArgs e)
        {
            OpenChildForm(new RatesForm());
        }

        private void btnConvert_Click(object sender, EventArgs e)
        {
            OpenChildForm(new ConvertForm());
        }

        private void btnFavorites_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FavoritesForm());
        }

        private void btnHistory_Click(object sender, EventArgs e)
        {
            OpenChildForm(new HistoryForm());
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            if (currentChildForm != null)
            {
                panelContent.Controls.Remove(currentChildForm);

                currentChildForm.Close();
                currentChildForm.Dispose();

                currentChildForm = null;
            }

            ConvertForm.Favorites.GetFavorites().Clear();

            Form1 login =
                Application.OpenForms["Form1"] as Form1;

            if (login != null)
            {
                login.Show();
                this.Close();
            }
        }

        private void btnMenu_Click(object sender, EventArgs e)
        {
            if (sidebarExpanded)
            {
                panelSidebar.Width = 145;

                btnMenu.Text = "☰";

                // إخفاء أيقونات وأسماء الأزرار عند الطي
                btnHome.Text = "";
                btnRates.Text = "";
                btnConvert.Text = "";
                btnFavorites.Text = "";
                btnHistory.Text = "";
                btnLogout.Text = "";

                // إبقاء عنوان التطبيق ظاهرًا
                lblAppTitle.Visible = true;

                sidebarExpanded = false;
            }
            else
            {
                panelSidebar.Width = 220;

                btnMenu.Text = "☰  القائمة";

                lblAppTitle.Visible = true;

                btnHome.Text = "⌂  الرئيسية";
                btnRates.Text = "≡  أسعار العملات";
                btnConvert.Text = "⇄  تحويل العملات";
                btnFavorites.Text = "★  المفضلة";
                btnHistory.Text = "↗  التحليل التاريخي";
                btnLogout.Text = "↪  تسجيل الخروج";

                sidebarExpanded = true;
            }
        }

        public void OpenFavoritePair()
        {
            OpenChildForm(new ConvertForm());
        }

        private void btnHistory_Click_1(object sender, EventArgs e)
        {
            OpenChildForm(new HistoryForm());
        }

        private void lblWelcome_Click(object sender, EventArgs e)
        {
        }

        private void lblmanege_Click(object sender, EventArgs e)
        {
        }

        private void lblchoose_Click(object sender, EventArgs e)
        {
        }
    }
}
