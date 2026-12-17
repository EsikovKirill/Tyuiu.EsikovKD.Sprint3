using System;

using Tyuiu.EsikovKD.Sprint3.Task0.V10.Lib;

namespace Tyuiu.EsikovKD.Sprint3.Task0.V10
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Спринт #3 | Выполнил: Есиков К. Д. | ИБКСб-26-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #3                                                               *");
            Console.WriteLine("* Тема: Создания итогового решения по спринту                             *");
            Console.WriteLine("* Задание #0                                                              *");
            Console.WriteLine("* Вариант #10                                                             *");
            Console.WriteLine("* Выполнил: Есиков Кирилл Дмитриевич | ИБКСб-26-1                         *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Написать программу, используя цикл for, которая вычисляет               *");
            Console.WriteLine("* произведение ряда по формуле при x = 5:                                 *");
            Console.WriteLine("* p = П (i = 1..5) (300 / (i + x^i))^i                                    *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");

            int x = 5;
            int start = 1;
            int stop = 5;
            DataService ds = new DataService();
            Console.WriteLine("p = " + ds.GetMultiplySeries(x, start, stop));

            Console.ReadKey();
        }
    }
}