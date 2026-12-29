using System.Collections;
using UnityEngine;

namespace BunkerMaster.Rooms
{
    /// <summary>A chest or vault that holds an item. Opening it once is final.</summary>
    public class ItemBox : MonoBehaviour
    {
        [SerializeField, Tooltip("Where a visitor stands to open it. The blue arrow is where they face")] private Transform _useSpot;
        [SerializeField, Tooltip("The part that turns when it opens. Put its origin on the hinge")] private Transform _lid;
        [SerializeField, Tooltip("The lid's local rotation when open, in degrees")] private Vector3 _openAngles;
        [SerializeField, Min(0f), Tooltip("Seconds the lid takes to open")] private float _openSeconds = 0.6f;
        [SerializeField, Tooltip("What is inside, hidden until it opens. Can be empty")] private KeyItem _content;

        public Transform UseSpot => _useSpot;
        public bool IsOpen { get; private set; }
        public KeyItem Content => _content;
        public float OpenSeconds => _openSeconds;

        private void Awake()
        {
            if (_content != null) _content.gameObject.SetActive(false);
        }

        public void Open()
        {
            if (IsOpen) return;
            IsOpen = true;
            if (_content != null) _content.gameObject.SetActive(true);
            if (_lid != null) StartCoroutine(SwingLid());
        }

        private IEnumerator SwingLid()
        {
            Quaternion closed = _lid.localRotation;
            Quaternion open = Quaternion.Euler(_openAngles);
            for (float time = 0f; time < _openSeconds; time += Time.deltaTime)
            {
                _lid.localRotation = Quaternion.Slerp(closed, open, time / _openSeconds);
                yield return null;
            }

            _lid.localRotation = open;
        }
    }
}
