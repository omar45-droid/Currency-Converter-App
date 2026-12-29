using System;
using System.Collections.Generic;
using System.Windows.Forms;
using CurrencyConverterApp.Models;
using CurrencyConverterApp.Services;

namespace CurrencyConverterApp.Forms
{
    public partial class FavoritesForm : Form
    {
        private readonly FavoritesService _favoritesService;
        private readonly MainForm _mainForm;

        public FavoritesForm(FavoritesService favoritesService, MainForm mainForm)
        {
            InitializeComponent();
            _favoritesService = favoritesService;
            _mainForm = mainForm;
            LoadFavorites();
        }

        private void LoadFavorites()
        {
            List<FavoritePairRow> rows = _favoritesService.GetAllRows();
            dgvFavorites.DataSource = null;
            dgvFavorites.DataSource = rows;
        }

        private void UseSelectedPair()
        {
            if (dgvFavorites.CurrentRow == null || dgvFavorites.CurrentRow.Index < 0)
            {
                MessageBox.Show("يرجى اختيار زوج عملات من الجدول أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            FavoritePairRow row = dgvFavorites.CurrentRow.DataBoundItem as FavoritePairRow;
            if (row == null)
            {
                return;
            }

            _mainForm.OpenConverterWithPair(row.FromCurrency, row.ToCurrency);
        }

        private void btnUsePair_Click(object sender, EventArgs e)
        {
            UseSelectedPair();
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (dgvFavorites.CurrentRow == null || dgvFavorites.CurrentRow.Index < 0)
            {
                MessageBox.Show("يرجى اختيار زوج عملات لحذفه.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            FavoritePairRow row = dgvFavorites.CurrentRow.DataBoundItem as FavoritePairRow;
            if (row == null)
            {
                return;
            }

            _favoritesService.RemovePair(row.FromCurrency, row.ToCurrency);
            LoadFavorites();
        }

        private void dgvFavorites_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            // تجاهل النقر المزدوج على رؤوس الأعمدة
            if (e.RowIndex < 0)
            {
                return;
            }

            UseSelectedPair();
        }
    }
}
