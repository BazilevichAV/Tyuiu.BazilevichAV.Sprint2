using Tyuiu.BazilevichAV.Sprint2.Task4.V23.Lib;
namespace Tyuiu.BazilevichAV.Sprint2.Task4.V23.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCondition1()
        {
            DataService ds = new DataService();
            double x = 10;
            double y = 5;
            double res = ds.Calculate(x,y);
            double wait = 124.9;
            Assert.AreEqual(wait, res);
        }
        [TestMethod]
        public void ValidCondition2()
        {
            DataService ds = new DataService();
            double x = 0;
            double y = 5;
            double res = ds.Calculate(x,y);
            double wait = 1;
            Assert.AreEqual(wait, res);
        }
    }
}
