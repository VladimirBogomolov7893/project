using System;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Styling;

namespace project;

public partial class MainWindow : Window, INotifyPropertyChanged
{
    public new event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged(string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    private string _surname = "";
    private string _weight = "";
    private string _heightValue = "";
    private bool _isImt = true;
    private bool _isCategory;
    private bool _isRecommended;
    private bool _explanation;
    private string _result = "Здесь появится результат расчёта.";

    public string Surname
    {
        get => _surname;
        set
        {
            if (_surname != value)
            {
                _surname = value;
                OnPropertyChanged(nameof(Surname));
                AutoCalculate();
            }
        }
    }

    public string Weight
    {
        get => _weight;
        set
        {
            if (_weight != value)
            {
                _weight = value;
                OnPropertyChanged(nameof(Weight));
                AutoCalculate();
            }
        }
    }

    public string HeightValue
    {
        get => _heightValue;
        set
        {
            if (_heightValue != value)
            {
                _heightValue = value;
                OnPropertyChanged(nameof(HeightValue));
                AutoCalculate();
            }
        }
    }

    public bool IsImt
    {
        get => _isImt;
        set
        {
            if (_isImt != value)
            {
                _isImt = value;
                OnPropertyChanged(nameof(IsImt));
                AutoCalculate();
            }
        }
    }

    public bool IsCategory
    {
        get => _isCategory;
        set
        {
            if (_isCategory != value)
            {
                _isCategory = value;
                OnPropertyChanged(nameof(IsCategory));
                AutoCalculate();
            }
        }
    }

    public bool IsRecommended
    {
        get => _isRecommended;
        set
        {
            if (_isRecommended != value)
            {
                _isRecommended = value;
                OnPropertyChanged(nameof(IsRecommended));
                AutoCalculate();
            }
        }
    }

    public bool Explanation
    {
        get => _explanation;
        set
        {
            if (_explanation != value)
            {
                _explanation = value;
                OnPropertyChanged(nameof(Explanation));
                AutoCalculate();
            }
        }
    }

    public string Result
    {
        get => _result;
        set
        {
            if (_result != value)
            {
                _result = value;
                OnPropertyChanged(nameof(Result));
            }
        }
    }

    public MainWindow()
    {
        InitializeComponent();
        LoadSettings();
        DataContext = this;
    }

    private void LoadSettings()
    {
        if (!File.Exists("settings.txt"))
            return;

        string[] lines = File.ReadAllLines("settings.txt");

        if (lines.Length < 2)
            return;

        if (double.TryParse(lines[0],
            CultureInfo.InvariantCulture, out double width)
            && width >= 500 && width <= 1920)
        {
            Width = width;
        }

        if (lines[1] == "Dark")
            RequestedThemeVariant = ThemeVariant.Dark;
        else if (lines[1] == "Light")
            RequestedThemeVariant = ThemeVariant.Light;
    }

    private void SaveSettings(double width, bool isDarkTheme)
    {
        string theme = isDarkTheme ? "Dark" : "Light";

        File.WriteAllLines("settings.txt", new string[]
        {
        width.ToString(CultureInfo.InvariantCulture),
        theme
        });
    }

    private void Input_TextChanged(object? sender, TextChangedEventArgs e)
    {
        AutoCalculate();
    }

    private void CalculateButton_Click(object? sender, RoutedEventArgs e)
    {
        PerformCalculation();
    }

    private void ClearButton_Click(object? sender, RoutedEventArgs e)
    {
        Surname = "";
        Weight = "";
        HeightValue = "";
        IsImt = true;
        IsCategory = false;
        IsRecommended = false;
        Explanation = false;
        Result = "Здесь появится результат расчёта.";
    }

    private void Exit_Click(object? sender, RoutedEventArgs e)
    {
        Close();
    }

    private void Toolbar_Click(object? sender, RoutedEventArgs e)
    {
        Toolbar.IsVisible = !Toolbar.IsVisible;
    }

    private void NormalText_Click(object? sender, RoutedEventArgs e)
    {
        FontSize = 14;
    }

    private void LargeText_Click(object? sender, RoutedEventArgs e)
    {
        FontSize = 18;
    }

    private async void Settings_Click(object? sender, RoutedEventArgs e)
    {
        SettingsWindow settings = new SettingsWindow(this);
        await settings.ShowDialog(this);

        if (!settings.IsApplied)
            return;

        Width = settings.WidthValue;
        RequestedThemeVariant = settings.IsDarkTheme
            ? ThemeVariant.Dark
            : ThemeVariant.Light;

        SaveSettings(settings.WidthValue, settings.IsDarkTheme);
    }


    private void AutoCalculate()
    {
        if (string.IsNullOrWhiteSpace(Surname) || 
            string.IsNullOrWhiteSpace(Weight) || 
            string.IsNullOrWhiteSpace(HeightValue))
        {
            return;
        }

        if (!double.TryParse(Weight, out double weight) ||
            !double.TryParse(HeightValue, out double height) ||
            weight <= 0 || height <= 0)
        {
            return;
        }

        PerformCalculation();
    }

    private void PerformCalculation()
    {
        if (string.IsNullOrWhiteSpace(Surname))
        {
            Result = "Введите фамилию студента.";
            return;
        }

        if (!double.TryParse(Weight, out double weight) ||
            !double.TryParse(HeightValue, out double height) ||
            weight <= 0 || height <= 0)
        {
            Result = "Введите правильный вес и рост.";
            return;
        }

        double heightM = height / 100;
        double imt = weight / (heightM * heightM);

        string category;

        if (imt < 18.5)
            category = "Недостаточный вес";
        else if (imt < 25)
            category = "Нормальный вес";
        else if (imt < 30)
            category = "Избыточный вес";
        else
            category = "Ожирение";

        if (IsImt)
        {
            Result = $"{Surname}\nИМТ: {imt:F2}";
        }
        else if (IsCategory)
        {
            Result = $"{Surname}\nКатегория: {category}";
        }
        else if (IsRecommended)
        {
            double recommended = 22 * heightM * heightM;
            Result = $"{Surname}\nРекомендуемый вес: {recommended:F2} кг";
        }

        if (Explanation)
        {
            Result += $"\nКатегория веса: {category}";
        }
    }
}
