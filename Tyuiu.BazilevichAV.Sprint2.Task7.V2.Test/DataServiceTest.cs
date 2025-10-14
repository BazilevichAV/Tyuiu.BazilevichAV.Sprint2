using Tyuiu.BazilevichAV.Sprint2.Task7.V2.Lib;
namespace Tyuiu.BazilevichAV.Sprint2.Task7.V2.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCheckDotInShadedArea()
        {
            DataService ds = new DataService();
            
            double x = 0;
            double y = -1;

            bool res = ds.CheckDotInShadedArea(x,y);
            bool wait = true;

            Assert.AreEqual(wait, res);
        }
    }
}

