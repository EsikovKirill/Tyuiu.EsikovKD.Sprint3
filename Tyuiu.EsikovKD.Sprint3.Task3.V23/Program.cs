using Tyuiu.EsikovKD.Sprint3.Task3.V23.Lib;
namespace Tyuiu.EsikovKD.Sprint3.Task3.V23
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Спринт #3 | Выполнил: Есиков К. Д. | ИБКСб-26-1";
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #3                                                               *");
            Console.WriteLine("* Тема: Создания итогового решения по спринту                             *");
            Console.WriteLine("* Задание #3                                                              *");
            Console.WriteLine("* Вариант #23                                                             *");
            Console.WriteLine("* Выполнил: Есиков К. Д. | ИБКСб-26-1                                     *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Используя цикл foreach заменить буквы s на цифру 8 в строке:            *");
            Console.WriteLine("* fdsst siu vsrs                                                          *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ДАННЫЕ ДЛЯ ВВОДА:                                                       *");
            Console.WriteLine("* Строка: fdsst siu vsrs                                                  *");
            Console.WriteLine("* Заменить: s на 8                                                        *");
            Console.WriteLine("***************************************************************************");
            DataService ds = new DataService();
            string res = ds.ReplaceCharOnNum("fdsst siu vsrs", 's', '8');
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("Результат: " + res);
            Console.ReadKey();
        }
    }
}
