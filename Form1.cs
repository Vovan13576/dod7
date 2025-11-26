using System;
using System.Windows.Forms;

namespace OOP_Demo_Custom
{
    public partial class Form1 : Form
    {
        public static string log = "";
        public static string plan = "";
        public static string nl = "\r\n";

        public Form1()
        {
            InitializeComponent();
        }
        private void buttonStop_Click(object sender, EventArgs e)
        {
            Close();
        }
        private void buttonStart_Click(object sender, EventArgs e)
        {
            log = "";
            plan = "План демонстрації ООП:" + nl;

            int k = 1;

            plan += $"{k++}. Створити масив тварин (успадкування)." + nl;
            plan += $"{k++}. Для кожного викликати метод Speak() (поліморфізм)." + nl;
            plan += $"{k++}. Викликати властивості Name, Age (інкапсуляція)." + nl;
            plan += $"{k++}. Використати різні конструктори." + nl;

            // --- ООП Демонстрація ---
            Animal[] animals =
            {
        new Dog("Барон", 3),
        new Cat("Мурчик", 2),
        new Bird("Ворона")
            };

            foreach (var a in animals)
            {
                log += $"Тварина: {a.Name}, Вік: {a.Age}{nl}";
                log += "Голос: " + a.Speak() + nl;
                log += "------------------------" + nl;
            }

            labelPlan.Text = plan;
            labelLog.Text = log;
        }

    }
}
