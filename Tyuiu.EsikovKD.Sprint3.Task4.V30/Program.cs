using Tyuiu.EsikovKD.Sprint3.Task4.V30.Lib;
namespace Tyuiu.EsikovKD.Sprint3.Task4.V30
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Спринт #3 | Выполнил: Есиков К. Д. | ИБКСб-26-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #3                                                               *");
            Console.WriteLine("* Тема: Создания итогового решения по спринту                             *");
            Console.WriteLine("* Задание #4                                                              *");
            Console.WriteLine("* Вариант #30                                                             *");
            Console.WriteLine("* Выполнил: Есиков К. Д. | ИБКСб-26-1                                     *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* На отрезке, где x принимает значения от -5 до 5, вычислить              *");
            Console.WriteLine("* значение функции y = sin(x)/x. При x = 0 пропустить значение.           *");
            Console.WriteLine("* Полученные значения суммировать.                                        *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ДАННЫЕ ДЛЯ ВВОДА:                                                       *");
            Console.WriteLine("* x от -5 до 5                                                            *");
            Console.WriteLine("***************************************************************************");
            DataService ds = new DataService();
            double res = ds.Calculate(-5, 5);
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("Сумма значений функции = " + res);
            Console.ReadKey();
        }
    }
}
