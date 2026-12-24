using System.Globalization;
using System.Windows;
using System.Windows.Controls;

namespace Employees;

public partial class StaffWindow : Window
{
    private static readonly CultureInfo Russian = CultureInfo.GetCultureInfo("ru-RU");

    public StaffWindow()
    {
        InitializeComponent();
        Issued.DisplayDateEnd = DateTime.Today;
    }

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
        var card = new StaffCard(name, position, salary);
        Staff.Items.Add(card);
        Staff.SelectedItem = card;
        Staff.ScrollIntoView(card);
        FullName.Clear();
    }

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
        Bank.SelectedIndex = card.Bank is Sberbank ? 0 : 1;
        ShowPayment(card);
        Status.Text = "Подробности квалификации необязательны. Сохраните изменения перед выбором другого сотрудника.";
    }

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

    private void ChangeBank(object sender, SelectionChangedEventArgs e)
    {
        if (Staff.SelectedItem is not StaffCard card) return;
        card.Bank = Bank.SelectedIndex == 0 ? new Sberbank() : new Gazprombank();
        ShowPayment(card);
    }

    private void ShowPayment(StaffCard card)
    {
        decimal payment = card.Payment;
        Breakdown.Text = string.Format(Russian, "Оклад {0:N2} ₽     Комиссия {1:N2} ₽",
            card.Salary, card.Salary - payment);
        Payment.Text = "К выплате " + payment.ToString("N2", Russian) + " ₽";
    }
}
