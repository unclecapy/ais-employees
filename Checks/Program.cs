using Employees;
using System.Windows;
using System.Windows.Controls;

static class Program
{
    /// <summary>Проверяет расчёт выплат, декораторы и действия в форме</summary>
    [STAThread]
    static void Main()
    {
        TestEmployees();
        TestWindow();
        Console.WriteLine("Все проверки пройдены");
    }

    /// <summary>Прерывает проверку при нарушении ожидаемого условия</summary>
    /// <param name="ok">Результат сравнения</param>
    /// <param name="name">Название проверки</param>
    static void Check(bool ok, string name)
    {
        if (!ok) throw new Exception(name);
        Console.WriteLine("OK  " + name);
    }

    /// <summary>Имитирует ввод и смену сотрудника в окне WPF</summary>
    static void TestWindow()
    {
        var window = new StaffWindow();
        window.Measure(new Size(920, 670));
        T Control<T>(string name) => (T)window.FindName(name);
        void Click(string name) => Control<Button>(name).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));

        var staff = Control<ListBox>("Staff");
        var name = Control<TextBox>("FullName");
        var salary = Control<TextBox>("Salary");
        var bank = Control<ComboBox>("Bank");
        name.Text = "Анна";
        salary.Text = "-1";
        Click("AddButton");
        Check(staff.Items.Count == 0, "Отрицательный оклад отклонён");
        salary.Text = "100000,00";
        Click("AddButton");
        var certificates = Control<ListBox>("Certificates");
        var degrees = Control<ListBox>("Degrees");
        var first = (StaffCard)staff.SelectedItem;
        Control<TextBox>("Year").Text = "9999";
        Click("SaveDegree");
        Check(first.Degrees.Count == 0, "Отказ при будущем годе защиты");
        Control<TextBox>("Year").Text = "2022";
        Control<ComboBox>("DegreeTitle").Text = "Кандидат наук";
        Click("SaveDegree");
        Control<ComboBox>("DegreeTitle").Text = "Доктор наук";
        Control<TextBox>("Year").Text = "2025";
        Click("SaveDegree");
        Check(first.Degrees.Count == 2 && first.GetInfo().Contains("2022") &&
              first.GetInfo().Contains("2025"), "Две степени с разными годами защиты");
        Control<TextBox>("Certificate").Text = "B1";
        Control<DatePicker>("Issued").SelectedDate = new DateTime(2022, 1, 1);
        Click("SaveCertificate");
        Control<TextBox>("Certificate").Text = "IELTS";
        Click("SaveCertificate");
        Check(first.Certificates.Count == 2 && first.GetInfo().Contains("B1 от 01.01.2022") &&
              first.GetInfo().Contains("IELTS"), "Два сертификата на одной карточке");
        Control<TextBox>("Certificate").Text = "IELTS";
        Click("SaveCertificate");
        Check(first.Certificates.Count == 2, "Защита от одинаковых записей");
        bank.SelectedIndex = 1;
        Check(first.Payment == 98500m && first.HasEnglish, "Сохранение карточки и смена банка");
        name.Text = "Иван";
        Click("AddButton");
        Check(bank.SelectedIndex == 0 && degrees.Items.Count == 0 && certificates.Items.Count == 0,
              "Независимая вторая карточка");
        staff.SelectedIndex = 0;
        Check(bank.SelectedIndex == 1 && Control<TextBlock>("Info").Text == first.GetInfo() &&
              degrees.Items.Count == 2 && certificates.Items.Count == 2, "Возврат к первому сотруднику");
        certificates.SelectedIndex = 0;
        Control<TextBox>("Certificate").Text = "PET";
        Click("SaveCertificate");
        degrees.SelectedIndex = 1;
        Control<TextBox>("Topic").Text = "Акустика";
        Click("SaveDegree");
        Check(first.Certificates.Count == 2 && first.Certificates[0].Title == "PET" &&
              first.Degrees.Count == 2 && first.Degrees[1].Topic == "Акустика", "Редактирование отдельных записей");
        certificates.SelectedIndex = 0;
        Click("RemoveCertificate");
        degrees.SelectedIndex = 1;
        Click("RemoveDegree");
        Check(first.Certificates.Single().Title == "IELTS" && first.Degrees.Single().Year == 2022,
              "Удаление только выбранных записей");
        bank.SelectedIndex = 0;
        Check(first.Payment == 99000m, "Возврат к Сбербанку через форму");
        window.Close();
    }

    /// <summary>Проверяет сочетания квалификаций и замену банка во время работы</summary>
    static void TestEmployees()
    {
        var card = new StaffCard("Анна", new Engineer(), 100000m);
        Check(card.GetInfo() == "Инженер", "Должность без дополнительных характеристик");

        card.HasEnglish = true;
        Check(card.GetInfo().Contains("Intermediate"), "Английский без сертификата");
        card.Certificates.Add(new CertificateInfo("B1", new DateTime(2024, 5, 12)));
        string english = card.GetInfo();
        Check(english.Contains("Intermediate") && english.Contains("B1 от 12.05.2024"), "Сертификат");

        card.Degrees.Add(new DegreeInfo("Кандидат наук", "Физика", "Оптика", 2023));
        string both = card.GetInfo();
        Check(both.StartsWith(english) && both.Contains("Физика, «Оптика», 2023 г.") &&
              both == card.GetInfo(), "Два декоратора без повторов");
        card.Certificates.Clear();
        card.HasEnglish = false;
        Check(!card.GetInfo().Contains("Intermediate") && card.GetInfo().Contains("Физика"),
              "Снятие одной характеристики");

        var other = new StaffCard("Иван", new Assistant(), 100000m);
        Check(card.Payment == 99000m, "Сбербанк");
        card.Bank = new Gazprombank();
        Check(card.Payment == 98500m && other.Payment == 99000m, "Смена банка одного сотрудника");
        card.Bank = new Sberbank();
        Check(card.Payment == 99000m && card.GetInfo().Contains("Оптика"), "Возврат в первый банк");
        Check(new Gazprombank().Calculate(101m) == 99.49m, "Округление до копеек");
    }
}
