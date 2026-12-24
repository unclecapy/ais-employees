using Employees;
using System.Windows;
using System.Windows.Controls;

static class Program
{
    /// <summary>Проверяет расчёт выплат, декораторы и действия в форме.</summary>
    [STAThread]
    static void Main()
    {
        TestEmployees();
        TestWindow();
        Console.WriteLine("Все проверки пройдены");
    }

    /// <summary>Прерывает проверку при нарушении ожидаемого условия.</summary>
    /// <param name="ok">Результат сравнения.</param>
    /// <param name="name">Название проверки.</param>
    static void Check(bool ok, string name)
    {
        if (!ok) throw new Exception(name);
        Console.WriteLine("OK  " + name);
    }

    /// <summary>Имитирует ввод и смену сотрудника в окне WPF.</summary>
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
        Control<CheckBox>("EnglishBox").IsChecked = true;
        Control<CheckBox>("DegreeBox").IsChecked = true;
        Control<TextBox>("Year").Text = "9999";
        Click("SaveButton");
        Check(!((StaffCard)staff.SelectedItem).HasDegree, "Отказ при будущем годе защиты");
        Control<TextBox>("Year").Text = "2022";
        Click("SaveButton");
        bank.SelectedIndex = 1;
        var first = (StaffCard)staff.SelectedItem;
        Check(first.Payment == 98500m && first.HasEnglish && first.Year == 2022, "Сохранение карточки и смена банка");
        name.Text = "Иван";
        Click("AddButton");
        Check(bank.SelectedIndex == 0 && Control<TextBox>("Year").Text == "", "Независимая вторая карточка");
        staff.SelectedIndex = 0;
        Check(bank.SelectedIndex == 1 && Control<TextBlock>("Info").Text == first.GetInfo() &&
              Control<TextBox>("Year").Text == "2022", "Возврат к первому сотруднику");
        bank.SelectedIndex = 0;
        Check(first.Payment == 99000m, "Возврат к Сбербанку через форму");
        window.Close();
    }

    /// <summary>Проверяет сочетания квалификаций и замену банка во время работы.</summary>
    static void TestEmployees()
    {
        var card = new StaffCard("Анна", new Engineer(), 100000m);
        Check(card.GetInfo() == "Инженер", "Должность без дополнительных характеристик");

        card.HasEnglish = true;
        card.Certificate = "B1";
        card.CertificateDate = new DateTime(2024, 5, 12);
        string english = card.GetInfo();
        Check(english.Contains("Intermediate") && english.Contains("B1 от 12.05.2024"), "Сертификат");

        card.HasDegree = true;
        card.Field = "Физика";
        card.Topic = "Оптика";
        card.Year = 2023;
        string both = card.GetInfo();
        Check(both.StartsWith(english) && both.Contains("Физика, «Оптика», 2023 г.") &&
              both == card.GetInfo(), "Два декоратора без повторов");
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
