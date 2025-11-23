using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lab_9
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // --- КЛАС 1: Об'єкт, що зберігається ---
        public class Planet
        {
            public string Name { get; set; }        // Назва планети
            public int Position { get; set; }       // Порядковий номер від Сонця
            public double Diameter { get; set; }    // Діаметр у км

            public Planet(string name, int position, double diameter)
            {
                Name = name;
                Position = position;
                Diameter = diameter;
            }

            public override string ToString()
            {
                return $"Планета: {Name}, Позиція: {Position}, Діаметр: {Diameter:N0} км.";
            }
        }

        // --- КЛАС 2: Контейнер з індексаторами ---
        public class PlanetCollection
        {
            // Приватна колекція, доступ до якої здійснюється через індексатори
            private List<Planet> planets = new List<Planet>();

            // Властивість для отримання кількості елементів
            public int Count
            {
                get { return planets.Count; }
            }

            // Допоміжний метод для додавання планет
            public void AddPlanet(Planet p)
            {
                planets.Add(p);
            }

            // 1. Індексатор за цілочисельним індексом (дозволяє доступ як до масиву)
            public Planet this[int index]
            {
                get // Читання
                {
                    // Валідація індексу
                    if (index >= 0 && index < planets.Count)
                    {
                        return planets[index];
                    }
                    else
                    {
                        // Викидаємо виняток для індикації помилки
                        throw new IndexOutOfRangeException($"Індекс {index} виходить за межі колекції (0 до {planets.Count - 1}).");
                    }
                }
                set // Запис/Заміна
                {
                    // Валідація індексу
                    if (index >= 0 && index < planets.Count)
                    {
                        planets[index] = value; // Замінюємо існуючий елемент
                    }
                    else if (index == planets.Count)
                    {
                        planets.Add(value); // Додаємо новий елемент, якщо індекс вказує на кінець колекції
                    }
                    else
                    {
                        throw new IndexOutOfRangeException($"Неможливо замінити або додати елемент за індексом {index}.");
                    }
                }
            }

            // 2. Індексатор за рядковим індексом (пошук за назвою)
            public Planet this[string name]
            {
                get // Читання
                {
                    // Пошук планети у колекції за назвою (без урахування регістру)
                    foreach (Planet p in planets)
                    {
                        if (p.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
                        {
                            return p;
                        }
                    }
                    return null; // Якщо планету не знайдено
                }
            }
        }

        // --- Демонстрація використання індексаторів ---
        private void button1_Click(object sender, EventArgs e)
        {
            // Створення колекції
            PlanetCollection solarSystem = new PlanetCollection();
            string output1 = "--- Демонстрація індексатора за ЦІЛОЧИСЕЛЬНИМ індексом ---\n";
            string output2 = "--- Демонстрація індексатора за РЯДКОВИМ індексом ---\n";

            // Додавання елементів
            solarSystem.AddPlanet(new Planet("Меркурій", 1, 4879)); // Індекс 0
            solarSystem.AddPlanet(new Planet("Венера", 2, 12104));  // Індекс 1
            solarSystem.AddPlanet(new Planet("Земля", 3, 12742));   // Індекс 2
            solarSystem.AddPlanet(new Planet("Марс", 4, 6779));     // Індекс 3

            output1 += $"Початкова кількість планет: {solarSystem.Count}\n\n";

            // 1. Читання за цілочисельним індексом (GET)
            output1 += $"1. Читання solarSystem[2] (Земля):\n{solarSystem[2].ToString()}\n";

            // 2. Заміна за цілочисельним індексом (SET)
            output1 += "\n2. Заміна solarSystem[0] (Меркурій -> Плутон) через SET індексатора:\n";
            solarSystem[0] = new Planet("Плутон", 9, 2377);
            output1 += $"Новий елемент [0]: {solarSystem[0].ToString()}\n";

            // 3. Додавання елемента через SET індексатора (solarSystem.Count = 4, тому [4] додає)
            output1 += "\n3. Додавання Нептуна через SET індексатора [4]:\n";
            solarSystem[solarSystem.Count] = new Planet("Нептун", 8, 49244);
            output1 += $"Новий елемент [4]: {solarSystem[4].ToString()}\n";
            output1 += $"Кількість після додавання: {solarSystem.Count}\n";


            // --- Демонстрація рядкового індексатора ---

            // 4. Пошук за назвою (GET string)
            output2 += "\n4. Пошук за назвою 'Венера':\n";
            Planet venus = solarSystem["Венера"];
            if (venus != null) output2 += venus.ToString() + "\n";

            // 5. Пошук зміненого елемента
            output2 += "\n5. Пошук за назвою 'Плутон' (змінений елемент):\n";
            Planet pluto = solarSystem["Плутон"];
            if (pluto != null) output2 += pluto.ToString() + "\n";

            // 6. Пошук неіснуючої планети
            output2 += "\n6. Пошук 'Юпітер' (поверне null):\n";
            Planet jupiter = solarSystem["Юпітер"];
            if (jupiter == null) output2 += "Планету Юпітер не знайдено в колекції (повернуто null).";

            // Виведення результатів
            label1.Text = output1;
            label2.Text = output2;
        }

        // Залишені порожні методи для сумісності з вашим шаблоном
        private void label1_Click(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void Form1_Load(object sender, EventArgs e) { }
    }
}