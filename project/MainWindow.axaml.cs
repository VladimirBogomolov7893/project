using Avalonia.Controls;

namespace project;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void ClearButton_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        SurnameBox.Text = "";
        WeightBox.Text = "";
        HeightBox.Text = "";

        ImtRadio.IsChecked = true;
        ExplanationCheck.IsChecked = false;

        ResultText.Text = "Здесь появится результат расчёта.";
    }

    private void CalculateButton_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        string surname = SurnameBox.Text ?? "";

        double weight = double.Parse(WeightBox.Text);
        double height = double.Parse(HeightBox.Text);

        // Перевод роста в метры
        double heightM = height / 100;

        // Расчёт ИМТ
        double imt = weight / (heightM * heightM);

        // Определение категории
        string category;

        if (imt < 18.5)
            category = "Недостаточная масса тела";
        else if (imt < 25)
            category = "Нормальная масса тела";
        else if (imt < 30)
            category = "Избыточная масса тела";
        else
            category = "Ожирение";

        // Рекомендуемый вес
        double recommendedWeight = 22 * heightM * heightM;

        // Выбор операции
        if (ImtRadio.IsChecked == true)
        {
            ResultText.Text =
                $"Студент: {surname}\n" +
                $"Индекс массы тела: {imt:F2}";
        }
        else if (CategoryRadio.IsChecked == true)
        {
            ResultText.Text =
                $"Студент: {surname}\n" +
                $"ИМТ: {imt:F2}\n" +
                $"Категория: {category}";

            if (ExplanationCheck.IsChecked == true)
            {
                ResultText.Text +=
                    "\n\nПояснение: категория определяется " +
                    "по значению индекса массы тела.";
            }
        }
        else if (RecommendedRadio.IsChecked == true)
        {
            ResultText.Text =
                $"Студент: {surname}\n" +
                $"Рекомендуемый вес: {recommendedWeight:F2} кг";
        }
    }
}