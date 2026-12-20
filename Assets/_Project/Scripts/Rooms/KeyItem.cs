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

        public void GiveTo(CharacterMotor visitor)
        {
            Carrier = visitor;
            transform.SetParent(visitor.transform);
            transform.SetLocalPositionAndRotation(CarryOffset, Quaternion.identity);
        }
    }
}
