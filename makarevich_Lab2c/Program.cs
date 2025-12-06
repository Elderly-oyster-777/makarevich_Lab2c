using System;

namespace Ivanov_Sidorov_ISP_231_Lab2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Шаг 2. Арифметические операции ===");

            double a = 10;
            double b = 3;
            double c = a / b;
            Console.WriteLine($"Переменная c = {c}");

            double x = 10 / 3;
            Console.WriteLine($"Переменная x = {x}");

            Console.WriteLine("\n--- Унарные операции ---");
            int x1 = 4;
            int y1 = ++x1;
            Console.WriteLine($"x1 = {x1}, y1 = {y1}");

            int x2 = 4;
            int y2 = x2++;
            Console.WriteLine($"x2 = {x2}, y2 = {y2}");

            int calculation = 10 / 5 * 2;
            Console.WriteLine($"10 / 5 * 2 = {calculation}");

            Console.WriteLine("\n--- Особенность вещественных чисел ---");
            decimal x_dec = 0.1m;
            decimal y_dec = 0.2m;
            decimal z_dec = x_dec + y_dec;
            decimal e_dec = 0.3m;
            Console.WriteLine($"0.1m + 0.2m == 0.3m: {z_dec == e_dec}");

            Console.WriteLine("\n=== Шаг 3. Логические операции ===");

            int num1 = 25;
            int num2 = 17;
            Console.WriteLine($"{num1} == {num2}: {num1 == num2}");
            Console.WriteLine($"{num1} != {num2}: {num1 != num2}");
            Console.WriteLine($"{num1} < {num2}: {num1 < num2}");
            Console.WriteLine($"{num1} > {num2}: {num1 > num2}");
            Console.WriteLine($"{num1} <= {num2}: {num1 <= num2}");
            Console.WriteLine($"{num1} >= {num2}: {num1 >= num2}");

            bool logic1 = (5 > 6) | (4 < 6);
            bool logic2 = (5 > 6) | (4 > 6);
            Console.WriteLine($"(5 > 6) | (4 < 6): {logic1}");
            Console.WriteLine($"(5 > 6) | (4 > 6): {logic2}");

            bool logic3 = (5 > 6) & (4 < 6);
            bool logic4 = (5 < 6) & (4 < 6);
            Console.WriteLine($"(5 > 6) & (4 < 6): {logic3}");
            Console.WriteLine($"(5 < 6) & (4 < 6): {logic4}");

            Console.WriteLine("\n=== Шаг 4. Преобразование типов ===");

            int intValue = 10;
            byte byteValue = (byte)(intValue + 30);
            Console.WriteLine($"byte значение: {byteValue}");

            int bigValue = 250;
            int addValue = 10;
            byte resultByte = (byte)(bigValue + addValue);
            Console.WriteLine($"(250 + 10) как byte: {resultByte}");

            Console.WriteLine("\n=== Шаг 5. Форматированный вывод ===");

            double number = 1234.56789;
            Console.WriteLine("{0:F2}", number); 
            Console.WriteLine("{0:C}", number); 
            Console.WriteLine("{0:P}", 0.1234); 

            Console.WriteLine("\n=== Шаг 9. Условные конструкции if/else ===");

            Console.Write("Введите целое число: ");
            string? input = Console.ReadLine();
            int numberInput = Convert.ToInt32(input);

            if (numberInput > 0)
            {
                Console.WriteLine("Число положительное.");
            }
            else if (numberInput < 0)
            {
                Console.WriteLine("Число отрицательное.");
            }
            else
            {
                Console.WriteLine("Это ноль.");
            }

            Console.WriteLine("\n=== Шаг 10. Тернарный оператор ===");

            int x_tern = 3;
            int y_tern = 2;
            int z_tern = x_tern < y_tern ? (x_tern + y_tern) : (x_tern - y_tern);
            Console.WriteLine($"Результат тернарного оператора: {z_tern}");

            Console.WriteLine("\n=== Шаг 11. Конструкция switch/case ===");

            Console.Write("Введите название игры (Dota 2, CS, Minecraft): ");
            string game = Console.ReadLine()?.ToLower() ?? "";

            switch (game)
            {
                case "dota 2":
                    Console.WriteLine("Ваша игра - Dota 2");
                    break;
                case "cs":
                    Console.WriteLine("Ваша игра - Counter-Strike");
                    break;
                case "minecraft":
                    Console.WriteLine("Ваша игра - Minecraft");
                    goto case "dota 2";
                default:
                    Console.WriteLine("Игра не найдена");
                    break;
            }

            Console.WriteLine("\n--- Сокращенная запись switch ---");
            Console.WriteLine(game switch
            {
                "dota 2" => "Ваша игра – Dota 2",
                "cs" => "Ваша игра – Counter-Strike",
                "minecraft" => "Ваша игра – Minecraft",
                _ => "Игра не найдена"
            });

            RunAllTasks();
        }

        static void RunAllTasks()
        {
            Console.WriteLine("\n" + new string('=', 50));
            Console.WriteLine("ВЫПОЛНЕНИЕ САМОСТОЯТЕЛЬНЫХ ЗАДАНИЙ");
            Console.WriteLine(new string('=', 50));

            Task1_EvenCheck();
            Task2_PasswordCheck();
            Task3_NumberRelation();
            Task4_AgeAccess();
            Task5_MinNumber();
            Task6_Calculator();
            Task7_DayOfWeek();
            Task8_CalculatorSwitch();
            Task9_GameDifficulty();
            Task10_Comments();
            Task11_CharacterClass();
            Task12_PositiveSum();
            Task13_DarkLabyrinth();
        }

        static void Task1_EvenCheck()
        {
            Console.WriteLine("\n--- Задание 1. Проверка на чётность ---");
            Console.Write("Введите число: ");
            int number = Convert.ToInt32(Console.ReadLine());

            if (number % 2 == 0)
            {
                Console.WriteLine($"число {number} чётное");
            }
            else
            {
                Console.WriteLine($"число {number} нечётное");
            }
        }

        static void Task2_PasswordCheck()
        {
            Console.WriteLine("\n--- Задание 2. Проверка пароля ---");
            Console.Write("Введите пароль: ");
            string password = Console.ReadLine() ?? "";
            Console.Write("Подтвердите пароль: ");
            string confirm = Console.ReadLine() ?? "";

            if (password == confirm)
            {
                Console.WriteLine("Пароль принят");
            }
            else
            {
                Console.WriteLine("Пароль не принят");
            }
        }

        static void Task3_NumberRelation()
        {
            Console.WriteLine("\n--- Задание 3. Соотношение цифр ---");
            Console.Write("Введите четырёхзначное число: ");
            int number = Convert.ToInt32(Console.ReadLine());

            if (number < 1000 || number > 9999)
            {
                Console.WriteLine("Ошибка: число должно быть четырёхзначным!");
                return;
            }

            int first = number / 1000;        
            int second = (number / 100) % 10;  
            int third = (number / 10) % 10;    
            int fourth = number % 10;          

            bool condition = (first + fourth) == (second - third);

            if (condition)
            {
                Console.WriteLine("ДА");
            }
            else
            {
                Console.WriteLine("НЕТ");
            }
        }

        static void Task4_AgeAccess()
        {
            Console.WriteLine("\n--- Задание 4. Роскомнадзор ---");
            Console.Write("Введите ваш возраст: ");
            int age = Convert.ToInt32(Console.ReadLine());

            if (age >= 18)
            {
                Console.WriteLine("Доступ разрешен");
            }
            else
            {
                Console.WriteLine("Доступ запрещен");
            }
        }

        static void Task5_MinNumber()
        {
            Console.WriteLine("\n--- Задание 5. Наименьшее из двух чисел ---");
            Console.Write("Введите первое число: ");
            int num1 = Convert.ToInt32(Console.ReadLine());
            Console.Write("Введите второе число: ");
            int num2 = Convert.ToInt32(Console.ReadLine());

            int min = (num1 < num2) ? num1 : num2;
            Console.WriteLine($"Наименьшее число: {min}");
        }

        static void Task6_Calculator()
        {
            Console.WriteLine("\n--- Задание 6. Простой калькулятор ---");
            Console.Write("Введите первое число: ");
            double num1 = Convert.ToDouble(Console.ReadLine());
            Console.Write("Введите второе число: ");
            double num2 = Convert.ToDouble(Console.ReadLine());
            Console.Write("Введите операцию (+, -, *, /): ");
            string operation = Console.ReadLine() ?? "";

            double result = 0;
            bool validOperation = true;

            if (operation == "+")
            {
                result = num1 + num2;
            }
            else if (operation == "-")
            {
                result = num1 - num2;
            }
            else if (operation == "*")
            {
                result = num1 * num2;
            }
            else if (operation == "/")
            {
                if (num2 != 0)
                {
                    result = num1 / num2;
                }
                else
                {
                    Console.WriteLine("Ошибка: деление на ноль!");
                    validOperation = false;
                }
            }
            else
            {
                Console.WriteLine("Ошибка: неизвестная операция!");
                validOperation = false;
            }

            if (validOperation)
            {
                Console.WriteLine($"{num1} {operation} {num2} = {result}");
            }
        }

        static void Task7_DayOfWeek()
        {
            Console.WriteLine("\n--- Задание 7. День недели ---");
            Console.Write("Введите номер дня недели (1-7): ");
            int dayNumber = Convert.ToInt32(Console.ReadLine());

            string dayName;

            switch (dayNumber)
            {
                case 1:
                    dayName = "Понедельник";
                    break;
                case 2:
                    dayName = "Вторник";
                    break;
                case 3:
                    dayName = "Среда";
                    break;
                case 4:
                    dayName = "Четверг";
                    break;
                case 5:
                    dayName = "Пятница";
                    break;
                case 6:
                    dayName = "Суббота";
                    break;
                case 7:
                    dayName = "Воскресенье";
                    break;
                default:
                    dayName = "Неверный номер дня";
                    break;
            }

            Console.WriteLine(dayName);
        }
        static void Task8_CalculatorSwitch()
        {
            Console.WriteLine("\n--- Задание 8. Калькулятор через switch ---");
            Console.Write("Введите первое число: ");
            double num1 = Convert.ToDouble(Console.ReadLine());
            Console.Write("Введите второе число: ");
            double num2 = Convert.ToDouble(Console.ReadLine());
            Console.Write("Введите операцию (+, -, *, /): ");
            string operation = Console.ReadLine() ?? "";

            double result = 0;
            bool validOperation = true;

            switch (operation)
            {
                case "+":
                    result = num1 + num2;
                    break;
                case "-":
                    result = num1 - num2;
                    break;
                case "*":
                    result = num1 * num2;
                    break;
                case "/":
                    if (num2 != 0)
                    {
                        result = num1 / num2;
                    }
                    else
                    {
                        Console.WriteLine("Ошибка: деление на ноль!");
                        validOperation = false;
                    }
                    break;
                default:
                    Console.WriteLine("Ошибка: неизвестная операция!");
                    validOperation = false;
                    break;
            }

            if (validOperation)
            {
                Console.WriteLine($"{num1} {operation} {num2} = {result}");
            }
        }
        static void Task9_GameDifficulty()
        {
            Console.WriteLine("\n--- Задание 9. Уровни сложности игры ---");
            Console.WriteLine("Выберите уровень сложности:");
            Console.WriteLine("1 - Легкий");
            Console.WriteLine("2 - Средний");
            Console.WriteLine("3 - Сложный");
            Console.Write("Ваш выбор (1-3): ");

            int level = Convert.ToInt32(Console.ReadLine());

            switch (level)
            {
                case 1:
                    Console.WriteLine("Легкий уровень: Меньше врагов, больше здоровья");
                    break;
                case 2:
                    Console.WriteLine("Средний уровень: Стандартное количество врагов и здоровья");
                    break;
                case 3:
                    Console.WriteLine("Сложный уровень: Больше врагов, меньше здоровья, умные ИИ");
                    break;
                default:
                    Console.WriteLine("Неверный выбор уровня сложности");
                    break;
            }
        }

        static void Task10_Comments()
        {
            Console.WriteLine("\n--- Задание 10. Комментарии ---");
            DemonstrateHealthSystem();
        }

        static int health = 100;

        static void DemonstrateHealthSystem()
        {
            Console.WriteLine($"Здоровье персонажа: {health}");
            TakeDamage(30);
        }

        static void TakeDamage(int damage)
        {
            health -= damage;
            Console.WriteLine($"Персонаж получил {damage} урона. Текущее здоровье: {health}.");
        }

        static void Task11_CharacterClass()
        {
            Console.WriteLine("\n--- Задание 11. Определение класса персонажа ---");
            Console.Write("Введите класс персонажа (воин, маг, разбойник, паладин, варвар, охотник, друид, жрец): ");
            string characterClass = Console.ReadLine()?.ToLower() ?? "";

            switch (characterClass)
            {
                case "воин":
                case "паладин":
                case "варвар":
                case "разбойник":
                    Console.WriteLine("Ближний боец");
                    break;
                case "маг":
                case "охотник":
                case "жрец":
                case "друид":
                    Console.WriteLine("Дальнобойщик");
                    break;
                default:
                    Console.WriteLine("Неизвестный класс");
                    break;
            }
        }
        static void Task12_PositiveSum()
        {
            Console.WriteLine("\n--- Задание 12. Сумма положительных чисел ---");
            Console.WriteLine("Введите три целых числа:");

            Console.Write("Первое число: ");
            int num1 = Convert.ToInt32(Console.ReadLine());
            Console.Write("Второе число: ");
            int num2 = Convert.ToInt32(Console.ReadLine());
            Console.Write("Третье число: ");
            int num3 = Convert.ToInt32(Console.ReadLine());

            int sum = 0;

            if (num1 > 0) sum += num1;
            if (num2 > 0) sum += num2;
            if (num3 > 0) sum += num3;

            Console.WriteLine($"Сумма положительных чисел: {sum}");
        }

        static void Task13_DarkLabyrinth()
        {
            Console.WriteLine("\n--- Задание 13. Путешествие в Темный Лабиринт ---");
            Console.WriteLine("Вы стоите перед первой дверью. Перед вами два пути:");
            Console.WriteLine("A - Войти в комнату с огромным драконом");
            Console.WriteLine("B - Пойти по темному коридору");
            Console.Write("Ваш выбор (A/B): ");

            string choice1 = Console.ReadLine()?.ToUpper() ?? "";

            if (choice1 == "A")
            {
                Console.WriteLine("\nВы входите в комнату с драконом...");
                Console.WriteLine("Дракон говорит: 'Кто не дышит, но живет; хоть не нужно — много пьет; и в жизни, и в смерти тело как лед.'");
                Console.Write("Ваш ответ: ");
                string answer = Console.ReadLine()?.ToLower() ?? "";

                if (answer == "рыба")
                {
                    Console.WriteLine("Дракон: 'Правильно! Проходи дальше.'");
                    Console.WriteLine("Вы нашли сокровища Dungeon Master'a! ПОБЕДА!");
                }
                else
                {
                    Console.WriteLine("Дракон: 'Неправильно! Ты стал моим обедом.'");
                    Console.WriteLine("GAME OVER");
                }
            }
            else if (choice1 == "B")
            {
                Console.WriteLine("\nВы идете по темному коридору...");
                Console.WriteLine("Перед вами две двери:");
                Console.WriteLine("1 - Дверь с сокровищами");
                Console.WriteLine("2 - Дверь с ловушкой");
                Console.Write("Ваш выбор (1/2): ");

                string choice2 = Console.ReadLine() ?? "";

                if (choice2 == "1")
                {
                    Console.WriteLine("Вы нашли сокровища Dungeon Master'a! ПОБЕДА!");
                }
                else if (choice2 == "2")
                {
                    Console.WriteLine("Вы попали в ловушку с ядовитыми шипами! GAME OVER");
                }
                else
                {
                    Console.WriteLine("Неверный выбор! Вы заблудились в лабиринте... GAME OVER");
                }
            }
            else
            {
                Console.WriteLine("Неверный выбор! Вы заблудились в лабиринте... GAME OVER");
            }
        }
    }
}
