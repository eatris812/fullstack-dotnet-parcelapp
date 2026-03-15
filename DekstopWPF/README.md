# 💻 DekstopWPF

**DekstopWPF** — a Windows Desktop application for administering a system for managing boxes, lockers, and shipments. Built-in WPF interface provides convenient management of all system components.

## 📋 Requirements

- **.NET 8 SDK** — Download from [dotnet.microsoft.com](https://dotnet.microsoft.com)
- **Windows** — WPF is only supported on Windows

## 📁 Project Structure

- **DekstopWPF/Views/** — XAML views and code-behind
  - Lockers.xaml — locker management
  - Shipments.xaml — shipment management
  - Boxes.xaml — box management

- **DekstopWPF/App.xaml** — main application configuration window

- **DekstopWPF/MainWindow.xaml** — main interface window

- **DekstopWPF/Views/ValidationRules.cs** — validation rules for input fields

## 🚀 Quick Start

### 1. Restore dependencies

```bash
dotnet restore
```

### 2. Run the application

```bash
dotnet run
```

## 🎯 Features

- 🖥️ Built-in WPF interface for convenient management
- 🔐 Full authentication and authorization support
- 📊 Modern controls based on .NET 8
- ✅ Input data validation

## 📝 License

MIT License — free use for educational and development purposes

