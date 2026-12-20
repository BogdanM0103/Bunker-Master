using BunkerMaster.Actors;
using NUnit.Framework;

namespace BunkerMaster.Tests
{
    public class StaminaModelTests
    {
        [Test]
        public void TrySpend_TakesTheCost()
        {
            var stamina = new StaminaModel(100f);
            Assert.IsTrue(stamina.TrySpend(20f));
            Assert.AreEqual(80f, stamina.Value);
        }

        [Test]
        public void TrySpend_FailsAndSpendsNothing_WhenTooTired()
        {
            var stamina = new StaminaModel(30f);
            stamina.TrySpend(20f);
            Assert.IsFalse(stamina.TrySpend(20f));
            Assert.AreEqual(10f, stamina.Value);
        }
    }
}
