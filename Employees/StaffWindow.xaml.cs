using System.Globalization;
using System.Windows;
using System.Windows.Controls;

namespace Employees;

public partial class StaffWindow : Window
{
    private static readonly CultureInfo Russian = CultureInfo.GetCultureInfo("ru-RU");

    /// <summary>Загружает список банков и ограничивает дату выдачи сертификата</summary>
    public StaffWindow()
    {
        InitializeComponent();
        Bank.ItemsSource = new ISalaryService[] { new Sberbank(), new Gazprombank() };
        Issued.DisplayDateEnd = DateTime.Today;
    }

    /// <summary>Проверяет имя и оклад перед добавлением сотрудника</summary>
    /// <param name="sender">Элемент, вызвавший событие</param>
    /// <param name="e">Данные события</param>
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

    /// <summary>Восстанавливает квалификации и банк выбранного сотрудника</summary>
    /// <param name="sender">Элемент, вызвавший событие</param>
    /// <param name="e">Данные события</param>
    private void SelectStaff(object sender, SelectionChangedEventArgs e)
    {
        if (Staff.SelectedItem is not StaffCard card) return;
        Details.IsEnabled = true;
        Heading.Text = card.Name;
        EnglishBox.IsChecked = card.HasEnglish;
        Certificates.ItemsSource = card.Certificates;
        Degrees.ItemsSource = card.Degrees;
        ResetCertificate();
        ResetDegree();
        Info.Text = card.GetInfo();
        Bank.SelectedItem = card.Bank;
        ShowPayment(card);
        Status.Text = "Добавьте запись или выберите существующую для изменения. Данные хранятся до закрытия программы.";
    }

    /// <summary>Позволяет отметить знание языка без сертификата</summary>
    /// <param name="sender">Элемент, вызвавший событие</param>
    /// <param name="e">Данные события</param>
    private void ChangeEnglish(object sender, RoutedEventArgs e)
    {
        if (Staff.SelectedItem is not StaffCard card) return;
        if (card.Certificates.Count > 0 && EnglishBox.IsChecked != true)
        {
            EnglishBox.IsChecked = true;
            Status.Text = "Сначала удалите сертификаты английского языка.";
            return;
        }
        card.HasEnglish = EnglishBox.IsChecked == true;
        Info.Text = card.GetInfo();
        Status.Text = "Сведения о языке обновлены.";
    }

    /// <summary>Очищает поля для ввода сертификата</summary>
    private void ResetCertificate()
    {
        Certificates.SelectedIndex = -1;
        Certificate.Text = "";
        Issued.SelectedDate = null;
        SaveCertificate.Content = "Добавить";
        RemoveCertificate.IsEnabled = false;
    }

    /// <summary>Начинает ввод новой записи</summary>
    /// <param name="sender">Элемент, вызвавший событие</param>
    /// <param name="e">Данные события</param>
    private void NewCertificate(object sender, RoutedEventArgs e)
    {
        ResetCertificate();
    }

    /// <summary>Заполняет поля для редактирования сертификата</summary>
    /// <param name="sender">Элемент, вызвавший событие</param>
    /// <param name="e">Данные события</param>
    private void SelectCertificate(object sender, SelectionChangedEventArgs e)
    {
        if (Certificates.SelectedItem is not CertificateInfo item) return;
        Certificate.Text = item.Title;
        Issued.SelectedDate = item.Issued;
        SaveCertificate.Content = "Сохранить";
        RemoveCertificate.IsEnabled = true;
    }

    /// <summary>Добавляет или изменяет сертификат</summary>
    /// <param name="sender">Элемент, вызвавший событие</param>
    /// <param name="e">Данные события</param>
    private void SaveCertificateClick(object sender, RoutedEventArgs e)
    {
        if (Staff.SelectedItem is not StaffCard card) return;
        if (string.IsNullOrWhiteSpace(Certificate.Text))
        {
            Status.Text = "Введите название сертификата.";
            return;
        }
        if (Issued.SelectedDate > DateTime.Today)
        {
            Status.Text = "Дата выдачи не может быть в будущем.";
            return;
        }
        var item = new CertificateInfo(Certificate.Text.Trim(), Issued.SelectedDate);
        int index = Certificates.SelectedIndex;
        int duplicate = card.Certificates.IndexOf(item);
        if (duplicate >= 0 && duplicate != index)
        {
            Status.Text = "Такая запись уже есть у сотрудника.";
            return;
        }
        if (index < 0) card.Certificates.Add(item);
        else card.Certificates[index] = item;
        card.HasEnglish = true;
        EnglishBox.IsChecked = true;
        ResetCertificate();
        Info.Text = card.GetInfo();
        Status.Text = "Запись сохранена. Можно добавить ещё одну.";
    }

    /// <summary>Удаляет только выбранную запись</summary>
    /// <param name="sender">Элемент, вызвавший событие</param>
    /// <param name="e">Данные события</param>
    private void DeleteCertificate(object sender, RoutedEventArgs e)
    {
        if (Staff.SelectedItem is not StaffCard card || Certificates.SelectedIndex < 0) return;
        card.Certificates.RemoveAt(Certificates.SelectedIndex);
        ResetCertificate();
        Info.Text = card.GetInfo();
        Status.Text = "Запись удалена.";
    }

    /// <summary>Очищает поля для ввода учёной степени</summary>
    private void ResetDegree()
    {
        Degrees.SelectedIndex = -1;
        DegreeTitle.Text = "";
        Field.Text = "";
        Topic.Text = "";
        Year.Text = "";
        SaveDegree.Content = "Добавить";
        RemoveDegree.IsEnabled = false;
    }

    /// <summary>Начинает ввод новой записи</summary>
    /// <param name="sender">Элемент, вызвавший событие</param>
    /// <param name="e">Данные события</param>
    private void NewDegree(object sender, RoutedEventArgs e)
    {
        ResetDegree();
    }

    /// <summary>Заполняет поля для редактирования учёной степени</summary>
    /// <param name="sender">Элемент, вызвавший событие</param>
    /// <param name="e">Данные события</param>
    private void SelectDegree(object sender, SelectionChangedEventArgs e)
    {
        if (Degrees.SelectedItem is not DegreeInfo item) return;
        DegreeTitle.Text = item.Title;
        Field.Text = item.Field;
        Topic.Text = item.Topic;
        Year.Text = item.Year?.ToString() ?? "";
        SaveDegree.Content = "Сохранить";
        RemoveDegree.IsEnabled = true;
    }

    /// <summary>Добавляет или изменяет учёную степень</summary>
    /// <param name="sender">Элемент, вызвавший событие</param>
    /// <param name="e">Данные события</param>
    private void SaveDegreeClick(object sender, RoutedEventArgs e)
    {
        if (Staff.SelectedItem is not StaffCard card) return;
        int? year = null;
        if (!string.IsNullOrWhiteSpace(Year.Text))
        {
            if (!int.TryParse(Year.Text, out int value) || value < 1000 || value > DateTime.Today.Year)
            {
                Status.Text = "Проверьте год защиты. Укажите четыре цифры, не позднее текущего года.";
                return;
            }
            year = value;
        }
        var item = new DegreeInfo(DegreeTitle.Text.Trim(), Field.Text.Trim(), Topic.Text.Trim(), year);
        int index = Degrees.SelectedIndex;
        int duplicate = card.Degrees.IndexOf(item);
        if (duplicate >= 0 && duplicate != index)
        {
            Status.Text = "Такая запись уже есть у сотрудника.";
            return;
        }
        if (index < 0) card.Degrees.Add(item);
        else card.Degrees[index] = item;
        ResetDegree();
        Info.Text = card.GetInfo();
        Status.Text = "Запись сохранена. Можно добавить ещё одну.";
    }

    /// <summary>Удаляет только выбранную запись</summary>
    /// <param name="sender">Элемент, вызвавший событие</param>
    /// <param name="e">Данные события</param>
    private void DeleteDegree(object sender, RoutedEventArgs e)
    {
        if (Staff.SelectedItem is not StaffCard card || Degrees.SelectedIndex < 0) return;
        card.Degrees.RemoveAt(Degrees.SelectedIndex);
        ResetDegree();
        Info.Text = card.GetInfo();
        Status.Text = "Запись удалена.";
    }

    /// <summary>Меняет стратегию выплаты для выбранного сотрудника</summary>
    /// <param name="sender">Элемент, вызвавший событие</param>
    /// <param name="e">Данные события</param>
    private void ChangeBank(object sender, SelectionChangedEventArgs e)
    {
        if (Staff.SelectedItem is not StaffCard card) return;
        if (Bank.SelectedItem is not ISalaryService service) return;
        card.Bank = service;
        ShowPayment(card);
    }

    /// <summary>Выводит комиссию и сумму к зачислению с точностью до копейки</summary>
    /// <param name="card">Карточка выбранного сотрудника</param>
    private void ShowPayment(StaffCard card)
    {
        decimal payment = card.Payment;
        Breakdown.Text = string.Format(Russian, "Оклад {0:N2} ₽     Комиссия {1:N2} ₽",
            card.Salary, card.Salary - payment);
        Payment.Text = "К выплате " + payment.ToString("N2", Russian) + " ₽";
    }
}
