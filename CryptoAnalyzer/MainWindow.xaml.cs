using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using LiveChartsCore;
using LiveChartsCore.Defaults;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using SkiaSharp;

namespace CryptoAnalyzer
{
    // ==================================================================
    // МОДЕЛИ
    // ==================================================================

    public class CoinModel : INotifyPropertyChanged
    {
        public string Id { get; set; } = "";
        public string Symbol { get; set; } = "";
        public string Name { get; set; } = "";
        public string Emoji { get; set; } = "🪙";
        public double Price { get; set; }
        public double Change24h { get; set; }
        public double MarketCap { get; set; }
        public double Volume24h { get; set; }

        public string PriceFormatted => Price >= 1 ? $"${Price:N2}" : $"${Price:N4}";

        public string ChangeFormatted => $"{Change24h:+#.##;-#.##;0.00}%";

        public Brush ChangeColor => Change24h >= 0
            ? new SolidColorBrush(Color.FromRgb(0, 255, 136))
            : new SolidColorBrush(Color.FromRgb(255, 68, 68));

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged(string name) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

    public class PricePoint
    {
        public DateTime Date { get; set; }
        public double Price { get; set; }
    }

    // ==================================================================
    // СЕРВИС ДЛЯ COINGECKO API
    // ==================================================================

    public class CoinGeckoService
    {
        private readonly HttpClient _http = new();
        private const string BaseUrl = "https://api.coingecko.com/api/v3";

        public CoinGeckoService()
        {
            _http.DefaultRequestHeaders.Add("User-Agent", "CryptoAnalyzer/1.0");
            _http.Timeout = TimeSpan.FromSeconds(15);
        }

        /// <summary>Получить топ-50 монет</summary>
        public async Task<List<CoinModel>> GetTopCoinsAsync(int count = 50)
        {
            var url = $"{BaseUrl}/coins/markets?vs_currency=usd&order=market_cap_desc"
                      + $"&per_page={count}&page=1&sparkline=false&price_change_percentage=24h";

            var response = await _http.GetStringAsync(url);
            var data = JArray.Parse(response);
            var coins = new List<CoinModel>();
            var emojis = new[] { "₿", "⟠", "💵", "✕", "🅰", "◎", "🐕", "●", "Ł", "🔗", "🔺", "🌐", "💰", "💎", "🪙", "⭐", "🔥", "💫", "⚡", "🎯" };

            int idx = 0;
            foreach (var item in data)
            {
                var coin = new CoinModel
                {
                    Id = item["id"]?.ToString() ?? "",
                    Symbol = item["symbol"]?.ToString()?.ToUpper() ?? "",
                    Name = item["name"]?.ToString() ?? "",
                    Emoji = emojis[idx % emojis.Length],
                    Price = double.Parse(item["current_price"]?.ToString() ?? "0", CultureInfo.InvariantCulture),
                    Change24h = double.Parse(item["price_change_percentage_24h"]?.ToString() ?? "0", CultureInfo.InvariantCulture),
                    MarketCap = double.Parse(item["market_cap"]?.ToString() ?? "0", CultureInfo.InvariantCulture),
                    Volume24h = double.Parse(item["total_volume"]?.ToString() ?? "0", CultureInfo.InvariantCulture),
                };
                coins.Add(coin);
                idx++;
            }
            return coins;
        }

        /// <summary>Получить историю цен</summary>
        public async Task<List<PricePoint>> GetPriceHistoryAsync(string coinId, int days)
        {
            var url = $"{BaseUrl}/coins/{coinId}/market_chart?vs_currency=usd&days={days}";
            var response = await _http.GetStringAsync(url);
            var data = JObject.Parse(response);
            var prices = data["prices"] as JArray ?? new JArray();

            return prices.Select(p => new PricePoint
            {
                Date = DateTimeOffset.FromUnixTimeMilliseconds((long)p[0]).DateTime,
                Price = double.Parse(p[1]?.ToString() ?? "0", CultureInfo.InvariantCulture),
            }).ToList();
        }

        /// <summary>Получить информацию о монете</summary>
        public async Task<JObject?> GetCoinInfoAsync(string coinId)
        {
            try
            {
                var url = $"{BaseUrl}/coins/{coinId}?localization=false&tickers=false"
                          + "&community_data=false&developer_data=false&sparkline=false";
                var response = await _http.GetStringAsync(url);
                return JObject.Parse(response);
            }
            catch
            {
                return null;
            }
        }
    }

    // ==================================================================
    // ОСНОВНОЕ ОКНО
    // ==================================================================

    public partial class MainWindow : Window
    {
        private readonly CoinGeckoService _api = new();
        private readonly DispatcherTimer _refreshTimer = new();
        private List<CoinModel> _allCoins = new();
        private CoinModel? _selectedCoin;
        private int _currentChartDays = 30;
        private bool _isLoading = false;

        public MainWindow()
        {
            InitializeComponent();

            // Таймер автообновления (60 сек)
            _refreshTimer.Interval = TimeSpan.FromSeconds(60);
            _refreshTimer.Tick += async (s, e) => await RefreshDataAsync();
            _refreshTimer.Start();

            // Загружаем данные
            _ = LoadDataAsync();
        }

        // ==============================================================
        // ЗАГРУЗКА ДАННЫХ
        // ==============================================================

        private async Task LoadDataAsync()
        {
            if (_isLoading) return;
            _isLoading = true;
            StatusText.Text = "⏳ Загрузка данных...";

            try
            {
                _allCoins = await _api.GetTopCoinsAsync(50);
                CoinsList.ItemsSource = _allCoins;
                LastUpdateText.Text = $"Обновлено: {DateTime.Now:HH:mm:ss}";
                StatusText.Text = $"✅ Загружено {_allCoins.Count} монет";

                // Если есть выбранная монета — обновить её данные
                if (_selectedCoin != null)
                {
                    var updated = _allCoins.FirstOrDefault(c =>
                        c.Id.Equals(_selectedCoin.Id, StringComparison.OrdinalIgnoreCase));
                    if (updated != null)
                    {
                        _selectedCoin = updated;
                        await ShowCoinDetailsAsync(_selectedCoin);
                    }
                }
            }
            catch (Exception ex)
            {
                StatusText.Text = $"❌ Ошибка: {ex.Message}";
            }
            finally
            {
                _isLoading = false;
            }
        }

        private async Task RefreshDataAsync()
        {
            await LoadDataAsync();
        }

        // ==============================================================
        // ОБРАБОТЧИКИ
        // ==============================================================

        private async void CoinsList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CoinsList.SelectedItem is CoinModel coin)
            {
                _selectedCoin = coin;
                await ShowCoinDetailsAsync(coin);
            }
        }

        private async Task ShowCoinDetailsAsync(CoinModel coin)
        {
            CoinInfoPanel.Visibility = Visibility.Visible;
            CoinEmoji.Text = coin.Emoji;
            CoinNameText.Text = $"{coin.Name} ({coin.Symbol})";
            CoinPriceText.Text = coin.PriceFormatted;

            CoinChange24h.Text = coin.ChangeFormatted;
            CoinChange24h.Foreground = coin.ChangeColor;
            CoinChange7d.Text = "—";

            // Форматируем кап и объём
            CoinMarketCap.Text = FormatLargeNumber(coin.MarketCap);
            CoinVolume.Text = FormatLargeNumber(coin.Volume24h);

            // Загружаем историю для графика
            await LoadChartAsync(coin.Id, _currentChartDays);

            // Загружаем 7d change
            try
            {
                var info = await _api.GetCoinInfoAsync(coin.Id);
                if (info != null)
                {
                    var change7d = info["market_data"]?["price_change_percentage_7d"]?.Value<double>() ?? 0;
                    CoinChange7d.Text = $"{change7d:+#.##;-#.##;0.00}%";
                    CoinChange7d.Foreground = change7d >= 0
                        ? new SolidColorBrush(Color.FromRgb(0, 255, 136))
                        : new SolidColorBrush(Color.FromRgb(255, 68, 68));
                }
            }
            catch { }
        }

        private async Task LoadChartAsync(string coinId, int days)
        {
            try
            {
                StatusText.Text = $"⏳ Загружаю график за {days} д...";
                var history = await _api.GetPriceHistoryAsync(coinId, days);

                if (history.Count == 0) return;

                // Данные для графика цены
                var priceValues = history.Select(p => new DateTimePoint(p.Date, p.Price)).ToArray();

                // SMA
                var sma7 = CalculateSMA(history.Select(p => p.Price).ToList(), 7);
                var sma25 = CalculateSMA(history.Select(p => p.Price).ToList(), 25);

                // Дата для SMA
                var sma7Points = sma7.Select((v, i) => new DateTimePoint(history[i].Date, v)).ToArray();
                var sma25Points = sma25.Select((v, i) => new DateTimePoint(history[i].Date, v)).ToArray();

                // График цены
                PriceChart.Series = new ISeries[]
                {
                    new LineSeries<DateTimePoint>
                    {
                        Values = priceValues,
                        Name = "Price",
                        Fill = new SolidColorPaint(SKColors.Cyan, 0.1f),
                        Stroke = new SolidColorPaint(SKColors.Cyan, 2),
                        GeometrySize = 0,
                        LineSmoothness = 0.3,
                    },
                    new LineSeries<DateTimePoint>
                    {
                        Values = sma7Points.Where(p => !double.IsNaN(p.Value)).ToArray(),
                        Name = "SMA 7",
                        Stroke = new SolidColorPaint(new SKColor(255, 215, 0), 2),
                        GeometrySize = 0,
                        LineSmoothness = 0.3,
                    },
                    new LineSeries<DateTimePoint>
                    {
                        Values = sma25Points.Where(p => !double.IsNaN(p.Value)).ToArray(),
                        Name = "SMA 25",
                        Stroke = new SolidColorPaint(new SKColor(255, 107, 107), 2),
                        GeometrySize = 0,
                        LineSmoothness = 0.3,
                    },
                };

                PriceChart.XAxes = new[]
                {
                    new Axis
                    {
                        Labeler = val => new DateTime((long)val).ToString("dd.MM"),
                        LabelsPaint = new SolidColorPaint(SKColors.Gray),
                        SeparatorsPaint = new SolidColorPaint(SKColors.Gray, 0.1f),
                    }
                };

                PriceChart.YAxes = new[]
                {
                    new Axis
                    {
                        Labeler = val => $"${val:N0}",
                        LabelsPaint = new SolidColorPaint(SKColors.Gray),
                        SeparatorsPaint = new SolidColorPaint(SKColors.Gray, 0.1f),
                    }
                };

                // RSI график
                var rsi = CalculateRSI(history.Select(p => p.Price).ToList(), 14);
                var rsiPoints = rsi.Select((v, i) => new DateTimePoint(history[i].Date, v)).ToArray();

                RsiChart.Series = new ISeries[]
                {
                    new LineSeries<DateTimePoint>
                    {
                        Values = rsiPoints.Where(p => !double.IsNaN(p.Value)).ToArray(),
                        Name = "RSI 14",
                        Stroke = new SolidColorPaint(new SKColor(255, 215, 0), 2),
                        GeometrySize = 0,
                        LineSmoothness = 0.3,
                        Fill = null,
                    }
                };

                RsiChart.XAxes = new[]
                {
                    new Axis
                    {
                        Labeler = val => new DateTime((long)val).ToString("dd.MM"),
                        LabelsPaint = new SolidColorPaint(SKColors.Gray),
                        SeparatorsPaint = new SolidColorPaint(SKColors.Gray, 0.1f),
                    }
                };

                RsiChart.YAxes = new[]
                {
                    new Axis
                    {
                        MinLimit = 0,
                        MaxLimit = 100,
                        LabelsPaint = new SolidColorPaint(SKColors.Gray),
                        SeparatorsPaint = new SolidColorPaint(SKColors.Gray, 0.1f),
                    }
                };

                // Обновляем индикаторы
                UpdateIndicators(history, rsi);

                // Прогноз
                UpdatePrediction(history);

                StatusText.Text = $"✅ График {coinId} за {days} д";
            }
            catch (Exception ex)
            {
                StatusText.Text = $"❌ Ошибка графика: {ex.Message}";
            }
        }

        // ==============================================================
        // ТЕХНИЧЕСКИЕ ИНДИКАТОРЫ
        // ==============================================================

        private List<double> CalculateSMA(List<double> prices, int period)
        {
            var sma = new List<double>();
            for (int i = 0; i < prices.Count; i++)
            {
                if (i < period - 1)
                {
                    sma.Add(double.NaN);
                }
                else
                {
                    sma.Add(prices.Skip(i - period + 1).Take(period).Average());
                }
            }
            return sma;
        }

        private List<double> CalculateRSI(List<double> prices, int period)
        {
            var rsi = new List<double>();
            if (prices.Count < period + 1)
            {
                for (int i = 0; i < prices.Count; i++) rsi.Add(double.NaN);
                return rsi;
            }

            for (int i = 0; i < prices.Count; i++)
            {
                if (i < period)
                {
                    rsi.Add(double.NaN);
                    continue;
                }

                double gain = 0, loss = 0;
                for (int j = i - period + 1; j <= i; j++)
                {
                    var diff = prices[j] - prices[j - 1];
                    if (diff > 0) gain += diff;
                    else loss -= diff;
                }

                var avgGain = gain / period;
                var avgLoss = loss / period;

                if (avgLoss == 0)
                    rsi.Add(100);
                else
                {
                    var rs = avgGain / avgLoss;
                    rsi.Add(100 - (100 / (1 + rs)));
                }
            }
            return rsi;
        }

        private double CalculateVolatility(List<double> prices)
        {
            if (prices.Count < 2) return 0;

            var returns = new List<double>();
            for (int i = 1; i < prices.Count; i++)
            {
                if (prices[i - 1] != 0)
                    returns.Add((prices[i] - prices[i - 1]) / prices[i - 1]);
            }

            if (returns.Count == 0) return 0;

            var mean = returns.Average();
            var variance = returns.Select(r => Math.Pow(r - mean, 2)).Average();
            var dailyStd = Math.Sqrt(variance);

            return dailyStd * Math.Sqrt(252) * 100;
        }

        private void UpdateIndicators(List<PricePoint> history, List<double> rsi)
        {
            var prices = history.Select(p => p.Price).ToList();
            var sma7 = CalculateSMA(prices, 7);
            var sma25 = CalculateSMA(prices, 25);

            Sma7Text.Text = sma7.LastOrDefault(v => !double.IsNaN(v)) > 0
                ? $"${sma7.Last(v => !double.IsNaN(v)):N2}"
                : "—";

            Sma25Text.Text = sma25.LastOrDefault(v => !double.IsNaN(v)) > 0
                ? $"${sma25.Last(v => !double.IsNaN(v)):N2}"
                : "—";

            var lastRsi = rsi.LastOrDefault(v => !double.IsNaN(v));
            RsiValueText.Text = lastRsi > 0 ? $"{lastRsi:N1}" : "—";

            // Цвет RSI
            if (lastRsi > 70)
                RsiValueText.Foreground = new SolidColorBrush(Color.FromRgb(255, 68, 68));
            else if (lastRsi < 30)
                RsiValueText.Foreground = new SolidColorBrush(Color.FromRgb(0, 255, 136));
            else
                RsiValueText.Foreground = new SolidColorBrush(Color.FromRgb(255, 215, 0));

            // Волатильность
            var vol = CalculateVolatility(prices);
            VolatilityText.Text = $"{vol:N1}%";
        }

        private void UpdatePrediction(List<PricePoint> history)
        {
            if (history.Count < 7)
            {
                PredictionText.Text = "Недостаточно данных для прогноза (нужно минимум 7 дней).";
                return;
            }

            // Простая линейная регрессия по последним 7 дням
            var recent = history.TakeLast(7).ToList();
            var x = Enumerable.Range(0, 7).Select(i => (double)i).ToArray();
            var y = recent.Select(p => p.Price).ToArray();

            var n = 7;
            var slope = (n * x.Zip(y, (xi, yi) => xi * yi).Sum() - x.Sum() * y.Sum())
                        / (n * x.Select(xi => xi * xi).Sum() - Math.Pow(x.Sum(), 2));
            var intercept = (y.Sum() - slope * x.Sum()) / n;

            var lastPrice = y.Last();
            var predictions = new List<double>();
            for (int i = 7; i < 14; i++)
            {
                predictions.Add(slope * i + intercept);
            }

            var predictedPrice = predictions.Last();
            var change = ((predictedPrice - lastPrice) / lastPrice) * 100;

            var direction = change >= 0 ? "📈 рост" : "📉 снижение";
            var weeklyPredictions = string.Join(" → ",
                predictions.Select((p, i) => $"${p:N2}"));

            PredictionText.Text = $"Прогноз на 7 дней: {direction} на {Math.Abs(change):N2}%\n\n"
                                + $"Текущая цена: ${lastPrice:N2}\n"
                                + $"Прогноз через 7 дней: ${predictedPrice:N2}\n\n"
                                + $"📊 Дневной прогноз:\n{weeklyPredictions}\n\n"
                                + "⚡ Основано на линейной регрессии последних 7 дней.";
        }

        // ==============================================================
        // ПЕРИОД ГРАФИКА
        // ==============================================================

        private async void ChartPeriod_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && int.TryParse(btn.Tag?.ToString(), out int days))
            {
                _currentChartDays = days;

                // Подсветка активной кнопки
                foreach (var b in new[] { Btn1D, Btn7D, Btn30D, Btn90D, Btn1Y })
                {
                    b.Background = new SolidColorBrush(Color.FromRgb(26, 26, 46));
                    b.BorderBrush = new SolidColorBrush(Color.FromRgb(51, 51, 68));
                    b.BorderThickness = new Thickness(1);
                }
                btn.Background = new SolidColorBrush(Color.FromRgb(15, 52, 96));
                btn.BorderThickness = new Thickness(0);

                if (_selectedCoin != null)
                {
                    await LoadChartAsync(_selectedCoin.Id, days);
                }
            }
        }

        // ==============================================================
        // ПОИСК
        // ==============================================================

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            var search = SearchBox.Text?.ToLower() ?? "";
            if (string.IsNullOrEmpty(search))
            {
                CoinsList.ItemsSource = _allCoins;
            }
            else
            {
                CoinsList.ItemsSource = _allCoins.Where(c =>
                    c.Name.ToLower().Contains(search) ||
                    c.Symbol.ToLower().Contains(search)).ToList();
            }
        }

        // ==============================================================
        // КНОПКИ
        // ==============================================================

        private async void RefreshAll_Click(object sender, RoutedEventArgs e)
        {
            await RefreshDataAsync();
        }

        private void ExportCSV_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedCoin == null)
            {
                MessageBox.Show("Сначала выберите монету!", "Экспорт", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var dialog = new Microsoft.Win32.SaveFileDialog
            {
                Filter = "CSV файлы (*.csv)|*.csv|Все файлы (*.*)|*.*",
                FileName = $"crypto_{_selectedCoin.Id}_{DateTime.Now:yyyyMMdd}.csv",
            };

            if (dialog.ShowDialog() == true)
            {
                try
                {
                    // Экспортируем текущие данные
                    using var writer = new StreamWriter(dialog.FileName);
                    writer.WriteLine("Coin,Symbol,Price,Change24h,MarketCap,Volume24h,Timestamp");
                    writer.WriteLine($"{_selectedCoin.Name},{_selectedCoin.Symbol}," +
                                     $"{_selectedCoin.Price.ToString(CultureInfo.InvariantCulture)}," +
                                     $"{_selectedCoin.Change24h.ToString(CultureInfo.InvariantCulture)}," +
                                     $"{_selectedCoin.MarketCap.ToString(CultureInfo.InvariantCulture)}," +
                                     $"{_selectedCoin.Volume24h.ToString(CultureInfo.InvariantCulture)}," +
                                     $"{DateTime.Now:yyyy-MM-dd HH:mm:ss}");

                    StatusText.Text = $"✅ Экспортировано в {dialog.FileName}";
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка экспорта: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        // ==============================================================
        // ЗАГОЛОВОК ОКНА
        // ==============================================================

        private void Minimize_Click(object sender, RoutedEventArgs e) => WindowState = WindowState.Minimized;
        private void Maximize_Click(object sender, RoutedEventArgs e) =>
            WindowState = WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;
        private void Close_Click(object sender, RoutedEventArgs e) => Close();

        protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
        {
            base.OnMouseLeftButtonDown(e);
            if (e.LeftButton == MouseButtonState.Pressed)
                DragMove();
        }

        // ==============================================================
        // ФОРМАТТЕРЫ
        // ==============================================================

        private static string FormatLargeNumber(double num)
        {
            if (num >= 1e12) return $"${num / 1e12:N2}T";
            if (num >= 1e9) return $"${num / 1e9:N2}B";
            if (num >= 1e6) return $"${num / 1e6:N2}M";
            if (num >= 1e3) return $"${num / 1e3:N2}K";
            return $"${num:N2}";
        }
    }
}
