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
                        ShowWorkloadTable();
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
        static void ShowWorkloadTable()
        {
            Console.Write("Введіть кількість рядків (наприклад, днів): ");
            if (!int.TryParse(Console.ReadLine(), out int rows) || rows <= 0)
            {
                Console.WriteLine("Помилка: кількість рядків має бути додатним цілим числом.");
                return;
            }

            Console.Write("Введіть кількість стовпців (наприклад, змін/лікарів): ");
            if (!int.TryParse(Console.ReadLine(), out int cols) || cols <= 0)
            {
                Console.WriteLine("Помилка: кількість стовпців має бути додатним цілим числом.");
                return;
            }

            const int colWidth = 10;
            const int firstColWidth = 12;
            int[] colSums = new int[cols];
            int totalSum = 0;

            Console.WriteLine("=== Таблиця навантаження (пропущені талони) ===");
            Console.Write($"{"Рядок\\Стовп",-firstColWidth}");
            for (int c = 1; c <= cols; c++)
            {
                Console.Write($"{$"Стовп {c}",colWidth}");
            }
            Console.WriteLine($"{"Разом",colWidth}");
            Console.WriteLine(new string('-', firstColWidth + (cols + 1) * colWidth));

            for (int r = 1; r <= rows; r++)
            {
                int rowSum = 0;
                Console.Write($"{$"Рядок {r}",-firstColWidth}");

                for (int c = 1; c <= cols; c++)
                {
                    int value = (r + c) % 5;
                    rowSum += value;
                    colSums[c - 1] += value;
                    Console.Write($"{value,colWidth}");
                }

                totalSum += rowSum;
                Console.WriteLine($"{rowSum,colWidth}");
            }

            Console.WriteLine(new string('-', firstColWidth + (cols + 1) * colWidth));
            Console.Write($"{"Разом",-firstColWidth}");
            for (int c = 0; c < cols; c++)
            {
                Console.Write($"{colSums[c],colWidth}");
            }
            Console.WriteLine($"{totalSum,colWidth}");
        }
        static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                if (!int.TryParse(input, out int value))
                {
                    Console.WriteLine("Помилка: введіть ціле число.");
                    continue;
                }

                if (value < min || value > max)
                {
                    Console.WriteLine($"Помилка: число має бути в межах від {min} до {max}.");
                    continue;
                }

                return value;
            }
        }

        static double ReadDouble(string prompt, double min, double max)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                if (!double.TryParse(input, out double value))
                {
                    Console.WriteLine("Помилка: введіть коректне дробове число.");
                    continue;
                }

                if (value < min || value > max)
                {
                    Console.WriteLine($"Помилка: число має бути в межах від {min} до {max}.");
                    continue;
                }

                return value;
            }
        }

        static double CalculateCost(double hours, double ratePerHour, double baseFee)
        {
            return baseFee + hours * ratePerHour;
        }
    }

}