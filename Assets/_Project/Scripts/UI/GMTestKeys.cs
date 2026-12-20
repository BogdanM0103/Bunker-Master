using BunkerMaster.Actions;
using BunkerMaster.Cameras;
using BunkerMaster.Rooms;
using UnityEngine;
using UnityEngine.InputSystem;

namespace BunkerMaster.UI
{
    /// <summary>
    /// Temporary GM controls until the real buttons exist. B: bang on the door. N: send the bucket actor.
    /// K: lower the bucket.
    /// D: send an actor to the Dark zone. I: send an actor to the Infirmary. L: cut the lights. C: next camera.
    /// </summary>
    public class GMTestKeys : MonoBehaviour
    {
        [Header("Leave empty whatever isn't in this scene")]
        [SerializeField] private DoorBang _doorBang;
        [SerializeField] private BucketHandoff _bucket;
        [SerializeField] private ActorDispatch _dispatch;
        [SerializeField] private RoomLights _lights;
        [SerializeField] private CameraSwitcher _cameras;

        private void Update()
        {
            Keyboard keys = Keyboard.current;
            if (keys == null) return;

            if (_doorBang != null && keys.bKey.wasPressedThisFrame) _doorBang.Order();
            if (_bucket != null && keys.nKey.wasPressedThisFrame) _bucket.Send();
            if (_bucket != null && keys.kKey.wasPressedThisFrame) _bucket.Lower();
            if (_dispatch != null && keys.dKey.wasPressedThisFrame) _dispatch.Send(_dispatch.DarkZone);
            if (_dispatch != null && keys.iKey.wasPressedThisFrame) _dispatch.Send(_dispatch.Infirmary);
            if (_lights != null && keys.lKey.wasPressedThisFrame) _lights.Cut();
            if (_cameras != null && keys.cKey.wasPressedThisFrame) _cameras.ShowNext();
        }
    }
}
