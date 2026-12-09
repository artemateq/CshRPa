using System;
using System.Collections.Generic;
using System.Text;

internal static class Program
{
    private static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("1 - Human, Builder, Sailor, Pilot");
            Console.WriteLine("2 - Passport, ForeignPassport");
            Console.WriteLine("3 - Тварини");
            Console.WriteLine("4 - Геометричні фігури");
            Console.WriteLine("0 - Вихід");
            int choice = ConsoleInput.ReadInt("Ваш вибір: ");

            switch (choice)
            {
                case 1: Task1(); break;
                case 2: Task2(); break;
                case 3: Task3(); break;
                case 4: Task4(); break;
                case 0: return;
                default: Console.WriteLine("Невірний вибір."); break;
            }
        }
    }

    private static void Task1()
    {
        List<Human> people = new List<Human>();

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("1 - додати будівельника");
            Console.WriteLine("2 - додати моряка");
            Console.WriteLine("3 - додати льотчика");
            Console.WriteLine("4 - показати всіх і викликати DoWork()");
            Console.WriteLine("0 - назад");
            int action = ConsoleInput.ReadInt("Ваш вибір: ");

            if (action == 0) return;

            if (action >= 1 && action <= 3)
            {
                string name = ConsoleInput.ReadNonEmpty("Ім'я: ");
                int age = ConsoleInput.ReadInt("Вік: ", 16, 100);

                if (action == 1)
                    people.Add(new Builder(name, age, ConsoleInput.ReadNonEmpty("Посада: ")));
                else if (action == 2)
                    people.Add(new Sailor(name, age, ConsoleInput.ReadNonEmpty("Звання: ")));
                else
                    people.Add(new Pilot(name, age, ConsoleInput.ReadInt("Кількість рейсів: ", 0, 1000000)));
            }
            else if (action == 4)
            {
                if (people.Count == 0)
                {
                    Console.WriteLine("Список порожній.");
                    continue;
                }

                foreach (Human human in people)
                {
                    Console.WriteLine();
                    Console.WriteLine(human);
                    human.DoWork();
                }
            }
            else
            {
                Console.WriteLine("Невірний вибір.");
            }
        }
    }

    private static void Task2()
    {
        Passport passport = new Passport("Україна", "Шевченко", "Тарас", new DateTime(1990, 3, 9),
                                         "АА123456", new DateTime(2015, 5, 20), "Видавничий орган 1234");

        ForeignPassport foreign = new ForeignPassport("Україна", "Шевченко", "Тарас", new DateTime(1990, 3, 9),
                                                      "АА123456", new DateTime(2015, 5, 20), "Видавничий орган 1234",
                                                      "FC987654");
        foreign.AddVisa(new Visa("Польща", "Шенгенська", new DateTime(2024, 6, 1), new DateTime(2025, 6, 1)));
        foreign.AddVisa(new Visa("Велика Британія", "Туристична", new DateTime(2024, 9, 10), new DateTime(2026, 9, 10)));

        Console.WriteLine("=== Паспорт ===");
        Console.WriteLine(passport);
        Console.WriteLine();
        Console.WriteLine("=== Закордонний паспорт ===");
        Console.WriteLine(foreign);
    }

    private static void Task3()
    {
        Animal[] animals =
        {
            new Tiger("Шерхан", 7, 100),
            new Crocodile("Гена", 20, 4.5),
            new Kangaroo("Скіппі", 5, 7)
        };

        foreach (Animal animal in animals)
        {
            Console.WriteLine();
            Console.WriteLine(animal);
            animal.DoSound();

            Tiger tiger = animal as Tiger;
            if (tiger != null) tiger.Hunt();

            Crocodile crocodile = animal as Crocodile;
            if (crocodile != null) crocodile.Swim();

            Kangaroo kangaroo = animal as Kangaroo;
            if (kangaroo != null) kangaroo.Jump();
        }
    }

    private static void Task4()
    {
        CompositeShape composite = new CompositeShape();

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("1 - додати трикутник");
            Console.WriteLine("2 - додати прямокутник");
            Console.WriteLine("3 - додати паралелограм");
            Console.WriteLine("4 - додати трапецію");
            Console.WriteLine("5 - додати коло");
            Console.WriteLine("6 - додати еліпс");
            Console.WriteLine("7 - показати складову фігуру");
            Console.WriteLine("0 - назад");
            int action = ConsoleInput.ReadInt("Ваш вибір: ");

            if (action == 0) return;

            try
            {
                Shape shape = null;
                switch (action)
                {
                    case 1:
                        shape = new Triangle(
                            ConsoleInput.ReadDouble("Сторона a: "),
                            ConsoleInput.ReadDouble("Сторона b: "),
                            ConsoleInput.ReadDouble("Сторона c: "));
                        break;
                    case 2:
                        shape = new Rectangle(
                            ConsoleInput.ReadDouble("Ширина: "),
                            ConsoleInput.ReadDouble("Висота: "));
                        break;
                    case 3:
                        shape = new Parallelogram(
                            ConsoleInput.ReadDouble("Сторона a: "),
                            ConsoleInput.ReadDouble("Сторона b: "),
                            ConsoleInput.ReadDouble("Висота до сторони a: "));
                        break;
                    case 4:
                        shape = new Trapezoid(
                            ConsoleInput.ReadDouble("Основа a: "),
                            ConsoleInput.ReadDouble("Основа b: "),
                            ConsoleInput.ReadDouble("Бічна сторона c: "),
                            ConsoleInput.ReadDouble("Бічна сторона d: "));
                        break;
                    case 5:
                        shape = new Circle(ConsoleInput.ReadDouble("Радіус: "));
                        break;
                    case 6:
                        shape = new Ellipse(
                            ConsoleInput.ReadDouble("Велика піввісь: "),
                            ConsoleInput.ReadDouble("Мала піввісь: "));
                        break;
                    case 7:
                        if (composite.Count == 0)
                            Console.WriteLine("Складова фігура порожня.");
                        else
                            Console.WriteLine(composite);
                        break;
                    default:
                        Console.WriteLine("Невірний вибір.");
                        break;
                }

                if (shape != null)
                {
                    composite.Add(shape);
                    Console.WriteLine(shape);
                }
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Помилка: {ex.Message}");
            }
        }
    }
}
