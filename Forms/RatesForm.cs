using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;
using CurrencyConverterApp.Models;
using CurrencyConverterApp.Services;

namespace CurrencyConverterApp.Forms
{
    public partial class RatesForm : Form
    {
        private readonly ExchangeRateArchiveService _archiveService;

        public RatesForm(ExchangeRateArchiveService archiveService)
        {
            InitializeComponent();
            _archiveService = archiveService;
            LoadDates();
        }

        private void LoadDates(DateTime? selectDate = null)
        {
            cmbDate.SelectedIndexChanged -= cmbDate_SelectedIndexChanged;
            cmbDate.Items.Clear();

            List<DateTime> dates = _archiveService.GetAvailableDates();
            foreach (DateTime date in dates)
            {
                cmbDate.Items.Add(date);
            }

            if (cmbDate.Items.Count > 0)
            {
                int selectedIndex = cmbDate.Items.Count - 1; // أحدث تاريخ افتراضياً

                if (selectDate.HasValue)
                {
                    for (int i = 0; i < cmbDate.Items.Count; i++)
                    {
                        DateTime itemDate = (DateTime)cmbDate.Items[i];
                        if (itemDate.Date == selectDate.Value.Date)
                        {
                            selectedIndex = i;
                            break;
                        }
                    }
                }

                cmbDate.SelectedIndex = selectedIndex;
                ShowSelectedDateRates();
            }
            else
            {
                dgvRates.DataSource = null;
                lblInfo.Text = "لا توجد بيانات أسعار حالياً. اضغط على استيراد JSON لإضافة ملفات.";
            }

            cmbDate.SelectedIndexChanged += cmbDate_SelectedIndexChanged;
        }

        private void ShowSelectedDateRates()
        {
            if (cmbDate.SelectedItem == null)
            {
                dgvRates.DataSource = null;
                lblInfo.Text = "عدد العملات: 0";
                return;
            }

            DateTime selectedDate = (DateTime)cmbDate.SelectedItem;
            DailyExchangeRate dailyRate = _archiveService.GetByDate(selectedDate);

            if (dailyRate == null)
            {
                dgvRates.DataSource = null;
                lblInfo.Text = "لا توجد أسعار لهذا التاريخ.";
                return;
            }

            List<CurrencyRateRow> rows = dailyRate.ToTableRows();
            dgvRates.DataSource = rows;
            lblInfo.Text = "عدد العملات: " + rows.Count + "   |   تاريخ البيانات: " + selectedDate.ToString("dd-MM-yyyy");
        }

        private void cmbDate_SelectedIndexChanged(object sender, EventArgs e)
        {
            ShowSelectedDateRates();
        }

        private void btnImportJson_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Title = "اختر ملفات أسعار الصرف (JSON)";
                dialog.Filter = "ملفات JSON (*.json)|*.json";
                dialog.Multiselect = true;

                if (dialog.ShowDialog() != DialogResult.OK)
                {
                    return;
                }

                int importedCount = 0;
                DateTime? lastImportedDate = null;
                List<string> errors = new List<string>();

                foreach (string filePath in dialog.FileNames)
                {
                    try
                    {
                        DailyExchangeRate rate = _archiveService.AddOrUpdateFromFile(filePath);
                        importedCount++;
                        lastImportedDate = rate.Date;
                    }
                    catch (Exception ex)
                    {
                        errors.Add(Path.GetFileName(filePath) + ": " + ex.Message);
                    }
                }

                LoadDates(lastImportedDate);

                if (errors.Count == 0)
                {
                    MessageBox.Show(
                        "تم استيراد " + importedCount + " ملف بنجاح.",
                        "نجح الاستيراد",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show(
                        "تم استيراد " + importedCount + " ملف.\nأخطاء في الملفات التالية:\n" + string.Join("\n", errors),
                        "نتيجة الاستيراد",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
        }
    }
}
