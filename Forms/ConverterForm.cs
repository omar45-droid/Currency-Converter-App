using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Forms;
using CurrencyConverterApp.Models;
using CurrencyConverterApp.Services;

namespace CurrencyConverterApp.Forms
{
    public partial class ConverterForm : Form
    {
        private readonly ExchangeRateArchiveService _archiveService;
        private readonly CurrencyConverterService _converterService;
        private readonly FavoritesService _favoritesService;
        private DailyExchangeRate _latestRate;
        private bool _isLoading = true;

        public ConverterForm(
            ExchangeRateArchiveService archiveService,
            CurrencyConverterService converterService,
            FavoritesService favoritesService)
        {
            InitializeComponent();
            _archiveService = archiveService;
            _converterService = converterService;
            _favoritesService = favoritesService;

            LoadCurrencies();
            _isLoading = false;
            CalculateConversion(false);
        }

        private void LoadCurrencies()
        {
            _latestRate = _archiveService.GetLatestRate();

            cmbFrom.Items.Clear();
            cmbTo.Items.Clear();

            if (_latestRate == null)
            {
                lblLatestDate.Text = "لا توجد ملفات أسعار متاحة حالياً.";
                lblUnitRate.Text = "";
                btnConvert.Enabled = false;
                btnSwap.Enabled = false;
                btnAddFavorite.Enabled = false;
                return;
            }

            lblLatestDate.Text = "أحدث تاريخ للأسعار: " + _latestRate.Date.ToString("yyyy-MM-dd");

            List<string> codes = _archiveService.GetAllCurrencyCodes(false);
            foreach (string code in codes)
            {
                cmbFrom.Items.Add(code);
                cmbTo.Items.Add(code);
            }

            if (cmbFrom.Items.Contains("USD"))
            {
                cmbFrom.SelectedItem = "USD";
            }
            else if (cmbFrom.Items.Count > 0)
            {
                cmbFrom.SelectedIndex = 0;
            }

            if (cmbTo.Items.Contains("ILS"))
            {
                cmbTo.SelectedItem = "ILS";
            }
            else if (cmbTo.Items.Count > 0)
            {
                cmbTo.SelectedIndex = 0;
            }
        }

        // تستخدم هذه الدالة عند فتح التحويل من شاشة المفضلة
        public void SelectPair(string fromCode, string toCode)
        {
            _isLoading = true;

            if (cmbFrom.Items.Contains(fromCode))
            {
                cmbFrom.SelectedItem = fromCode;
            }

            if (cmbTo.Items.Contains(toCode))
            {
                cmbTo.SelectedItem = toCode;
            }

            _isLoading = false;
            CalculateConversion(false);
        }

        private void CalculateConversion(bool showErrors)
        {
            if (_latestRate == null || cmbFrom.SelectedItem == null || cmbTo.SelectedItem == null)
            {
                txtResult.Text = "";
                lblUnitRate.Text = "";
                return;
            }

            string fromCode = cmbFrom.SelectedItem.ToString();
            string toCode = cmbTo.SelectedItem.ToString();

            decimal amount;
            if (!decimal.TryParse(txtAmount.Text.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out amount) &&
                !decimal.TryParse(txtAmount.Text.Trim(), out amount))
            {
                txtResult.Text = "";
                if (showErrors)
                {
                    MessageBox.Show("يرجى إدخال قيمة رقمية صحيحة للمبلغ.", "خطأ في الإدخال", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                return;
            }

            if (amount < 0m)
            {
                txtResult.Text = "";
                if (showErrors)
                {
                    MessageBox.Show("يجب أن يكون المبلغ قيمة غير سالبة (صفر أو أكبر).", "خطأ في الإدخال", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                return;
            }

            try
            {
                decimal result = _converterService.Convert(amount, fromCode, toCode, _latestRate);
                decimal unitRate = _converterService.GetUnitRate(fromCode, toCode, _latestRate);

                txtResult.Text = result.ToString("F4") + " " + toCode;
                lblUnitRate.Text = "1 " + fromCode + " = " + unitRate.ToString("F6") + " " + toCode;
            }
            catch (Exception ex)
            {
                if (showErrors)
                {
                    MessageBox.Show(ex.Message, "خطأ في التحويل", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnConvert_Click(object sender, EventArgs e)
        {
            CalculateConversion(true);
        }

        private void btnSwap_Click(object sender, EventArgs e)
        {
            if (cmbFrom.SelectedItem == null || cmbTo.SelectedItem == null)
            {
                return;
            }

            _isLoading = true;
            object temp = cmbFrom.SelectedItem;
            cmbFrom.SelectedItem = cmbTo.SelectedItem;
            cmbTo.SelectedItem = temp;
            _isLoading = false;

            CalculateConversion(false);
        }

        private void btnAddFavorite_Click(object sender, EventArgs e)
        {
            if (cmbFrom.SelectedItem == null || cmbTo.SelectedItem == null)
            {
                return;
            }

            string fromCode = cmbFrom.SelectedItem.ToString();
            string toCode = cmbTo.SelectedItem.ToString();

            bool added = _favoritesService.AddPair(fromCode, toCode);
            if (added)
            {
                MessageBox.Show(
                    "تمت إضافة الزوج (" + fromCode + " → " + toCode + ") إلى المفضلة.",
                    "المفضلة",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show(
                    "هذا الزوج (" + fromCode + " → " + toCode + ") موجود بالفعل في المفضلة.",
                    "تنبيه",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        private void InputsChanged(object sender, EventArgs e)
        {
            if (!_isLoading)
            {
                CalculateConversion(false);
            }
        }
    }
}
