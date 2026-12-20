using Tyuiu.EsikovKD.Sprint3.Task7.V27.Lib;
namespace Tyuiu.EsikovKD.Sprint3.Task7.V27
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Спринт #3 | Выполнил: Есиков К. Д. | ИБКСб-26-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #3                                                               *");
            Console.WriteLine("* Тема: Создания итогового решения по спринту                             *");
            Console.WriteLine("* Задание #7                                                              *");
            Console.WriteLine("* Вариант #27                                                             *");
            Console.WriteLine("* Выполнил: Есиков К. Д. | ИБКСб-26-1                                     *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Вывести таблицу значений функции на диапазоне [-5; 5]                   *");
            Console.WriteLine("* с шагом 1:                                                              *");
            Console.WriteLine("* F(x) = cos(x)/(x+1) - cos(x)*1,3 + 3x                                   *");
            Console.WriteLine("* При делении на ноль вернуть 0. Округлить до 2 знаков.                   *");
            Console.WriteLine("* Значения занести в массив.                                              *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ДАННЫЕ ДЛЯ ВВОДА:                                                       *");
            Console.WriteLine("* x от -5 до 5, шаг 1                                                     *");
            Console.WriteLine("***************************************************************************");
            DataService ds = new DataService();
            double[] res = ds.GetMassFunction(-5, 5);
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("Таблица значений функции");
            Console.WriteLine("  x   |   F(x)");
            for (int i = 0; i < res.Length; i++)
            {
                Console.WriteLine(string.Format("{0,4}  |  {1,8:F2}", i - 5, res[i]));
            }
            Console.ReadKey();
        }
    }
}
