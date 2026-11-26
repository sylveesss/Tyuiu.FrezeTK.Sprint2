using System;
using Tyuiu.FrezeTK.Sprint2.Task5.V8.Lib;

namespace Tyuiu.FrezeTK.Sprint2.Task5.V8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Спринт #2 | Выполнил: Фрезе Т. К. | ИБКСб-26-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #2                                                               *");
            Console.WriteLine("* Тема: Оператор switch                                                   *");
            Console.WriteLine("* Задание #5                                                              *");
            Console.WriteLine("* Вариант #8                                                              *");
            Console.WriteLine("* Выполнил: Фрезе Т. К. | ИБКСб-26-1                                      *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Дата некоторого дня характеризуется двумя натуральными числами: m      *");
            Console.WriteLine("* (порядковый номер месяца) и n (число). По заданным n и m определить     *");
            Console.WriteLine("* дату предыдущего дня (принять, что n и m не характеризуют 1 января).    *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
            Console.WriteLine("***************************************************************************");

            Console.WriteLine("Введите порядковый номер месяца (m): ");
            int m = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Введите число (n): ");
            int n = Convert.ToInt32(Console.ReadLine());

            DataService ds = new DataService();
            string res = ds.FindDateOfPreviousDay(m, n);

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("Дата предыдущего дня: " + res);

            Console.ReadKey();
        }
    }
}
