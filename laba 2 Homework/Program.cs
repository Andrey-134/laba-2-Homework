using System;
// задание 1 
class Program
{
    static int health = 100;
    static void TakeDamage(int damage) // обработки получения урона 
    {
        health -= damage; //Умен ХП на величину урона
        Console.WriteLine($"Персонаж получил {damage} урона. Текущее здоровье {health}"); //Новое ХП и урон 
        static void Main()
        {

            Console.Write("Введите число: ");
            if (int.TryParse(Console.ReadLine(), out int number))
            {
                string result = number % 2 == 0 ? "чётное" : "нечётное";
                Console.WriteLine($"число {number} {result}");
            }
            else
            {
                Console.WriteLine("Ошибка: введено не число!");
            }
            // задание 2 
            Console.Write("Пароль: ");
            Console.WriteLine(Console.ReadLine() == Console.ReadLine() ?
                "Пароль принят" : "Пароль не принят");
            // задание 3 
            Console.WriteLine("Введите четырёхзначное число:");
            int number1 = int.Parse(Console.ReadLine());
            int dig1 = number / 1000;
            int dig2 = (number / 100) % 10;
            int dig3 = (number / 10) % 10;
            int dig4 = number % 10;
            if (dig1 + dig4 == dig2 - dig3)
            {
                Console.WriteLine("ДА");
            }
            else
            {
                Console.WriteLine("НЕТ");
            }
            // задание 4 
            Console.Write("Введите возраст: ");
            Console.WriteLine(int.Parse(Console.ReadLine()) >= 18 ?
                "Доступ разрешен" : "Доступ запрещен");
            // задание 5 
            Console.WriteLine("Введите первое число:");
            int a = int.Parse(Console.ReadLine());
            Console.WriteLine("Введите второе число:");
            int b = int.Parse(Console.ReadLine());
            int min = a < b ? a : b;
            Console.WriteLine($"Наименьшее число: {min}");
            // задание 6 
            Console.WriteLine("Введите первое число:");
            double num1 = double.Parse(Console.ReadLine());
            Console.WriteLine("Введите второе число:");
            double num2 = double.Parse(Console.ReadLine());
            Console.WriteLine("Введите операцию (+, -, *, /):");
            string operation = Console.ReadLine();
            double res = 0;
            switch (operation)
            {
                case "+":
                    res = num1 + num2;
                    break;
                case "-":
                    res = num1 - num2;
                    break;
                case "*":
                    res = num1 * num2;
                    break;
                case "/":
                    if (num2 == 0)
                    {
                        Console.WriteLine("Ошибка: деление на ноль!");
                        return;
                    }
                    res = num1 / num2;
                    break;
            }
            Console.WriteLine($"{num1} {operation} {num2} = {res}");
            // задание 7
            Console.WriteLine("Введите номер дня недели (1-7):");
            int dayNumber = int.Parse(Console.ReadLine());

            string dayName = dayNumber switch
            {
                1 => "Понедельник",
                2 => "Вторник",
                3 => "Среда",
                4 => "Четверг",
                5 => "Пятница",
                6 => "Суббота",
                7 => "Воскресенье",
                _ => "Ошибка: введите число от 1 до 7!"
            };
            // задание 8 
            Console.WriteLine("Введите первое число:");
            double num = double.Parse(Console.ReadLine());
            Console.WriteLine("Введите второе число:");
            double num3 = double.Parse(Console.ReadLine());
            Console.WriteLine("Введите операцию (+, -, *, /):");
            string oper = Console.ReadLine();
            double resu = 0;
            switch (operation)
            {
                case "+":
                    resu = num1 + num2;
                    Console.WriteLine($"{num1} + {num2} = {resu}");
                    break;
                case "-":
                    resu = num1 - num2;
                    Console.WriteLine($"{num1} - {num2} = {resu}");
                    break;
                case "*":
                    resu = num1 * num2;
                    Console.WriteLine($"{num1} * {num2} = {resu}");
                    break;
                case "/":
                    if (num2 != 0)
                    {
                        resu = num1 / num2;
                        Console.WriteLine($"{num1} / {num2} = {resu}");
                    }
                    else
                    {
                        Console.WriteLine("Ошибка: деление на ноль!");
                    }
                    break;
                default:
                    Console.WriteLine("Ошибка: неизвестная операция!");
                    break;
            }
            // задание 9 
            Console.WriteLine("Выберите уровень сложности (1-3): ");
            int dif = int.Parse(Console.ReadLine());
            Console.WriteLine(dif switch
            {
                1 => "Легкий",
                2 => "Средний",
                3 => "Сложный",
                4 => " Такого режима нету "

            });
            // задание 10 
            Console.WriteLine($"Здоровье персонажа: {health}"); // ХП персонажа 
            TakeDamage(30); //Нанесение урона 
        }


        }
    }
