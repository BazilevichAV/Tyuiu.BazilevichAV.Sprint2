using Tyuiu.BazilevichAV.Sprint2.Task6.V11.Lib;

DataService ds = new DataService();

Console.Title = "Спринт #1 | Выполнила: Базилевич А.В. | ИБКСб-25-1";
Console.WriteLine("***********************************************************");
Console.WriteLine("* Спринт #2                                               *");
Console.WriteLine("* Тема: Получение результата из switch                    *");
Console.WriteLine("* Задание #6                                              *");
Console.WriteLine("* Вариант #11                                             *");
Console.WriteLine("* Выполнила: Базилевич Алёна Владимировна | ИБКСб-25-1    *");
Console.WriteLine("***********************************************************");
Console.WriteLine("* УСЛОВИЕ:                                                *");
Console.WriteLine("* Написать программу, которая использует оператор switch  *");
Console.WriteLine("* вычисляет требуемое значение и возвращает результат.    *");
Console.WriteLine("* Дата некоторого дня характеризуется тремя натуральными  *");
Console.WriteLine("* числами: g(год), m порядковый номер месяца) и n(число)  *");
Console.WriteLine("* По заданным g, n и m определить дату следующего дня.    *");
Console.WriteLine("* Заданный год не является високосным.                    *");
Console.WriteLine("***********************************************************");
Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                        *");
Console.WriteLine("***********************************************************");

Console.WriteLine("Введите год: ");
int g = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("Введите номер месяца: ");
int m = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("Введите число: ");
int n = Convert.ToInt32(Console.ReadLine());

if (g < 1 || m < 1 || m > 12 || n < 1 || n > 31)
{
    Console.WriteLine("Введено неверное значение!");
}
else
{
    string res = ds.FindDateOfNextDay(g, m, n);
    Console.WriteLine("Следующий день: " + res);
}

Console.WriteLine("***********************************************************");
Console.WriteLine("* РЕЗУЛЬТАТ:                                              *");
Console.WriteLine("***********************************************************");


Console.ReadKey();