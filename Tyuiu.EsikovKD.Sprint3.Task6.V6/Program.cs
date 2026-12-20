using Tyuiu.EsikovKD.Sprint3.Task6.V6.Lib;
namespace Tyuiu.EsikovKD.Sprint3.Task6.V6
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Спринт #3 | Выполнил: Есиков К. Д. | ИБКСб-26-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #3                                                               *");
            Console.WriteLine("* Тема: Создания итогового решения по спринту                             *");
            Console.WriteLine("* Задание #6                                                              *");
            Console.WriteLine("* Вариант #6                                                              *");
            Console.WriteLine("* Выполнил: Есиков К. Д. | ИБКСб-26-1                                     *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Написать программу, которая ищет среди целых чисел,                     *");
            Console.WriteLine("* принадлежащих числовому отрезку [16, 24], количество                    *");
            Console.WriteLine("* всех делителей больше 10.                                               *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ДАННЫЕ ДЛЯ ВВОДА:                                                       *");
            Console.WriteLine("* Отрезок: [16, 24]                                                       *");
            Console.WriteLine("* Делители больше 10                                                      *");
            Console.WriteLine("***************************************************************************");
            DataService ds = new DataService();
            int res = ds.GetSumTheDivisors(16, 24);
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("Количество делителей больше 10 = " + res);
            Console.ReadKey();
        }
    }
}
