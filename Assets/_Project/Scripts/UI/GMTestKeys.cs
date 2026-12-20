using BunkerMaster.Actions;
using BunkerMaster.Rooms;
using UnityEngine;
using UnityEngine.InputSystem;

namespace BunkerMaster.UI
{
    /// <summary>Temporary GM controls until the real buttons exist: B bangs on the door, L cuts the lights.</summary>
    public class GMTestKeys : MonoBehaviour
    {
        [SerializeField] private DoorBang _doorBang;
        [SerializeField] private RoomLights _lights;

        private void Update()
        {
            if (Keyboard.current == null) return;
            if (Keyboard.current.bKey.wasPressedThisFrame) _doorBang.Order();
            if (Keyboard.current.lKey.wasPressedThisFrame) _lights.Cut();
        }
    }
}
