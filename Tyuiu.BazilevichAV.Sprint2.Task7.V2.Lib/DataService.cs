using tyuiu.cources.programming.interfaces.Sprint2;
namespace Tyuiu.BazilevichAV.Sprint2.Task7.V2.Lib
{
    public class DataService : ISprint2Task7V2
    {
        public bool CheckDotInShadedArea(double x, double y)
        {
            bool res;
            if ((x >= 0) && (x * x + y * y <= 1) && (y <= 0) && (y <= x / 2.0))
            {
                res = true;
            }
            else
            {
                res = false;
            }
            return res;
        }
    }
}