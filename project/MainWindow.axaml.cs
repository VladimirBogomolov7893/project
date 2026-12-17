using System;
using System.Globalization;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Styling;

namespace project;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    // Очистка полей
    private void ClearButton_Click(object? sender, RoutedEventArgs e)
    {
        SurnameBox.Text = "";
        WeightBox.Text = "";
        HeightBox.Text = "";

        ImtRadio.IsChecked = true;
        ExplanationCheck.IsChecked = false;

        ResultText.Text = "Здесь появится результат расчёта.";
    }

    // Выполнение расчёта
    private void CalculateButton_Click(object? sender, RoutedEventArgs e)
    {
        string surname = SurnameBox.Text ?? "";

        if (string.IsNullOrWhiteSpace(surname))
        {
            ResultText.Text = "Введите фамилию студента.";
            return;
        }

        if (!TryPositive(WeightBox.Text, out double weight))
        {
            ResultText.Text = "Введите корректный положительный вес.";
            return;
        }

        if (!TryPositive(HeightBox.Text, out double height))
        {
            ResultText.Text = "Введите корректный положительный рост.";
            return;
        }

        double heightM = height / 100;
        double imt = weight / (heightM * heightM);

        string category;

        if (imt < 18.5)
            category = "Недостаточная масса тела";
        else if (imt < 25)
            category = "Нормальная масса тела";
        else if (imt < 30)
            category = "Избыточная масса тела";
        else
            category = "Ожирение";

        double recommendedWeight = 22 * heightM * heightM;

        // Расчёт ИМТ
        if (ImtRadio.IsChecked == true)
        {
            ResultText.Text =
                $"Студент: {surname}\n" +
                $"Индекс массы тела: {imt:F2}";
        }

        // Определение категории веса
        else if (CategoryRadio.IsChecked == true)
        {
            ResultText.Text =
                $"Студент: {surname}\n" +
                $"ИМТ: {imt:F2}\n" +
                $"Категория: {category}";

            if (ExplanationCheck.IsChecked == true)
            {
                ResultText.Text +=
                    "\n\nКатегория определяется по значению ИМТ.";
            }
        }

        // Расчёт рекомендуемого веса
        else if (RecommendedRadio.IsChecked == true)
        {
            ResultText.Text =
                $"Студент: {surname}\n" +
                $"Рекомендуемый вес: {recommendedWeight:F2} кг";
        }
    }

    // Проверка числовых данных
    private static bool TryPositive(string? text, out double value)
    {
        return double.TryParse(
            text?.Replace(',', '.'),
            NumberStyles.Float,
            CultureInfo.InvariantCulture,
            out value)
            && double.IsFinite(value)
            && value > 0;
    }

    // Выход из программы
    private void Exit_Click(object? sender, RoutedEventArgs e)
    {
        Close();
    }

    // Показать или скрыть панель инструментов
    private void Toolbar_Click(object? sender, RoutedEventArgs e)
    {
        Toolbar.IsVisible = !Toolbar.IsVisible;
    }

    // Обычный размер текста
    private void NormalText_Click(object? sender, RoutedEventArgs e)
    {
        FontSize = 14;
    }

    // Крупный размер текста
    private void LargeText_Click(object? sender, RoutedEventArgs e)
    {
        FontSize = 18;
    }

    // Светлая тема
    private void LightTheme_Click(object? sender, RoutedEventArgs e)
    {
        RequestedThemeVariant = ThemeVariant.Light;
    }

    // Тёмная тема
    private void DarkTheme_Click(object? sender, RoutedEventArgs e)
    {
        RequestedThemeVariant = ThemeVariant.Dark;
    }
}