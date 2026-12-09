using System;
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
            Console.WriteLine("1 - Музичні інструменти");
            Console.WriteLine("2 - Course і OnlineCourse");
            Console.WriteLine("0 - Вихід");
            int choice = ConsoleInput.ReadInt("Ваш вибір: ");

            switch (choice)
            {
                case 1: Task1(); break;
                case 2: Task2(); break;
                case 0: return;
                default: Console.WriteLine("Невірний вибір."); break;
            }
        }
    }

    private static void Task1()
    {
        MusicalInstrument[] instruments =
        {
            new Violin("Скрипка", "4 струни, настройка соль-ре-ля-мі, смичок"),
            new Trombone("Тромбон", "висувна куліса, 7 позицій, строй in B"),
            new Ukulele("Укулеле", "4 нейлонові струни, настройка соль-до-мі-ля"),
            new Cello("Віолончель", "4 струни, настройка до-соль-ре-ля, звучить на октаву нижче альта")
        };

        while (true)
        {
            Console.WriteLine();
            for (int i = 0; i < instruments.Length; i++)
            {
                Console.WriteLine($"{i + 1} - {instruments[i].Name}");
            }
            Console.WriteLine($"{instruments.Length + 1} - усі інструменти");
            Console.WriteLine("0 - назад");

            int choice = ConsoleInput.ReadInt("Ваш вибір: ", 0, instruments.Length + 1);
            if (choice == 0) return;

            if (choice == instruments.Length + 1)
            {
                foreach (MusicalInstrument instrument in instruments)
                {
                    Describe(instrument);
                }
            }
            else
            {
                Describe(instruments[choice - 1]);
            }
        }
    }

    private static void Describe(MusicalInstrument instrument)
    {
        Console.WriteLine();
        instrument.Show();
        instrument.Desc();
        instrument.Sound();
        instrument.History();
    }

    private static void Task2()
    {
        Course course = new Course(
            ConsoleInput.ReadNonEmpty("Назва курсу: "),
            ConsoleInput.ReadInt("Тривалість (годин): ", 1, 10000));

        OnlineCourse online = new OnlineCourse(
            ConsoleInput.ReadNonEmpty("Назва онлайн-курсу: "),
            ConsoleInput.ReadInt("Тривалість (годин): ", 1, 10000),
            ConsoleInput.ReadNonEmpty("Платформа: "));

        Console.WriteLine();
        Console.WriteLine(course);
        Console.WriteLine(online);
    }
}
