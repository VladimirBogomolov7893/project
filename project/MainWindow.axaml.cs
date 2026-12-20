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

    private void Imt_Click(object? sender, RoutedEventArgs e)
    {
        IsImt = true;
        IsCategory = false;
        IsRecommended = false;

        AutoCalculate();
    }

    private void Category_Click(object? sender, RoutedEventArgs e)
    {
        IsImt = false;
        IsCategory = true;
        IsRecommended = false;

        AutoCalculate();
    }

    private void Recommended_Click(object? sender, RoutedEventArgs e)
    {
        IsImt = false;
        IsCategory = false;
        IsRecommended = true;

        AutoCalculate();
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
        if (string.IsNullOrWhiteSpace(Surname))
        {
            Result = "Введите фамилию студента.";
            return;
        }

        if (!TryParsePositive(Weight, out _))
        {
            Result = "Введите вес числом больше нуля.";
            return;
        }

        if (!TryParsePositive(HeightValue, out _))
        {
            Result = "Введите рост числом больше нуля.";
            return;
        }

        PerformCalculation();
    }

    private static bool TryParsePositive(string value, out double number)
    {
        number = 0;

        return (double.TryParse(value, NumberStyles.Float,
                    CultureInfo.CurrentCulture, out number)
                || double.TryParse(value, NumberStyles.Float,
                    CultureInfo.InvariantCulture, out number))
            && number > 0;
    }

    private void PerformCalculation()
    {
        if (string.IsNullOrWhiteSpace(Surname))
        {
            Result = "Введите фамилию студента.";
            return;
        }

        if (!TryParsePositive(Weight, out double weight))
        {
            Result = "Введите вес числом больше нуля.";
            return;
        }

        if (!TryParsePositive(HeightValue, out double height))
        {
            Result = "Введите рост числом больше нуля.";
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
