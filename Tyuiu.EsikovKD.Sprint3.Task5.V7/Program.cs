using Tyuiu.EsikovKD.Sprint3.Task5.V7.Lib;
namespace Tyuiu.EsikovKD.Sprint3.Task5.V7
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Спринт #3 | Выполнил: Есиков К. Д. | ИБКСб-26-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #3                                                               *");
            Console.WriteLine("* Тема: Создания итогового решения по спринту                             *");
            Console.WriteLine("* Задание #5                                                              *");
            Console.WriteLine("* Вариант #7                                                              *");
            Console.WriteLine("* Выполнил: Есиков К. Д. | ИБКСб-26-1                                     *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Вычислить значение выражения при x=5:                                   *");
            Console.WriteLine("* y = Сумма(i=1..3) Сумма(k=1..10) 1/cos(k) + x                           *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ДАННЫЕ ДЛЯ ВВОДА:                                                       *");
            Console.WriteLine("* x = 5                                                                   *");
            Console.WriteLine("* i от 1 до 3                                                             *");
            Console.WriteLine("* k от 1 до 10                                                            *");
            Console.WriteLine("***************************************************************************");
            DataService ds = new DataService();
            double res = ds.GetSumSumSeries(5, 1, 1, 3, 10);
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("y = " + res);
            Console.ReadKey();
        }
    }
}
