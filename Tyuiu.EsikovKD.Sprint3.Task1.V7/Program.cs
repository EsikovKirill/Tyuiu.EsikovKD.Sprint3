using Tyuiu.EsikovKD.Sprint3.Task1.V7.Lib;
namespace Tyuiu.EsikovKD.Sprint3.Task1.V7
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Спринт #3 | Выполнил: Есиков К. Д. | ИБКСб-26-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #3                                                               *");
            Console.WriteLine("* Тема: Создания итогового решения по спринту                             *");
            Console.WriteLine("* Задание #1                                                              *");
            Console.WriteLine("* Вариант #7                                                              *");
            Console.WriteLine("* Выполнил: Есиков К. Д. | ИБКСб-26-1                                     *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Написать программу, используя цикл while, которая вычисляет             *");
            Console.WriteLine("* произведение ряда по формуле при a=0,25:                                *");
            Console.WriteLine("* p = Произведение(k=1..9) (a^k + 1) * sin(5)                             *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ДАННЫЕ ДЛЯ ВВОДА:                                                       *");
            Console.WriteLine("* a = 0,25                                                                *");
            Console.WriteLine("* k от 1 до 9                                                             *");
            Console.WriteLine("***************************************************************************");
            DataService ds = new DataService();
            double res = ds.GetMultiplySeries(0.25, 1, 9);
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("p = " + res);
            Console.ReadKey();
        }
    }
}
