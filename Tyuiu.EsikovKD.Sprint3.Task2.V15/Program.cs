using Tyuiu.EsikovKD.Sprint3.Task2.V15.Lib;
namespace Tyuiu.EsikovKD.Sprint3.Task2.V15
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Спринт #3 | Выполнил: Есиков К. Д. | ИБКСб-26-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #3                                                               *");
            Console.WriteLine("* Тема: Создания итогового решения по спринту                             *");
            Console.WriteLine("* Задание #2                                                              *");
            Console.WriteLine("* Вариант #15                                                             *");
            Console.WriteLine("* Выполнил: Есиков К. Д. | ИБКСб-26-1                                     *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Написать программу, используя цикл do...while, которая                  *");
            Console.WriteLine("* вычисляет сумму ряда по формуле при a=0,5:                              *");
            Console.WriteLine("* S = Сумма(k=1..20) (a^k + 1/2) * cos(k)                                 *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ДАННЫЕ ДЛЯ ВВОДА:                                                       *");
            Console.WriteLine("* a = 0,5                                                                 *");
            Console.WriteLine("* k от 1 до 20                                                            *");
            Console.WriteLine("***************************************************************************");
            DataService ds = new DataService();
            double res = ds.GetSumSeries(0.5, 1, 20);
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("S = " + res);
            Console.ReadKey();
        }
    }
}
