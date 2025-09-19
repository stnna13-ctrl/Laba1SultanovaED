using System;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Input;


namespace Laba1SultanovaED
{
    public partial class MainWindow : Window
    {
        private decimal Kurs = 0.011m; 

        public MainWindow()
        {
            InitializeComponent();

            BtnUvelichitSamsung.Click += BtnUvelichitSamsung_Click;
        }

        private void BtnVichislit_Click(object sender, RoutedEventArgs e)
        {
            if (!TryReadCena(out decimal cenaRub))
                return;

            decimal cenaEur = Decimal.Round(cenaRub * Kurs, 2, MidpointRounding.AwayFromZero);
            LblCenaEur.Text = cenaEur.ToString("0.00", CultureInfo.InvariantCulture) + " €";

            AppendZurnal($"Пересчитали {cenaRub} ₽ → {cenaEur} € (курс {Kurs})");
        }

        private void BtnUvelichitSamsung_Click(object sender, RoutedEventArgs e)
        {
            if (!TryReadCena(out decimal cenaRub))
                return;

            string nazvTovar = (TxtTovar.Text ?? "").Trim();
            decimal cenaEur = Decimal.Round(cenaRub * Kurs, 2, MidpointRounding.AwayFromZero);

            if (nazvTovar.IndexOf("Samsung", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                decimal procent = 10;
                if (!Decimal.TryParse(TxtProcent.Text.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal parsed))
                {
                    AppendZurnal("Неверный формат процента. Используется 10%.");
                }
                else
                {
                    procent = parsed;
                }

                decimal koef = 1 + procent / 100m;
                decimal novaCena = Decimal.Round(cenaEur * koef, 2, MidpointRounding.AwayFromZero);
                LblCenaEur.Text = novaCena.ToString("0.00", CultureInfo.InvariantCulture) + " €";

                AppendZurnal($"Товар содержит 'Samsung' → увеличили {cenaEur} € на {procent}% → {novaCena} €");
                MessageBox.Show($"Товар содержит 'Samsung'. Цена увеличена на {procent}%: {novaCena} €", "Увеличение", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                AppendZurnal($"Название не содержит 'Samsung' → цена остаётся {cenaEur} €");
                MessageBox.Show("Название товара не содержит 'Samsung'. Увеличение не выполнено.", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private bool TryReadCena(out decimal cenaRub)
        {
            cenaRub = 0;
            string raw = (TxtCenaRub.Text ?? "").Trim();
            if (string.IsNullOrEmpty(raw))
            {
                MessageBox.Show("Введите цену в рублях.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            raw = raw.Replace(',', '.');

            if (!Decimal.TryParse(raw, NumberStyles.Any, CultureInfo.InvariantCulture, out cenaRub))
            {
                MessageBox.Show("Неправильный формат цены.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (cenaRub < 0)
            {
                MessageBox.Show("Цена не может быть отрицательной.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            return true;
        }

        private void AppendZurnal(string text)
        {
            TxtZurnal.AppendText($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {text}{Environment.NewLine}");
            TxtZurnal.ScrollToEnd();
        }

        private static readonly Regex _regexNumbers = new Regex(@"^[0-9.,]+$");
        private void TxtCenaRub_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !_regexNumbers.IsMatch(e.Text);
        }

        private void TxtCenaRub_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Space) e.Handled = true;
        }
    }
}
