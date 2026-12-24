using System.Globalization;
using System.Windows;
using System.Windows.Controls;

namespace Employees;

public partial class StaffWindow : Window
{
    private static readonly CultureInfo Russian = CultureInfo.GetCultureInfo("ru-RU");

    /// <summary>Загружает список банков и ограничивает дату выдачи сертификата.</summary>
    public StaffWindow()
    {
        InitializeComponent();
        Bank.ItemsSource = new ISalaryService[] { new Sberbank(), new Gazprombank() };
        Issued.DisplayDateEnd = DateTime.Today;
    }

    /// <summary>Проверяет имя и оклад перед добавлением сотрудника.</summary>
    /// <param name="sender">Элемент, вызвавший событие.</param>
    /// <param name="e">Данные события.</param>
    private void Add(object sender, RoutedEventArgs e)
    {
        string name = FullName.Text.Trim();
        if (name == "")
        {
            Status.Text = "Введите имя сотрудника.";
            return;
        }

        string amount = Salary.Text.Trim().Replace(',', '.');
        if (!decimal.TryParse(amount, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture,
                              out decimal salary) || salary <= 0 || decimal.Round(salary, 2) != salary)
        {
            Status.Text = "Укажите положительный оклад в рублях и копейках.";
            return;
        }

        Employee position = Position.SelectedIndex switch
        {
            0 => new Engineer(),
            1 => new Researcher(),
            _ => new Assistant()
        };
        var card = new StaffCard(name, position, salary) { Bank = (ISalaryService)Bank.Items[0] };
        Staff.Items.Add(card);
        Staff.SelectedItem = card;
        Staff.ScrollIntoView(card);
        FullName.Clear();
    }

    /// <summary>Восстанавливает квалификации и банк выбранного сотрудника.</summary>
    /// <param name="sender">Элемент, вызвавший событие.</param>
    /// <param name="e">Данные события.</param>
    private void SelectStaff(object sender, SelectionChangedEventArgs e)
    {
        if (Staff.SelectedItem is not StaffCard card) return;
        Details.IsEnabled = true;
        Heading.Text = card.Name;
        EnglishBox.IsChecked = card.HasEnglish;
        Certificate.Text = card.Certificate;
        Issued.SelectedDate = card.CertificateDate;
        DegreeBox.IsChecked = card.HasDegree;
        Field.Text = card.Field;
        Topic.Text = card.Topic;
        Year.Text = card.Year?.ToString() ?? "";
        Info.Text = card.GetInfo();
        Bank.SelectedItem = card.Bank;
        ShowPayment(card);
        Status.Text = "Подробности квалификации необязательны. Сохраните изменения перед выбором другого сотрудника.";
    }

    /// <summary>Проверяет реквизиты и обновляет описание сотрудника.</summary>
    /// <param name="sender">Элемент, вызвавший событие.</param>
    /// <param name="e">Данные события.</param>
    private void Save(object sender, RoutedEventArgs e)
    {
        if (Staff.SelectedItem is not StaffCard card) return;
        bool english = EnglishBox.IsChecked == true;
        bool degree = DegreeBox.IsChecked == true;
        if (english && Issued.SelectedDate.HasValue && string.IsNullOrWhiteSpace(Certificate.Text))
        {
            Status.Text = "Укажите название сертификата или очистите дату выдачи.";
            return;
        }

        if (english && Issued.SelectedDate > DateTime.Today)
        {
            Status.Text = "Дата выдачи не может быть в будущем.";
            return;
        }

        int? year = null;
        if (degree && !string.IsNullOrWhiteSpace(Year.Text))
        {
            if (!int.TryParse(Year.Text, out int value) || value < 1000 || value > DateTime.Today.Year)
            {
                Status.Text = "Проверьте год защиты. Укажите четыре цифры, не позднее текущего года.";
                return;
            }
            year = value;
        }

        card.HasEnglish = english;
        card.Certificate = english ? Certificate.Text.Trim() : "";
        card.CertificateDate = english ? Issued.SelectedDate : null;
        card.HasDegree = degree;
        card.Field = degree ? Field.Text.Trim() : "";
        card.Topic = degree ? Topic.Text.Trim() : "";
        card.Year = year;
        Info.Text = card.GetInfo();
        Status.Text = "Квалификация сохранена до закрытия программы.";
    }

    /// <summary>Меняет стратегию выплаты для выбранного сотрудника.</summary>
    /// <param name="sender">Элемент, вызвавший событие.</param>
    /// <param name="e">Данные события.</param>
    private void ChangeBank(object sender, SelectionChangedEventArgs e)
    {
        if (Staff.SelectedItem is not StaffCard card) return;
        if (Bank.SelectedItem is not ISalaryService service) return;
        card.Bank = service;
        ShowPayment(card);
    }

    /// <summary>Выводит комиссию и сумму к зачислению с точностью до копейки.</summary>
    /// <param name="card">Карточка выбранного сотрудника.</param>
    private void ShowPayment(StaffCard card)
    {
        decimal payment = card.Payment;
        Breakdown.Text = string.Format(Russian, "Оклад {0:N2} ₽     Комиссия {1:N2} ₽",
            card.Salary, card.Salary - payment);
        Payment.Text = "К выплате " + payment.ToString("N2", Russian) + " ₽";
    }
}
