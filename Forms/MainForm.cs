using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using CurrencyConverterApp.Services;

namespace CurrencyConverterApp.Forms
{
    public partial class MainForm : Form
    {
        // الخدمات المشتركة طوال جلسة الاستخدام
        private readonly ExchangeRateArchiveService _archiveService;
        private readonly CurrencyConverterService _converterService;
        private readonly FavoritesService _favoritesService;
        private readonly HistoricalAnalysisService _historyService;

        private bool _isSidebarExpanded = true;
        private Form _activeChildForm;

        // لمعرفة هل أغلق المستخدم النافذة بزر تسجيل الخروج أم بزر X
        public bool IsLoggedOut { get; private set; }

        public MainForm()
        {
            InitializeComponent();

            _archiveService = new ExchangeRateArchiveService(new JsonRateLoader());
            _converterService = new CurrencyConverterService();
            _favoritesService = new FavoritesService();
            _historyService = new HistoricalAnalysisService();

            // تحميل ملفات JSON المرفقة عند بدء التشغيل
            string dataFolder = Path.Combine(Application.StartupPath, "Data");
            List<string> errors = _archiveService.LoadFromFolder(dataFolder);
            if (errors.Count > 0)
            {
                MessageBox.Show(
                    "تعذر قراءة بعض ملفات الأسعار:\n" + string.Join("\n", errors),
                    "تنبيه",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }

            // فتح الصفحة الرئيسية افتراضياً
            OpenHome();
        }

        // دالة لعرض أي Form فرعي داخل Panel المحتوى
        private void OpenChildForm(Form childForm, Button activeButton)
        {
            if (_activeChildForm != null)
            {
                _activeChildForm.Close();
                _activeChildForm.Dispose();
                _activeChildForm = null;
            }

            _activeChildForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            pnlContent.Controls.Clear();
            pnlContent.Controls.Add(childForm);
            childForm.Show();

            HighlightButton(activeButton);
        }

        private void HighlightButton(Button activeButton)
        {
            Color normalColor = Color.FromArgb(38, 70, 99);
            Color activeColor = Color.FromArgb(58, 124, 165);

            btnHome.BackColor = normalColor;
            btnRates.BackColor = normalColor;
            btnConverter.BackColor = normalColor;
            btnFavorites.BackColor = normalColor;
            btnHistory.BackColor = normalColor;

            if (activeButton != null)
            {
                activeButton.BackColor = activeColor;
            }
        }

        public void OpenHome()
        {
            OpenChildForm(new HomeForm(), btnHome);
        }

        public void OpenRates()
        {
            OpenChildForm(new RatesForm(_archiveService), btnRates);
        }

        public void OpenConverter()
        {
            OpenChildForm(new ConverterForm(_archiveService, _converterService, _favoritesService), btnConverter);
        }

        // فتح شاشة التحويل مع تحديد زوج عملات من المفضلة
        public void OpenConverterWithPair(string fromCode, string toCode)
        {
            ConverterForm form = new ConverterForm(_archiveService, _converterService, _favoritesService);
            form.SelectPair(fromCode, toCode);
            OpenChildForm(form, btnConverter);
        }

        public void OpenFavorites()
        {
            FavoritesForm form = new FavoritesForm(_favoritesService, this);
            OpenChildForm(form, btnFavorites);
        }

        public void OpenHistory()
        {
            OpenChildForm(new HistoryForm(_archiveService, _historyService), btnHistory);
        }

        private void btnMenu_Click(object sender, EventArgs e)
        {
            _isSidebarExpanded = !_isSidebarExpanded;

            if (_isSidebarExpanded)
            {
                pnlSidebar.Width = 200;
                btnMenu.Text = "القائمة";
                btnHome.Text = "الرئيسية";
                btnRates.Text = "أسعار العملات";
                btnConverter.Text = "تحويل العملات";
                btnFavorites.Text = "المفضلة";
                btnHistory.Text = "التحليل التاريخي";
                btnLogout.Text = "تسجيل الخروج";
            }
            else
            {
                pnlSidebar.Width = 60;
                btnMenu.Text = "≡";
                btnHome.Text = "ر";
                btnRates.Text = "أ";
                btnConverter.Text = "ت";
                btnFavorites.Text = "م";
                btnHistory.Text = "ح";
                btnLogout.Text = "خ";
            }
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            OpenHome();
        }

        private void btnRates_Click(object sender, EventArgs e)
        {
            OpenRates();
        }

        private void btnConverter_Click(object sender, EventArgs e)
        {
            OpenConverter();
        }

        private void btnFavorites_Click(object sender, EventArgs e)
        {
            OpenFavorites();
        }

        private void btnHistory_Click(object sender, EventArgs e)
        {
            OpenHistory();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            // مسح المفضلة المؤقتة عند تسجيل الخروج والعودة إلى شاشة الدخول
            _favoritesService.Clear();
            IsLoggedOut = true;
            this.Close();
        }
    }
}
