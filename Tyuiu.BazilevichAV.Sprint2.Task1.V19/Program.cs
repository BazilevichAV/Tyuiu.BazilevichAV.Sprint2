using Tyuiu.BazilevichAV.Sprint2.Task1.V19.Lib;

DataService ds = new DataService();

Console.Title = "Спринт #1 | Выполнила: Базилевич А.В. | ИБКСб-25-1";
Console.WriteLine("***********************************************************");
Console.WriteLine("* Спринт #2                                               *");
Console.WriteLine("* Тема: Логические операции                               *");
Console.WriteLine("* Задание #1                                              *");
Console.WriteLine("* Вариант #19                                             *");
Console.WriteLine("* Выполнила: Базилевич Алёна Владимировна | ИБКСб-25-1    *");
Console.WriteLine("***********************************************************");
Console.WriteLine("* УСЛОВИЕ:                                                *");
Console.WriteLine("* Написать программу, из операций сравнений и             *");
Console.WriteLine("* логических операций, а также и арифметических выражений,*");
Console.WriteLine("* которая вернет логическую последовательность(массив):   *");
Console.WriteLine("* True, False, True, False, True, False                   *");
Console.WriteLine("***********************************************************");
Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                        *");
Console.WriteLine("***********************************************************");
Console.WriteLine("* a = 696, b = 354, c = 423, d = 957                      *");
Console.WriteLine("***********************************************************");

int a = 696;
int b = 354;
int c = 423;
int d = 957;
bool[] res = new bool[6];
res = ds.GetLogicOperations(a, b, c, d);

Console.WriteLine("a = " + a);
Console.WriteLine("b = " + b);
Console.WriteLine("c = " + c);
Console.WriteLine("d = " + d);

Console.WriteLine("***********************************************************");
Console.WriteLine("* РЕЗУЛЬТАТ:                                              *");
Console.WriteLine("***********************************************************");

for (int i = 0; i < 6; i++)
{
    Console.WriteLine(res[i]);
}
Console.ReadLine();