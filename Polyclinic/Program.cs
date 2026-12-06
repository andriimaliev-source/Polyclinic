using System;
using System.Text;

namespace Polyclinic
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            bool running = true;
            while (running)
            {
                Console.WriteLine("=== Поліклініка ===");
                Console.WriteLine("1 - довідка");
                Console.WriteLine("2 - табулювання вартості прийому");
                Console.WriteLine("3 - таблиця навантаження по днях");
                Console.WriteLine("0 - вихід");
                Console.Write("Ваш вибір: ");

                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        ShowAbout();
                        Pause();
                        break;
                    case "2":
                        ShowCostTable();
                        Pause();
                        break;
                    case "3":
                        Console.WriteLine("Поки не зроблено");
                        Pause();
                        break;
                    case "0":
                        running = false;
                        Console.WriteLine("До побачення.");
                        break;
                    default:
                        Console.WriteLine("Немає такого пункту. Спробуйте ще раз.");
                        Pause();
                        break;
                }
            }
        }

        static void Pause()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу...");
            Console.ReadKey(true);
            Console.Clear();
        }
        static void ShowAbout()
        {
            Console.WriteLine("=== Довідка: Поліклініка (Варіант 18) ===");
            Console.WriteLine("Головна сутність: Талон до лікаря");
            Console.WriteLine("Довідник: Спеціальність лікаря (також у проєкті є сутність Користувач)");
            Console.WriteLine("Підсумкова величина: кількість пропущених талонів по кожному лікарю");
            Console.WriteLine("\nПоля сутності «Талон до лікаря» та їхні типи:");
            Console.WriteLine(" - номер талона : string");
            Console.WriteLine(" - прізвище пацієнта : string");
            Console.WriteLine(" - код спеціальності лікаря (з довідника) : int");
            Console.WriteLine(" - кабінет : string");
            Console.WriteLine(" - дата : DateTime");
            Console.WriteLine(" - час : string");
            Console.WriteLine(" - чи прийшов пацієнт : bool");
        }

        static void ShowCostTable()
        {
            double fromHours = 0.5;
            double stepHours = 0.5;
            int rowsCount = 8; 
            double baseFee = 150.0;
            double ratePerHour = 300.0;

            Console.WriteLine("=== Табулювання вартості прийому ===");
            Console.WriteLine($"{"Тривалість (год)",18} | {"Вартість (грн)",16}");
            Console.WriteLine(new string('-', 37));

            for (int i = 0; i < rowsCount; i++)
            {
                double hours = fromHours + i * stepHours;
                double cost = baseFee + hours * ratePerHour;
                Console.WriteLine($"{hours,18:F2} | {cost,16:F2}");
            }
        }
    }

}