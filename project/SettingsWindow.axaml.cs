using System.Globalization;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Styling;

namespace project;

public partial class SettingsWindow : Window
{
    public string WindowWidth { get; set; } = "";
    public double WidthValue { get; private set; } = 600;
    public bool IsDarkTheme { get; private set; }
    public bool IsApplied { get; private set; }

    public SettingsWindow()
    {
        InitializeComponent();
    }

    public SettingsWindow(MainWindow window)
    {
        InitializeComponent();

        WindowWidth = window.Width.ToString(CultureInfo.InvariantCulture);
        IsDarkTheme = window.RequestedThemeVariant == ThemeVariant.Dark;
        RequestedThemeVariant = window.RequestedThemeVariant;

        LightRadio.IsChecked = !IsDarkTheme;
        DarkRadio.IsChecked = IsDarkTheme;

        DataContext = this;
    }

    private void Apply_Click(object? sender, RoutedEventArgs e)
    {
        if (!double.TryParse(WindowWidth, NumberStyles.Float,
                CultureInfo.InvariantCulture, out double width)
            || width < 500 || width > 1920)
        {
            return;
        }

        WidthValue = width;
        IsDarkTheme = DarkRadio.IsChecked == true;
        IsApplied = true;
        Close();
    }

    private void Cancel_Click(object? sender, RoutedEventArgs e)
    {
        Close();
    }
}