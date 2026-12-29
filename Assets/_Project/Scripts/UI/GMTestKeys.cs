using BunkerMaster.Actions;
using BunkerMaster.Cameras;
using BunkerMaster.Rooms;
using BunkerMaster.Story;
using UnityEngine;
using UnityEngine.InputSystem;

namespace BunkerMaster.UI
{
    /// <summary>
    /// Temporary GM controls until the real buttons exist. B: bang on the door. N: send the bucket actor.
    /// K: lower the bucket. W: push the wheelchair. A: sound the alarm. J: order the ambush.
    /// H: order the jump-out. D: send an actor to the Dark zone. I: send an actor to the Infirmary. L: cut the lights of the room on screen. C: next camera.
    /// </summary>
    public class GMTestKeys : MonoBehaviour
    {
        [Header("Leave empty whatever isn't in this scene")]
        [SerializeField] private DoorBang _doorBang;
        [SerializeField] private BucketHandoff _bucket;
        [SerializeField] private WheelchairPush _wheelchair;
        [SerializeField] private AlarmSiren _alarm;
        [SerializeField] private Ambush _ambush;
        [SerializeField, Tooltip("The chase step with a jump-out")] private ChaseStage _chase;
        [SerializeField] private ActorDispatch _dispatch;
        [SerializeField, Tooltip("The lights L cuts when there is no CameraSwitcher, or no lights for the camera on screen")] private RoomLights _lights;
        [SerializeField] private CameraSwitcher _cameras;
        [SerializeField, Tooltip("The lights of the room each camera shows, in the same order as the cameras")] private RoomLights[] _lightsByCamera;

        private void Update()
        {
            Keyboard keys = Keyboard.current;
            if (keys == null) return;

            if (_doorBang != null && keys.bKey.wasPressedThisFrame) _doorBang.Order();
            if (_bucket != null && keys.nKey.wasPressedThisFrame) _bucket.Send();
            if (_bucket != null && keys.kKey.wasPressedThisFrame) _bucket.Lower();
            if (_wheelchair != null && keys.wKey.wasPressedThisFrame) _wheelchair.Order();
            if (_alarm != null && keys.aKey.wasPressedThisFrame) _alarm.Sound();
            if (_ambush != null && keys.jKey.wasPressedThisFrame) _ambush.Order();
            if (_chase != null && keys.hKey.wasPressedThisFrame) _chase.OrderJumpOut();
            if (_dispatch != null && keys.dKey.wasPressedThisFrame) _dispatch.Send(_dispatch.DarkZone);
            if (_dispatch != null && keys.iKey.wasPressedThisFrame) _dispatch.Send(_dispatch.Infirmary);
            if (keys.lKey.wasPressedThisFrame) CutLightsOnScreen();
            if (_cameras != null && keys.cKey.wasPressedThisFrame) _cameras.ShowNext();
        }

        /// <summary>Cuts the lights of the room on the camera the GM is watching. They come back on by themselves.</summary>
        public void CutLightsOnScreen()
        {
            RoomLights onScreen = _cameras != null && _cameras.Index < _lightsByCamera.Length ? _lightsByCamera[_cameras.Index] : null;
            RoomLights target = onScreen != null ? onScreen : _lights;
            if (target != null) target.Cut();
        }
    }
}
