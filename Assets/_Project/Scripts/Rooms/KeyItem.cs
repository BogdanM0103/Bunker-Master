using BunkerMaster.Core;
using UnityEngine;

namespace BunkerMaster.Rooms
{
    /// <summary>A key a visitor can pick up and carry.</summary>
    public class KeyItem : MonoBehaviour
    {
        private static readonly Vector3 CarryOffset = new(0f, 1.1f, 0.4f);

        /// <summary>The visitor who has the key, or null.</summary>
        public CharacterMotor Carrier { get; private set; }

        /// <summary>The key falls to the floor at this spot.</summary>
        public void Drop(Vector3 floorPosition)
        {
            Carrier = null;
            transform.SetParent(null);
            transform.SetPositionAndRotation(floorPosition + Vector3.up * 0.03f, Quaternion.Euler(0f, 35f, 0f));
        }

        public void GiveTo(CharacterMotor visitor)
        {
            Carrier = visitor;
            transform.SetParent(visitor.transform);
            transform.SetLocalPositionAndRotation(CarryOffset, Quaternion.identity);
        }
    }
}
