using tyuiu.cources.programming.interfaces.Sprint2;
namespace Tyuiu.BazilevichAV.Sprint2.Task1.V19.Lib
{
    public class DataService : ISprint2Task1V19
    {
        public bool[] GetLogicOperations(int a, int b, int c, int d)
        {
            bool[] res = new bool[6];

            res[0] = (a > b) & (c < d);
            res[1] = (a < b) | (c > d);
            res[2] = (a >= b) && (d != c);
            res[3] = (b > d) || (a == c);
            res[4] = (a == b) ^ (c <= d);
            res[5] = !(a > b) | (c > d);

            return res;
        }
    }
}