using Tyuiu.BazilevichAV.Sprint2.Task5.V15.Lib;

DataService ds = new DataService();

Console.Title = "Спринт #1 | Выполнила: Базилевич А.В. | ИБКСб-25-1";
Console.WriteLine("***********************************************************");
Console.WriteLine("* Спринт #2                                               *");
Console.WriteLine("* Тема: Оператор switch                                   *");
Console.WriteLine("* Задание #5                                              *");
Console.WriteLine("* Вариант #15                                             *");
Console.WriteLine("* Выполнила: Базилевич Алёна Владимировна | ИБКСб-25-1    *");
Console.WriteLine("***********************************************************");
Console.WriteLine("* УСЛОВИЕ:                                                *");
Console.WriteLine("* Написать программу, которая использует оператор switch  *");
Console.WriteLine("* вычисляет требуемое значение и возвращает результат.    *");
Console.WriteLine("* Дано целое число k (1 <= k <= 365).                     *");
Console.WriteLine("* Определить, каким днем недели является k-й день не      *");
Console.WriteLine("* високосного года, в котором 1 января понедельник.       *");
Console.WriteLine("***********************************************************");
Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                        *");
Console.WriteLine("***********************************************************");

Console.WriteLine("Введите номер дня недели: ");
int numDay = Convert.ToInt32(Console.ReadLine());

string res;

if ((numDay < 1) || (numDay > 7))
{
    res = "Введено неверное значение!";
}
else
{
    res = "Это день недели: " + ds.FindDayName(numDay);
}

Console.WriteLine("***********************************************************");
Console.WriteLine("* РЕЗУЛЬТАТ:                                              *");
Console.WriteLine("***********************************************************");

Console.WriteLine(res);
Console.ReadKey();