using System;
using System.Globalization;
using System.Text;

namespace Polyclinic
{
    internal class Program
    {
        const int Capacity = 100;

        static int[] ticketIds = new int[Capacity];
        static string[] ticketNumbers = new string[Capacity];
        static string[] patientLastNames = new string[Capacity];
        static int[] specialtyCodes = new int[Capacity];
        static string[] cabinets = new string[Capacity];
        static DateTime[] appointmentDates = new DateTime[Capacity];
        static string[] appointmentTimes = new string[Capacity];
        static bool[] patientArrived = new bool[Capacity];

        static int count = 0;
        static int nextId = 1;

        // Головний метод програми містить виклики методів
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            const int capacity = 100;
            double[] appointmentsCosts = new double[capacity];
            int count = 0;

            bool running = true;
            while (running)
            {
                ShowMenu();
                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1": ShowAbout(); Pause(); break;
                    case "2": RunCostTable(); Pause(); break;
                    case "3": RunWorkloadTable(); Pause(); break;
                    case "4": RunAddValue(appointmentsCosts, ref count); Pause(); break;
                    case "5": RunRemoveValue(appointmentsCosts, ref count); Pause(); break;
                    case "6": RunShowStatistics(appointmentsCosts, count); Pause(); break;
                    case "7": RunValueVsReferenceDemo(); Pause(); break;
                    case "8": AddAppointment(); Pause(); break;
                    case "9": PrintAppointmentsTable(); Pause(); break;
                    case "10": SeedSampleAppointments(); Pause(); break;
                    case "0": running = false; Console.WriteLine("До побачення."); break;
                    default: Console.WriteLine("Немає такого пункту. Спробуйте ще раз."); Pause(); break;
                }
            }
        }

        // Виведення пунктів головного меню на екран
        static void ShowMenu()
        {
            Console.WriteLine("=== Поліклініка ===");
            Console.WriteLine("1 - довідка");
            Console.WriteLine("2 - табулювання вартості прийому");
            Console.WriteLine("3 - таблиця навантаження по днях");
            Console.WriteLine("4 - додати значення");
            Console.WriteLine("5 - видалити за номером");
            Console.WriteLine("6 - показати статистику");
            Console.WriteLine("7 - дослід значимого та посилального типів");
            Console.WriteLine("8 - додати запис");
            Console.WriteLine("9 - показати всі записи");
            Console.WriteLine("10 - заповнити тестовими записами");
            Console.WriteLine("0 - вихід");
            Console.Write("Ваш вибір: ");
        }

        // Пауза та очищення екрана консолі перед поверненням до меню
        static void Pause()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу...");
            Console.ReadKey(true);
            Console.Clear();
        }

        // Виведення довідкової інформації про варіант 18 («Поліклініка»)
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

        // Безпечне зчитування цілого числа в заданому діапазоні [min; max]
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

        // Безпечне зчитування дробового числа в заданому діапазоні [min; max]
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

        // Чистий розрахунковий метод обчислення вартості прийому
        static double CalculateCost(double hours, double ratePerHour, double baseFee)
        {
            return baseFee + hours * ratePerHour;
        }

        // Виведення таблиці табулювання вартості прийому
        static void PrintCostTable(double from, double to, double step)
        {
            const double baseFee = 150.0;
            const double ratePerHour = 300.0;

            Console.WriteLine("=== Табулювання вартості прийому ===");
            Console.WriteLine($"{"Тривалість (год)",18} | {"Вартість (грн)",16}");
            Console.WriteLine(new string('-', 37));

            for (double hours = from; hours <= to + 1e-9; hours += step)
            {
                double cost = CalculateCost(hours, ratePerHour, baseFee);
                Console.WriteLine($"{hours,18:F2} | {cost,16:F2}");
            }
        }

        // Зчитування параметрів та запуск табулювання вартості прийому
        static void RunCostTable()
        {
            double from = ReadDouble("Введіть початок тривалості (год, 0..24): ", 0.0, 24.0);
            double to = ReadDouble("Введіть кінець тривалості (год, 0..24): ", from, 24.0);
            double step = ReadDouble("Введіть крок (год, 0.05..10): ", 0.05, 10.0);
            Console.WriteLine();
            PrintCostTable(from, to, step);
        }

        // Виведення двовимірної таблиці навантаження (пропущені талони) з підсумками
        static void PrintWorkloadTable(int rows, int cols)
        {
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

        // Зчитування розмірів та запуск виведення таблиці навантаження
        static void RunWorkloadTable()
        {
            int rows = ReadInt("Введіть кількість рядків (1..31): ", 1, 31);
            int cols = ReadInt("Введіть кількість стовпців (1..20): ", 1, 20);
            Console.WriteLine();
            PrintWorkloadTable(rows, cols);
        }

        // Додавання нового значення в масив із передаванням лічильника через ref
        static void AddValue(double[] values, ref int count, double newValue)
        {
            if (count >= values.Length)
            {
                Console.WriteLine("Помилка: масив заповнений, місця більше немає.");
                return;
            }

            values[count] = newValue;
            count++;
        }

        // Виведення заповненої частини масиву до count у вигляді таблиці з номерами
        static void PrintValuesTable(double[] values, int count)
        {
            if (count <= 0)
            {
                Console.WriteLine("Масив порожній.");
                return;
            }

            Console.WriteLine($"{"№",4} | {"Значення",14}");
            Console.WriteLine(new string('-', 21));
            for (int i = 0; i < count; i++)
            {
                Console.WriteLine($"{i + 1,4} | {values[i],14:F2}");
            }
        }

        // Пошук найбільшого значення та його номера з поверненням двох результатів через out
        static void FindMaxValue(double[] values, int count, out double maxValue, out int maxNumber)
        {
            if (count <= 0)
            {
                maxValue = 0.0;
                maxNumber = 0;
                return;
            }

            maxValue = values[0];
            maxNumber = 1;
            for (int i = 1; i < count; i++)
            {
                if (values[i] > maxValue)
                {
                    maxValue = values[i];
                    maxNumber = i + 1;
                }
            }
        }

        // Видалення елемента за номером (1..count) зі зсувом решти елементів вліво та зменшенням count через ref
        static void RemoveAt(double[] values, ref int count, int number)
        {
            if (number < 1 || number > count)
            {
                Console.WriteLine("Помилка: неправильний номер елемента. Змін не внесено.");
                return;
            }

            int index = number - 1;
            for (int i = index; i < count - 1; i++)
            {
                values[i] = values[i + 1];
            }

            count--;
            values[count] = 0.0;
        }

        // додати значення
        static void RunAddValue(double[] values, ref int count)
        {
            double val = ReadDouble("Введіть вартість прийому (грн, 0..100000): ", 0.0, 100000.0);
            AddValue(values, ref count, val);
            Console.WriteLine($"Лічильник у Main після додавання: {count}");
            PrintValuesTable(values, count);
        }

        // видалити за номером
        static void RunRemoveValue(double[] values, ref int count)
        {
            if (count == 0)
            {
                Console.WriteLine("Масив порожній — видаляти нічого.");
                return;
            }

            PrintValuesTable(values, count);
            int delNum = ReadInt($"Введіть номер елемента для видалення (1..{count}): ", 1, count);
            RemoveAt(values, ref count, delNum);
            PrintValuesTable(values, count);
        }

        // статистика
        static void RunShowStatistics(double[] values, int count)
        {
            PrintValuesTable(values, count);
            Console.WriteLine();
            if (count == 0)
            {
                Console.WriteLine("Статистика недоступна: масив порожній.");
                return;
            }

            FindMaxValue(values, count, out double maxVal, out int maxNum);
            Console.WriteLine($"Кількість елементів: {count}");
            Console.WriteLine($"Найбільше значення: {maxVal:F2} (номер {maxNum})");
        }

        // Спроба змінити параметр значимого типу int без ref
        static void TryChangeInt(int number)
        {
            number += 100;
        }

        // Зміна елемента масиву посилального типу
        static void ChangeFirstArrayElement(double[] values, int count, double newFirst)
        {
            if (count > 0)
            {
                values[0] = newFirst;
            }
        }

        // Демонстрація різниці між передаванням значимого типу int і посилального типу double[]
        static void RunValueVsReferenceDemo()
        {
            int sampleInt = 25;
            double[] sampleArr = { 120.0, 240.0, 360.0 };

            Console.WriteLine("=== Дослід: значимий тип (int без ref) vs елемент масиву ===");
            Console.WriteLine($"До виклику: sampleInt = {sampleInt}, sampleArr[0] = {sampleArr[0]:F2}");

            TryChangeInt(sampleInt);
            ChangeFirstArrayElement(sampleArr, sampleArr.Length, 999.0);

            Console.WriteLine($"Після виклику: sampleInt = {sampleInt}, sampleArr[0] = {sampleArr[0]:F2}");
            Console.WriteLine("Пояснення: int передається копією (зміна всередині методу не виходить назовні), а масив передається посиланням (зміна елемента зберігається).");
        }
        // Зчитування непорожнього рядка з видаленням зайвих пробілів по краях
        static string ReadNonEmptyText(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(input))
                {
                    return input.Trim();
                }
                Console.WriteLine("Помилка: рядок не може бути порожнім.");
            }
        }

        // Зчитування та перевірка дати за заданими форматами з використанням інваріантної культури
        static DateTime ReadDate(string prompt)
        {
            string[] formats = { "dd.MM.yyyy", "d.M.yyyy", "yyyy-MM-dd" };
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(input) &&
                    DateTime.TryParseExact(input.Trim(), formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsed))
                {
                    return parsed.Date;
                }
                Console.WriteLine("Помилка: введіть коректну дату у форматі дд.мм.рррр.");
            }
        }

        // Зчитування та перевірка часу прийому у форматі ГГ:ХХ
        static string ReadTimeSlot(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(input) &&
                    DateTime.TryParseExact(input.Trim(), "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime t))
                {
                    return t.ToString("HH:mm");
                }
                Console.WriteLine("Помилка: введіть час у форматі ГГ:ХХ (наприклад, 09:30).");
            }
        }

        // Зчитування булевої відповіді «так/ні» з приведенням до нижнього регістру
        static bool ReadYesNo(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (input != null)
                {
                    string norm = input.Trim().ToLowerInvariant();
                    if (norm == "так" || norm == "т" || norm == "yes" || norm == "y") return true;
                    if (norm == "ні" || norm == "н" || norm == "no" || norm == "n") return false;
                }
                Console.WriteLine("Помилка: введіть «так» або «ні».");
            }
        }

        // Підрахунок кількості пропущених талонів (arrivedFlags[i] == false) без виведення в консоль
        static int CountMissedAppointments(bool[] arrivedFlags, int currentCount)
        {
            int missed = 0;
            for (int i = 0; i < currentCount; i++)
            {
                if (!arrivedFlags[i]) missed++;
            }
            return missed;
        }

        // Додавання нового талона до лікаря в паралельні масиви з перевіркою місткості сховища
        static void AddAppointment()
        {
            if (count == Capacity)
            {
                Console.WriteLine("Сховище заповнене.");
                return;
            }

            // Спочатку збираємо всі значення в локальні змінні з перевіркою
            string number = ReadNonEmptyText("Номер талона: ");
            string lastName = ReadNonEmptyText("Прізвище пацієнта: ");
            int specialtyCode = ReadInt("Код спеціальності лікаря (1..50): ", 1, 50);
            string cabinet = ReadNonEmptyText("Кабінет: ");
            DateTime date = ReadDate("Дата прийому (дд.мм.рррр): ");
            string time = ReadTimeSlot("Час прийому (ГГ:ХХ): ");
            bool arrived = ReadYesNo("Чи прийшов пацієнт (так/ні): ");

            // Записуємо дані в усі паралельні масиви під спільним індексом count
            ticketIds[count] = nextId;
            ticketNumbers[count] = number;
            patientLastNames[count] = lastName;
            specialtyCodes[count] = specialtyCode;
            cabinets[count] = cabinet;
            appointmentDates[count] = date;
            appointmentTimes[count] = time;
            patientArrived[count] = arrived;

            count++;
            nextId++;

            Console.WriteLine($"Додано талон №{ticketIds[count - 1]} ({ticketNumbers[count - 1]}).");
        }

        // Виведення всіх записів про талони таблицею та підсумкової кількості пропущених талонів
        static void PrintAppointmentsTable()
        {
            if (count == 0)
            {
                Console.WriteLine("Записів поки немає.");
                return;
            }

            Console.WriteLine($"{"ID",4} {"Талон",-10} {"Прізвище",-18} {"Спец.",6} {"Каб.",7} {"Дата",10} {"Час",5} {"Прийшов",8}");
            Console.WriteLine(new string('-', 76));

            for (int i = 0; i < count; i++)
            {
                string arrivedText = patientArrived[i] ? "так" : "ні";
                Console.WriteLine(
                    $"{ticketIds[i],4} " +
                    $"{ticketNumbers[i],-10} " +
                    $"{patientLastNames[i],-18} " +
                    $"{specialtyCodes[i],6} " +
                    $"{cabinets[i],7} " +
                    $"{appointmentDates[i].ToString("dd.MM.yyyy"),10} " +
                    $"{appointmentTimes[i],5} " +
                    $"{arrivedText,8}");
            }

            int missedCount = CountMissedAppointments(patientArrived, count);
            Console.WriteLine($"\nЗаписів: {count}.");
            Console.WriteLine($"Кількість пропущених талонів: {missedCount}.");
        }

        // Заповнення сховища готовими тестовими записами (6 записів) без запитань користувачу
        static void SeedSampleAppointments()
        {
            string[] sampleNumbers = { "Т-101", "Т-102", "Т-103", "Т-104", "Т-105", "Т-106" };
            string[] sampleNames = { "Коваленко", "Бондаренко", "Шевченко", "Ткаченко", "Мельник", "Кравченко" };
            int[] sampleSpecs = { 1, 2, 1, 3, 4, 2 };
            string[] sampleRooms = { "101", "204", "101", "305", "112", "204" };
            string[] sampleDates = { "10.12.2026", "10.12.2026", "11.12.2026", "11.12.2026", "12.12.2026", "12.12.2026" };
            string[] sampleTimes = { "09:00", "09:30", "10:15", "11:00", "14:00", "15:20" };
            bool[] sampleArrived = { true, false, true, false, true, false };

            int added = 0;
            for (int i = 0; i < sampleNumbers.Length; i++)
            {
                if (count == Capacity)
                {
                    Console.WriteLine("Сховище заповнене.");
                    break;
                }

                ticketIds[count] = nextId;
                ticketNumbers[count] = sampleNumbers[i];
                patientLastNames[count] = sampleNames[i];
                specialtyCodes[count] = sampleSpecs[i];
                cabinets[count] = sampleRooms[i];
                appointmentDates[count] = DateTime.ParseExact(sampleDates[i], "dd.MM.yyyy", CultureInfo.InvariantCulture);
                appointmentTimes[count] = sampleTimes[i];
                patientArrived[count] = sampleArrived[i];

                count++;
                nextId++;
                added++;
            }

            Console.WriteLine($"Додано тестових записів: {added}. Усього записів: {count}.");
        }
    }
}