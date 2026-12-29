using BunkerMaster.Rooms;
using NUnit.Framework;

namespace BunkerMaster.Tests
{
    public class StageProgressTests
    {
        // Step 2: four paper pieces, reading, lever.
        private static StageProgress Step2() => new(15f, 15f, 15f, 15f, 20f, 20f);

        [Test]
        public void StartsEmpty() => Assert.AreEqual(0f, Step2().Value);

        [Test]
        public void EachTask_FillsItsShare()
        {
            StageProgress progress = Step2();
            progress.Work(0, 1f);
            Assert.AreEqual(0.15f, progress.Value, 0.0001f);
            progress.Work(4, 0.5f);
            Assert.AreEqual(0.25f, progress.Value, 0.0001f);
        }

        [Test]
        public void StaysBelowFull_UntilTheLeverIsPulled()
        {
            StageProgress progress = Step2();
            for (int task = 0; task < 5; task++) progress.Work(task, 10f);
            Assert.AreEqual(0.8f, progress.Value, 0.0001f);
            progress.Work(5, 1f);
            Assert.AreEqual(1f, progress.Value);
        }

        [Test]
        public void TaskProgress_IsTheTasksOwn()
        {
            StageProgress progress = Step2();
            progress.Work(4, 0.25f);
            Assert.AreEqual(0.25f, progress.TaskProgress(4), 0.0001f);
            Assert.AreEqual(0f, progress.TaskProgress(0));
            progress.Work(4, 10f);
            Assert.AreEqual(1f, progress.TaskProgress(4));
        }

        [Test]
        public void NeverPassesFull()
        {
            StageProgress progress = Step2();
            for (int task = 0; task < 6; task++) progress.Work(task, 99f);
            Assert.AreEqual(1f, progress.Value);
        }
    }
}
