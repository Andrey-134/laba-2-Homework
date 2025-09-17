using System;
// задание 1 
class Program
{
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
    }
}
