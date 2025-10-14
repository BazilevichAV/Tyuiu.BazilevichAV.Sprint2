using tyuiu.cources.programming.interfaces.Sprint2;
namespace Tyuiu.BazilevichAV.Sprint2.Task6.V11.Lib
{
    public class DataService : ISprint2Task6V11
    {
        public string FindDateOfNextDay(int g, int m, int n)
        {
            int dateNext = m switch
            {
                1 or 3 or 5 or 7 or 8 or 10 or 12 => 31,
                4 or 6 or 9 or 11 => 30,
                2 => 28,
                _ => throw new ArgumentException("Номер месяца от 1 до 12")
            };

            if (n < 1 || n > dateNext)
                throw new ArgumentException("Некорректный день");

            n++;
            if (n > dateNext)
            {
                n = 1;
                m++;
                if (m > 12)
                {
                    m = 1;
                    g++;
                }
            }

            return $"{n:D2}.{m:D2}.{g:D4}";
        }
    }
}