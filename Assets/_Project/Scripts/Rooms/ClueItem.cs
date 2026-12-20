using BunkerMaster.Core;
using UnityEngine;

namespace BunkerMaster.Rooms
{
    /// <summary>A hiding place with one paper piece in it. The piece stays hidden until it is found.</summary>
    public class ClueItem : MonoBehaviour
    {
        [SerializeField, Tooltip("Where a visitor stands to search here")] private Transform _searchSpot;
        [SerializeField, Tooltip("The paper piece")] private Transform _piece;

        private static readonly Vector3 CarryOffset = new(0f, 1.1f, 0.4f);

        public Transform SearchSpot => _searchSpot;

        /// <summary>The visitor who found the piece, or null.</summary>
        public CharacterMotor Carrier { get; private set; }

        private void Awake() => _piece.gameObject.SetActive(false);

        /// <summary>The visitor takes the piece along.</summary>
        public void GiveTo(CharacterMotor visitor)
        {
            Carrier = visitor;
            _piece.SetParent(visitor.transform);
            _piece.SetLocalPositionAndRotation(CarryOffset, Quaternion.identity);
            _piece.gameObject.SetActive(true);
        }

        public void LayDown(Transform spot)
        {
            _piece.SetParent(spot);
            _piece.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
        }
    }
}
