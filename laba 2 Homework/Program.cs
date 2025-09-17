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
    }
}
