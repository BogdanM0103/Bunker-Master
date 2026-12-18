using BunkerMaster.Core;
using NUnit.Framework;

namespace BunkerMaster.Tests
{
    public class EventBusTests
    {
        private int _lastStep;

        [SetUp]
        public void SetUp()
        {
            EventBus.Clear();
            _lastStep = 0;
        }

        [TearDown]
        public void TearDown() => EventBus.Clear();

        [Test]
        public void Publish_ReachesSubscribers()
        {
            EventBus.Subscribe<StageStarted>(OnStageStarted);
            EventBus.Publish(new StageStarted(2));
            Assert.AreEqual(2, _lastStep);
        }

        [Test]
        public void Unsubscribe_StopsDelivery()
        {
            EventBus.Subscribe<StageStarted>(OnStageStarted);
            EventBus.Unsubscribe<StageStarted>(OnStageStarted);
            EventBus.Publish(new StageStarted(2));
            Assert.AreEqual(0, _lastStep);
        }

        [Test]
        public void Publish_WithoutSubscribers_DoesNothing() =>
            Assert.DoesNotThrow(() => EventBus.Publish(new StageStarted(2)));

        private void OnStageStarted(StageStarted stage) => _lastStep = stage.Step;
    }
}
