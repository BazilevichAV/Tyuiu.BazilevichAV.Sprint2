using Tyuiu.BazilevichAV.Sprint2.Task6.V11.Lib;
namespace Tyuiu.BazilevichAV.Sprint2.Task6.V11.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidFindDateOfNextDay()
        {
            DataService ds = new DataService();
            Assert.AreEqual("02.01.2024", ds.FindDateOfNextDay(2024, 1, 1));
            Assert.AreEqual("16.03.2024", ds.FindDateOfNextDay(2024, 3, 15));

            Assert.AreEqual("01.02.2024", ds.FindDateOfNextDay(2024, 1, 31));
            Assert.AreEqual("01.05.2024", ds.FindDateOfNextDay(2024, 4, 30));

            Assert.AreEqual("01.01.2025", ds.FindDateOfNextDay(2024, 12, 31));

            Assert.ThrowsException<ArgumentException>(() =>
            {
                ds.FindDateOfNextDay(2024, 0, 10);
            });

            Assert.ThrowsException<ArgumentException>(() =>
            {
                ds.FindDateOfNextDay(2024, 13, 5);
            });

            Assert.ThrowsException<ArgumentException>(() =>
            {
                ds.FindDateOfNextDay(2024, 2, 29);
            });
        }
    }
}

