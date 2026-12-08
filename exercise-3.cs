using System;
using System.Windows.Forms;

class Program
{
    static (string Name, string Status)[] clients =
    {
        ("Олена", "Активний"), ("Ігор", "Неактивний"), ("Марія", "Активний")
    };

    static ListBox listBox = new ListBox { Top = 40, Left = 10, Width = 250, Height = 150 };
    static ComboBox comboBox = new ComboBox { Top = 10, Left = 10, Width = 250 };
    static Label label = new Label { Top = 200, Left = 10, Width = 250 };

    [STAThread]
    static void Main()
    {
        Form form = new Form { Text = "Клієнти та статуси", Width = 300, Height = 280 };

        comboBox.Items.Add("Усі");
        comboBox.Items.Add("Активний");
        comboBox.Items.Add("Неактивний");
        comboBox.SelectedIndexChanged += (s, e) => ShowClients();

        form.Controls.Add(comboBox);
        form.Controls.Add(listBox);
        form.Controls.Add(label);

        comboBox.SelectedIndex = 0; // при запуску показує всіх

        Application.Run(form);
    }

    static void ShowClients()
    {
        listBox.Items.Clear(); // очищаємо старі рядки
        string status = comboBox.SelectedItem.ToString();

        foreach (var c in clients)
        {
            if (status == "Усі" || c.Status == status)
                listBox.Items.Add(c.Name + " - " + c.Status);
        }

        label.Text = "Кількість: " + listBox.Items.Count; // оновлюємо кількість
    }
}using System;
using System.Windows.Forms;

class Program
{
    static (string Name, string Status)[] clients =
    {
        ("Олена", "Активний"), ("Ігор", "Неактивний"), ("Марія", "Активний")
    };

    static ListBox listBox = new ListBox { Top = 40, Left = 10, Width = 250, Height = 150 };
    static ComboBox comboBox = new ComboBox { Top = 10, Left = 10, Width = 250 };
    static Label label = new Label { Top = 200, Left = 10, Width = 250 };

    [STAThread]
    static void Main()
    {
        Form form = new Form { Text = "Клієнти та статуси", Width = 300, Height = 280 };

        comboBox.Items.Add("Усі");
        comboBox.Items.Add("Активний");
        comboBox.Items.Add("Неактивний");
        comboBox.SelectedIndexChanged += (s, e) => ShowClients();

        form.Controls.Add(comboBox);
        form.Controls.Add(listBox);
        form.Controls.Add(label);

        comboBox.SelectedIndex = 0; // при запуску показує всіх

        Application.Run(form);
    }

    static void ShowClients()
    {
        listBox.Items.Clear(); // очищаємо старі рядки
        string status = comboBox.SelectedItem.ToString();

        foreach (var c in clients)
        {
            if (status == "Усі" || c.Status == status)
                listBox.Items.Add(c.Name + " - " + c.Status);
        }

        label.Text = "Кількість: " + listBox.Items.Count; // оновлюємо кількість
    }
}