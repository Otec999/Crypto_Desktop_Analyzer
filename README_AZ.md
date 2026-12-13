<img src="./assets/banner.svg" width="100%" alt="Crypto Desktop">

[English](README_EN.md) · [Русский](README.md) · **Azərbaycan**

<div align="center">
  <h1>🚀 Crypto Desktop Analyzer</h1>
  <p><em>Windows üçün peşəkar masaüstü kriptovalyuta analizatoru</em></p>
  <p>
    <img src="https://img.shields.io/badge/C%23-12.0-blue" alt="C#">
    <img src="https://img.shields.io/badge/WPF-.NET_8-512BD4" alt="WPF">
    <img src="https://img.shields.io/badge/LiveCharts2-Graphs-FF6B6B" alt="LiveCharts">
    <img src="https://img.shields.io/badge/API-CoinGecko-green" alt="API">
    <img src="https://img.shields.io/badge/GUI-Desktop-00d2ff" alt="Desktop">
  </p>
</div>

---

## ✨ İmkanlar

| Funksiya | Təsvir |
|---------|----------|
| 💰 **50+ kriptovalyuta** | Real CoinGecko məlumatları ilə top coin-lər |
| 📈 **Aydın qrafiklər** | Tünd mövzu ilə LiveCharts2, SMA (7, 25), RSI (14) |
| 🔍 **Axtarış** | Coin-ləri ad və simvol üzrə süzgəcdən keçirmək |
| 📊 **Texniki analiz** | RSI, dəyişkənlik və hərəkətli ortalar |
| 🔮 **Proqnoz** | 7 gün irəliyə xətti reqressiya |
| 📤 **CSV-yə ixrac** | Seçilmiş coin haqqında məlumatı saxlamaq |
| 🎨 **Tünd mövzu** | Tünd rənglərdə səliqəli interfeys |
| ⚡ **Avtomatik yeniləmə** | Məlumatlar hər 60 saniyədən bir yenilənir |

---

## 🖥️ Ekran görüntüləri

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

## 📦 Quraşdırma və işə salma

### Tələblər
- Windows 10/11
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- (istəyə bağlı) Visual Studio 2022 və ya JetBrains Rider

### Sürətli başlanğıc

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

## 🧠 Arxitektura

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

### Texniki təfərrüatlar

- **C# 12 / .NET 8** — müasir stek
- **WPF (Windows Presentation Foundation)** — yerli GUI
- **LiveCharts2 (SkiaSharp)** — yüksək məhsuldarlıqlı qrafiklər
- **CoinGecko API** — açarsız real məlumatlar
- **MVVM-like** — model və görünüşün ayrılması
- **Asinxronluq** — bütün şəbəkə sorğuları üçün async/await
- **Tünd mövzu** — xüsusi üslublar və rənglər

### Göstəricilər

| Göstərici | Dövr | Təsvir |
|-----------|--------|----------|
| **SMA 7** | 7 gün | Sadə hərəkətli orta |
| **SMA 25** | 25 gün | Uzunmüddətli hərəkətli orta |
| **RSI 14** | 14 gün | Nisbi güc indeksi |
| **Dəyişkənlik** | İllik | Standart sapma * √252 |

---

## 🛠️ Texnologiyalar

| Texnologiya | Təyinat |
|------------|------------|
| **C# 12** | Əsas dil |
| **WPF / XAML** | GUI (Window, Styles, Templates) |
| **LiveCharts2** | İnteraktiv qrafiklər |
| **SkiaSharp** | Qrafikanın çəkilməsi |
| **Newtonsoft.Json** | JSON təhlili |
| **HttpClient** | API sorğuları |
| **.NET 8** | Platforma |

---

## 🎯 Upwork portfeli üçün

Bu layihə bunları göstərir:

| Bacarıq | Nəyi göstərir |
|-------|------------|
| **C# / .NET** | Tam WPF tətbiqi |
| **Desktop GUI** | Pəncərələr, üslublar, mövzular və xüsusi başlıq zolağı |
| **REST API** | CoinGecko inteqrasiyası |
| **Data Visualization** | LiveCharts2 — real data series |
| **Financial Analysis** | SMA, RSI, Volatility, Predictions |
| **Async Programming** | async/await və şəbəkə ilə iş |
| **OOP / MVVM** | Təmiz arxitektura, təbəqələrin ayrılması |
| **Export** | CSV faylının yaradılması |

---

## 📁 Layihənin strukturu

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

## 📄 Lisenziya

MIT — sərbəst istifadə edin, fork edin və sifarişçilərə göstərin.

---

<div align="center">
  <p>⭐ Layihə faydalıdırsa, GitHub-da ulduz qoyun!</p>
</div>
