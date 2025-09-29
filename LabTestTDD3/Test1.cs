using static System.Runtime.InteropServices.JavaScript.JSType;

namespace LabTestTDD3
{
    [TestClass]
    public sealed class Test1
    {
        [TestMethod]
        public void IncreaseByPercent()
        {
            RealNumber rn = new RealNumber(100.0);
            rn.IncreaseByPercent(10.0);
            Assert.AreEqual(110.0, rn.Value, 0.0001);
        }

        [TestMethod]
        public void DecreaseByPercent()
        {
            RealNumber rn = new RealNumber(200.0);
            rn.DecreaseByPercent(25.0);
            Assert.AreEqual(150.0, rn.Value, 0.0001);
        }

        [TestMethod]
        public void Add()
        {
            RealNumber rn = new RealNumber(50.0);
            rn.Add(30.5);
            Assert.AreEqual(80.5, rn.Value, 0.0001);
        }

        [TestMethod]
        public void IncreaseByPercent_Negative()
        {
            RealNumber rn = new RealNumber(100.0);
            rn.IncreaseByPercent(-10.0);
            Assert.AreEqual(90.0, rn.Value, 0.0001);
        }

        [TestMethod]
        public void DecreaseByPercent_Negative()
        {
            RealNumber rn = new RealNumber(100.0);
            rn.DecreaseByPercent(-10.0);
            Assert.AreEqual(110.0, rn.Value, 0.0001);
        }
    }
}
