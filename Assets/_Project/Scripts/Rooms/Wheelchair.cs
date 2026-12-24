using System.Collections;
using UnityEngine;

namespace BunkerMaster.Rooms
{
    /// <summary>A wheelchair that is pushed once and rolls until it stops at a marker.</summary>
    public class Wheelchair : MonoBehaviour
    {
        /// <summary>True from the moment an actor is told to push it, so the step can wait for him.</summary>
        public bool IsClaimed { get; private set; }
        public bool IsRolling { get; private set; }
        public bool HasStopped { get; private set; }

        /// <summary>An actor is going to push it. Returns false if somebody already has.</summary>
        public bool TryClaim()
        {
            if (IsClaimed) return false;
            IsClaimed = true;
            return true;
        }

        /// <summary>Rolls to the target at a steady speed and stops there.</summary>
        public IEnumerator Roll(Vector3 target, float metresPerSecond)
        {
            IsRolling = true;
            target.y = transform.position.y;
            while (transform.position != target)
            {
                transform.position = Vector3.MoveTowards(transform.position, target, metresPerSecond * Time.deltaTime);
                yield return null;
            }

            IsRolling = false;
            HasStopped = true;
        }
    }
}
