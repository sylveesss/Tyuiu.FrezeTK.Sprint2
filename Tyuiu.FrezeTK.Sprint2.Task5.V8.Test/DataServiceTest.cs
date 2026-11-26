using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.FrezeTK.Sprint2.Task5.V8.Lib;

namespace Tyuiu.FrezeTK.Sprint2.Task5.V8.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidFindDateOfPreviousDay()
        {
            DataService ds = new DataService();

            Assert.AreEqual("07.09", ds.FindDateOfPreviousDay(9, 8));
            Assert.AreEqual("31.08", ds.FindDateOfPreviousDay(9, 1));
            Assert.AreEqual("28.02", ds.FindDateOfPreviousDay(3, 1));
            Assert.AreEqual("30.04", ds.FindDateOfPreviousDay(5, 1));
        }
    }
}
