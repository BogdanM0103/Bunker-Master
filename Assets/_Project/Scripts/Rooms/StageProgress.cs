using System;

namespace BunkerMaster.Rooms
{
    /// <summary>
    /// One stage's progress bar. The bar is made of tasks, each worth a share,
    /// so it can't be full while a task is still open.
    /// </summary>
    public class StageProgress
    {
        private readonly float[] _shares;
        private readonly float[] _done;
        private readonly float _totalShare;

        public StageProgress(params float[] shares)
        {
            _shares = shares;
            _done = new float[shares.Length];
            foreach (float share in shares) _totalShare += share;
        }

        /// <summary>The whole bar, from 0 to 1.</summary>
        public float Value
        {
            get
            {
                if (Array.TrueForAll(_done, done => done >= 1f)) return 1f;

                float sum = 0f;
                for (int i = 0; i < _shares.Length; i++) sum += _shares[i] * _done[i];
                return sum / _totalShare;
            }
        }

        public bool IsDone(int task) => _done[task] >= 1f;

        /// <summary>One task's own progress, from 0 to 1.</summary>
        public float TaskProgress(int task) => _done[task];

        /// <summary>Works on one task. Amount is a part of that task: 1 finishes it.</summary>
        public void Work(int task, float amount) =>
            _done[task] = Math.Clamp(_done[task] + amount, 0f, 1f);
    }
}
