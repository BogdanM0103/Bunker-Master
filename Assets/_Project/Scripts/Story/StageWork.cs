using System;
using System.Collections;
using BunkerMaster.Rooms;
using BunkerMaster.Visitors;
using UnityEngine;

namespace BunkerMaster.Story
{
    /// <summary>Working on one task of a stage's progress bar, shared by the steps.</summary>
    public static class StageWork
    {
        /// <summary>Works until the task is done. Fear makes it slower, and it pauses while canWork is false.</summary>
        public static IEnumerator Do(
            StageProgress progress, int task, float calmSeconds, VisitorFearMeter fearMeter, Func<bool> canWork = null)
        {
            while (!progress.IsDone(task))
            {
                if (canWork == null || canWork())
                    progress.Work(task, Time.deltaTime * FearModel.SearchEfficiency(fearMeter.Value) / calmSeconds);
                yield return null;
            }
        }
    }
}
