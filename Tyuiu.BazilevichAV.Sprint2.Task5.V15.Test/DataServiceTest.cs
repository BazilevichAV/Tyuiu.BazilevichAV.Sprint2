using Tyuiu.BazilevichAV.Sprint2.Task5.V15.Lib;
namespace Tyuiu.BazilevichAV.Sprint2.Task5.V15.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidFindDayName()
        {
            DataService ds = new DataService();
            Assert.AreEqual("Понедельник", ds.FindDayName(1));
            Assert.AreEqual("Вторник", ds.FindDayName(2));
            Assert.AreEqual("Среда", ds.FindDayName(3));
            Assert.AreEqual("Четверг", ds.FindDayName(4));
            Assert.AreEqual("Пятница", ds.FindDayName(5));
            Assert.AreEqual("Суббота", ds.FindDayName(6));
            Assert.AreEqual("Воскресенье", ds.FindDayName(7));

            Assert.AreEqual("Понедельник", ds.FindDayName(8));
            Assert.AreEqual("Воскресенье", ds.FindDayName(14));
            Assert.AreEqual("Понедельник", ds.FindDayName(15));
            Assert.AreEqual("Понедельник", ds.FindDayName(365));

            Assert.ThrowsException<ArgumentException>(() =>
            {
                ds.FindDayName(0);
            });
            Assert.ThrowsException<ArgumentException>(() =>
            {
                ds.FindDayName(366);
            });
        }
    }
}
        
