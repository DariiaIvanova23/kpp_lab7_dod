using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace kpp7_dod
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        public static string newline = "\r\n";
        public static string sumText = "";
        public static string PlanText = "";
        public static int j = 1;

        public class Flower
        {
            protected string name;
            protected string color;
            protected double height;

            public Flower(string name, string color, double height)
            {
                this.name = name;
                this.color = color;
                this.height = height;

                Form1.sumText = Form1.sumText + Convert.ToString(Form1.j)
                    + ". Виконано конструктор Flower: " + name
                    + Form1.newline;
                Form1.j++;
            }

            public virtual void DisplayInfo()
            {
                Form1.sumText = Form1.sumText + Convert.ToString(Form1.j)
                    + ". Квітка: " + name + ", Колір: " + color + ", Висота: " + height + " см"
                    + Form1.newline;
                Form1.j++;
            }

            public virtual void Bloom()
            {
                Form1.sumText = Form1.sumText + Convert.ToString(Form1.j)
                    + ". " + name + " розквітає!"
                    + Form1.newline;
                Form1.j++;
            }

            public virtual double CalculateWater(double temperature)
            {
                double water = temperature * 0.1;
                Form1.sumText = Form1.sumText + Convert.ToString(Form1.j)
                    + ". " + name + " потребує " + water.ToString("F2") + " л води при температурі " + temperature + "°C"
                    + Form1.newline;
                Form1.j++;
                return water;
            }
        }

        public class Rose : Flower
        {
            private int thornCount;
            private string fragrance;

            public Rose(string name, string color, double height, int thornCount, string fragrance)
                : base(name, color, height)
            {
                this.thornCount = thornCount;
                this.fragrance = fragrance;

                Form1.sumText = Form1.sumText + Convert.ToString(Form1.j)
                    + ". Виконано конструктор Rose: " + name
                    + Form1.newline;
                Form1.j++;
            }

            public override void DisplayInfo()
            {
                Form1.sumText = Form1.sumText + Convert.ToString(Form1.j)
                    + ". Троянда: " + name + ", Колір: " + color + ", Висота: " + height + " см, "
                    + "Шипів: " + thornCount + ", Аромат: " + fragrance
                    + Form1.newline;
                Form1.j++;
            }

            public void ProduceRoseOil()
            {
                Form1.sumText = Form1.sumText + Convert.ToString(Form1.j)
                    + ". " + name + " виробляє трояндову олію"
                    + Form1.newline;
                Form1.j++;
            }
        }

        public class HybridRose : Rose
        {
            private string hybridType;
            private int bloomCount;

            public HybridRose(string name, string color, double height, int thornCount,
                            string fragrance, string hybridType, int bloomCount)
                : base(name, color, height, thornCount, fragrance)
            {
                this.hybridType = hybridType;
                this.bloomCount = bloomCount;

                Form1.sumText = Form1.sumText + Convert.ToString(Form1.j)
                    + ". Виконано конструктор HybridRose: " + name
                    + Form1.newline;
                Form1.j++;
            }

            public override void DisplayInfo()
            {
                Form1.sumText = Form1.sumText + Convert.ToString(Form1.j)
                    + ". Гібридна троянда: " + name + ", Колір: " + color + ", Висота: " + height + " см, "
                    + "Тип гібриду: " + hybridType + ", Квіток: " + bloomCount
                    + Form1.newline;
                Form1.j++;
            }

            public override void Bloom()
            {
                Form1.sumText = Form1.sumText + Convert.ToString(Form1.j)
                    + ". " + name + " розквітає пишними гібридними квітами!"
                    + Form1.newline;
                Form1.j++;
            }

            public void CreateNewHybrid()
            {
                Form1.sumText = Form1.sumText + Convert.ToString(Form1.j)
                    + ". Створено новий гібрид з " + name
                    + Form1.newline;
                Form1.j++;
            }
        }

        public class Sunflower : Flower
        {
            private double headDiameter;
            private bool followsSun;

            public Sunflower(string name, string color, double height, double headDiameter, bool followsSun)
                : base(name, color, height)
            {
                this.headDiameter = headDiameter;
                this.followsSun = followsSun;

                Form1.sumText = Form1.sumText + Convert.ToString(Form1.j)
                    + ". Виконано конструктор Sunflower: " + name
                    + Form1.newline;
                Form1.j++;
            }

            public override void DisplayInfo()
            {
                string sunBehavior = followsSun ? "слідкує за сонцем" : "не слідкує за сонцем";
                Form1.sumText = Form1.sumText + Convert.ToString(Form1.j)
                    + ". Соняшник: " + name + ", Колір: " + color + ", Висота: " + height + " см, "
                    + "Діаметр голови: " + headDiameter + " см, " + sunBehavior
                    + Form1.newline;
                Form1.j++;
            }

            public void ProduceSeeds()
            {
                Form1.sumText = Form1.sumText + Convert.ToString(Form1.j)
                    + ". " + name + " виробляє насіння"
                    + Form1.newline;
                Form1.j++;
            }

            public override double CalculateWater(double temperature)
            {
                double water = base.CalculateWater(temperature) * 1.5;
                Form1.sumText = Form1.sumText + Convert.ToString(Form1.j)
                    + ". Соняшник потребує більше води: " + water.ToString("F2") + " л"
                    + Form1.newline;
                Form1.j++;
                return water;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            PlanText = "План демонстрації квітів:" + newline;
            sumText = "Початок роботи" + newline;
            int i = 1;
            j = 1;

            // План
            PlanText = PlanText + Convert.ToString(i) + ". Створити базову квітку" + newline; i++;
            PlanText = PlanText + Convert.ToString(i) + ". Створити троянду" + newline; i++;
            PlanText = PlanText + Convert.ToString(i) + ". Створити гібридну троянду" + newline; i++;
            PlanText = PlanText + Convert.ToString(i) + ". Створити соняшник" + newline; i++;
            PlanText = PlanText + Convert.ToString(i) + ". Продемонструвати методи квітів" + newline; i++;
            PlanText = PlanText + Convert.ToString(i) + ". Продемонструвати поліморфізм" + newline; i++;

            // Виконання
            Flower basicFlower = new Flower("Ромашка", "Білий", 30);
            Rose redRose = new Rose("Червона троянда", "Червоний", 80, 15, "Сильний");
            HybridRose hybridRose = new HybridRose("Ексклюзивна троянда", "Рожевий", 120, 20, "Ніжний", "Чайно-гібридна", 8);
            Sunflower giantSunflower = new Sunflower("Гігантський соняшник", "Жовтий", 250, 35, true);

            // Виклик методів
            basicFlower.DisplayInfo();
            basicFlower.Bloom();
            basicFlower.CalculateWater(25);

            redRose.DisplayInfo();
            redRose.ProduceRoseOil();

            hybridRose.DisplayInfo();
            hybridRose.Bloom();
            hybridRose.CreateNewHybrid();

            giantSunflower.DisplayInfo();
            giantSunflower.ProduceSeeds();
            giantSunflower.CalculateWater(30);

            Form1.sumText = Form1.sumText + Convert.ToString(Form1.j)
                + " поліморфізм:"
                + Form1.newline;
            Form1.j++;

            Flower[] flowers = { basicFlower, redRose, hybridRose, giantSunflower };
            foreach (Flower flower in flowers)
            {
                flower.Bloom(); // Кожна квітка розквітає по-своєму (поліморфізм)
            }

            label1.Text = PlanText;
            label2.Text = sumText;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}