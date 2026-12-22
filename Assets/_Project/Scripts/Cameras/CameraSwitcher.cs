using UnityEngine;

namespace BunkerMaster.Cameras
{
    /// <summary>Shows one camera at a time. The camera panel will use this later.</summary>
    public class CameraSwitcher : MonoBehaviour
    {
        [SerializeField, Tooltip("The first one is shown at the start")] private Camera[] _cameras;

        private int _index;

        public Camera Current => _cameras[_index];
        public int Index => _index;

        private void Awake() => Show(0);

        public void ShowNext() => Show((_index + 1) % _cameras.Length);

        public void Show(int index)
        {
            _index = index;
            for (int i = 0; i < _cameras.Length; i++) _cameras[i].enabled = i == index;
        }
    }
}
