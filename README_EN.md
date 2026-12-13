<img src="./assets/banner.svg" width="100%" alt="Crypto Desktop">

**English** · [Русский](README.md) · [Azərbaycan](README_AZ.md)

<div align="center">
  <h1>🚀 Crypto Desktop Analyzer</h1>
  <p><em>A professional desktop cryptocurrency analyzer for Windows</em></p>
  <p>
    <img src="https://img.shields.io/badge/C%23-12.0-blue" alt="C#">
    <img src="https://img.shields.io/badge/WPF-.NET_8-512BD4" alt="WPF">
    <img src="https://img.shields.io/badge/LiveCharts2-Graphs-FF6B6B" alt="LiveCharts">
    <img src="https://img.shields.io/badge/API-CoinGecko-green" alt="API">
    <img src="https://img.shields.io/badge/GUI-Desktop-00d2ff" alt="Desktop">
  </p>
</div>

---

## ✨ Features

| Feature | Description |
|---------|----------|
| 💰 **50+ cryptocurrencies** | Top coins with real CoinGecko data |
| 📈 **Clear charts** | LiveCharts2 with a dark theme, SMA (7, 25), RSI (14) |
| 🔍 **Search** | Filter coins by name and symbol |
| 📊 **Technical analysis** | RSI, volatility, and moving averages |
| 🔮 **Forecast** | Linear regression 7 days ahead |
| 📤 **CSV export** | Save data for the selected coin |
| 🎨 **Dark theme** | A stylish interface in dark colors |
| ⚡ **Auto-refresh** | Data refreshes every 60 seconds |

---

## 🖥️ Screenshots

```
┌─────────────────────────────────────────────────────────────────────┐
│ 🚀 Crypto Desktop Analyzer v1.0                         ─ ☐ ✕    │
├─────────────────────────────────────────────────────────────────────┤
│ ┌──────────────┐ ┌────────────────────────────────────────────────┐ │
│ │ 💎 Криптовал. │ │ 📈 Bitcoin (BTC)                              │ │
│ │ ───────────── │ │ 💵 $67,432.15                                 │ │
│ │ ₿ Bitcoin BTC │ │ ┌──────────────────┐ ┌──────────────────┐     │ │
│ │ ⟠ Ethereum ETH│ │ │24ч: +2.34%      │ │7д: +5.67%       │     │ │
│ │ 💵 Tether USDT│ │ ├──────────────────┤ ├──────────────────┤     │ │
│ │ ✕ XRP  XRP   │ │ │Кап: $1.32T      │ │Объём: $45.6B    │     │ │
│ │ ...           │ │ └──────────────────┘ └──────────────────┘     │ │
│ │ [🔄 Обновить] │ │                                                │ │
│ │ [📤 Экспорт]  │ │  ╭─────────── График цены ───────────╮       │ │
│ └──────────────┘ │  │  📈 📉                    SMA     │       │ │
│                  │  │  ╰────────────────────────────────╯       │ │
│                  │  │  📊 RSI (14)                              │ │
│                  │  │  ╰────────────────────────────────╯       │ │
│                  │  │  ┌──────┐ ┌──────┐ ┌──────┐ ┌──────┐    │ │
│                  │  │  │Волат.│ │SMA 7 │ │SMA 25│ │RSI   │    │ │
│                  │  │  │45.2% │ │$66.8K│ │$65.1K│ │ 52.3 │    │ │
│                  │  │  └──────┘ └──────┘ └──────┘ └──────┘    │ │
│                  │  │  🔮 Прогноз на 7 дней: 📈 +2.15%        │ │
│                  └──────────────────────────────────────────────┘ │
└─────────────────────────────────────────────────────────────────────┘
```

---

## 📦 Installation and launch

### Requirements
- Windows 10/11
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- (optional) Visual Studio 2022 or JetBrains Rider

### Quick start

```bash
# 1. Клонируем
git clone https://github.com/Otec999/Crypto_Desktop_Analyzer.git
cd Crypto_Desktop_Analyzer/CryptoAnalyzer

# 2. Восстанавливаем зависимости
dotnet restore

# 3. Запускаем
dotnet run

# Или собираем .exe
dotnet publish -c Release -o publish
```

---

## 🧠 Architecture

```
┌─────────────────────────────────────────────┐
│              MainWindow.xaml                │
│         (WPF разметка интерфейса)            │
├─────────────────────────────────────────────┤
│            MainWindow.xaml.cs               │
│     (Логика: API, графики, индикаторы)       │
├─────────────────────────────────────────────┤
│            CoinGeckoService                 │
│     (HTTP-клиент для CoinGecko API)          │
├─────────────────────────────────────────────┤
│            CoinModel                        │
│     (Модель данных с INotifyPropertyChanged)  │
├─────────────────────────────────────────────┤
│            DarkTheme.xaml                   │
│     (Стили и ресурсы тёмной темы)            │
└─────────────────────────────────────────────┘
```

### Technical details

- **C# 12 / .NET 8** — a modern stack
- **WPF (Windows Presentation Foundation)** — native GUI
- **LiveCharts2 (SkiaSharp)** — high-performance charts
- **CoinGecko API** — real data, no API key
- **MVVM-like** — model and view stay separate
- **Asynchrony** — async/await for every network request
- **Dark theme** — custom styles and colors

### Indicators

| Indicator | Period | Description |
|-----------|--------|----------|
| **SMA 7** | 7 days | Simple moving average |
| **SMA 25** | 25 days | Longer-term moving average |
| **RSI 14** | 14 days | Relative strength index |
| **Volatility** | Annualized | Standard deviation * √252 |

---

## 🛠️ Technologies

| Technology | Purpose |
|------------|------------|
| **C# 12** | Main language |
| **WPF / XAML** | GUI (Window, Styles, Templates) |
| **LiveCharts2** | Interactive charts |
| **SkiaSharp** | Graphics rendering |
| **Newtonsoft.Json** | JSON parsing |
| **HttpClient** | API requests |
| **.NET 8** | Platform |

---

## 🎯 For an Upwork portfolio

This project demonstrates:

| Skill | What it shows |
|-------|------------|
| **C# / .NET** | A complete WPF application |
| **Desktop GUI** | Windows, styles, themes, and a custom title bar |
| **REST API** | CoinGecko integration |
| **Data Visualization** | LiveCharts2 — real data series |
| **Financial Analysis** | SMA, RSI, Volatility, Predictions |
| **Async Programming** | async/await and network I/O |
| **OOP / MVVM** | Clean architecture and separated layers |
| **Export** | CSV generation |

---

## 📁 Project structure

```
Crypto_Desktop_Analyzer/
├── README.md
└── CryptoAnalyzer/
    ├── CryptoAnalyzer.csproj        ← Файл проекта
    ├── App.xaml / App.xaml.cs       ← Точка входа
    ├── MainWindow.xaml              ← GUI разметка
    ├── MainWindow.xaml.cs            ← Вся логика
    └── Styles/
        └── DarkTheme.xaml           ← Тёмная тема
```

---

## 📄 License

MIT — use it freely, fork it, and show it to clients.

---

<div align="center">
  <p>⭐ If this project is useful, star it on GitHub!</p>
</div>
