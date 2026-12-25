
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using CurrencyConverter.Services;

namespace CurrencyConverter.Forms
{
    public partial class FavoritesForm : Form
    {
        public FavoritesForm()
        {
            InitializeComponent();

            
            dgvFavorites.Columns.Clear();

            dgvFavorites.Columns.Add(
                "SourceCurrency", "من عملة");

            dgvFavorites.Columns.Add(
                "TargetCurrency", "إلى عملة");

           
            dgvFavorites.AllowUserToAddRows = false;
            dgvFavorites.AllowUserToDeleteRows = false;
            dgvFavorites.ReadOnly = true;
            dgvFavorites.MultiSelect = false;
            dgvFavorites.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvFavorites.RowHeadersVisible = false;
            dgvFavorites.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

           
            LoadFavorites();

         
            btnDelete.Click += btnDelete_Click;
            btnUse.Click += btnUse_Click;
            dgvFavorites.CellDoubleClick +=
                dgvFavorites_CellDoubleClick;
        }

       
        private void LoadFavorites()
        {
            dgvFavorites.Rows.Clear();

            var favorites =
                ConvertForm.Favorites.GetFavorites();

            foreach (var pair in favorites)
            {
                dgvFavorites.Rows.Add(
                    pair.Item1,
                    pair.Item2);
            }
        }

         
        private void btnDelete_Click(
            object sender, EventArgs e)
        {
            if (dgvFavorites.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "اختاري زوج العملات المراد حذفه.");

                return;
            }

            DataGridViewRow row =
                dgvFavorites.SelectedRows[0];

            string source =
                row.Cells["SourceCurrency"].Value.ToString();

            string target =
                row.Cells["TargetCurrency"].Value.ToString();

            ConvertForm.Favorites.RemoveFavorite(
                source, target);

            LoadFavorites();

            MessageBox.Show(
                "تم حذف زوج العملات من المفضلة.");
        }

        
        private void btnUse_Click(
            object sender, EventArgs e)
        {
            UseSelectedPair();
        }

       
        private void UseSelectedPair()
        {
            if (dgvFavorites.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "اختاري زوج العملات أولاً.");

                return;
            }

            DataGridViewRow row =
                dgvFavorites.SelectedRows[0];

            string source =
                row.Cells["SourceCurrency"].Value.ToString();

            string target =
                row.Cells["TargetCurrency"].Value.ToString();

            ConvertForm.SelectedSource = source;
            ConvertForm.SelectedTarget = target;

            
            MainForm mainForm =
                Application.OpenForms["MainForm"] as MainForm;

            if (mainForm != null)
            {
                mainForm.OpenFavoritePair();
            }
            else
            {
                MessageBox.Show(
                    "تعذر العثور على الواجهة الرئيسية.");
            }
        }


        
        private void dgvFavorites_CellDoubleClick(
            object sender, DataGridViewCellEventArgs e)
        {
           
            if (e.RowIndex < 0)
                return;

            dgvFavorites.ClearSelection();

            dgvFavorites.Rows[e.RowIndex].Selected = true;

            UseSelectedPair();
        }

        private void FavoritesForm_Load(
            object sender, EventArgs e)
        {
        }

        private void dgvFavorites_CellContentClick(
            object sender, DataGridViewCellEventArgs e)
        {
        }
    }
}
