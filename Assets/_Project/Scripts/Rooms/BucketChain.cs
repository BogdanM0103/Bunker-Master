using System.Collections;
using UnityEngine;

namespace BunkerMaster.Rooms
{
    /// <summary>
    /// Two buckets on one chain through the bathroom wall: when one goes down, the other goes up.
    /// Place them in the scene as they hang after the crash. The game starts with the key bucket raised.
    /// </summary>
    public class BucketChain : MonoBehaviour
    {
        [Header("First bathroom side")]
        [SerializeField, Tooltip("The bucket with the key")] private Transform _keyBucket;
        [SerializeField, Tooltip("The hanging chain above it")] private Renderer _keyChain;

        [Header("Second bathroom side")]
        [SerializeField] private Transform _otherBucket;
        [SerializeField] private Renderer _otherChain;

        [Header("Movement")]
        [SerializeField, Min(0f), Tooltip("How much higher the key bucket hangs before the crash, in metres")] private float _raise = 0.9f;
        [SerializeField, Min(0.05f)] private float _dropSeconds = 0.4f;

        private Hanging _key;
        private Hanging _other;

        public bool HasDropped { get; private set; }

        /// <summary>True once the bucket has landed.</summary>
        public bool IsDown { get; private set; }

        private void Awake()
        {
            _key = new Hanging(_keyBucket, _keyChain);
            _other = new Hanging(_otherBucket, _otherChain);
            SetRaise(_raise);
        }

        /// <summary>Lets the key bucket crash down. Works once.</summary>
        public void Drop()
        {
            if (HasDropped) return;
            HasDropped = true;
            StartCoroutine(Fall());
        }

        private IEnumerator Fall()
        {
            for (float time = 0f; time < _dropSeconds; time += Time.deltaTime)
            {
                // Squared, so it speeds up like something falling.
                float fallen = time / _dropSeconds;
                SetRaise(_raise * (1f - fallen * fallen));
                yield return null;
            }

            SetRaise(0f);
            IsDown = true;
        }

        private void SetRaise(float raise)
        {
            _key.MoveUp(raise);
            _other.MoveUp(-raise);
        }

        /// <summary>One bucket and the chain it hangs from. The chain's top stays where it is.</summary>
        private class Hanging
        {
            private readonly Transform _bucket;
            private readonly Transform _chain;
            private readonly Vector3 _bucketPosition;
            private readonly Vector3 _chainPosition;
            private readonly Vector3 _chainScale;
            private readonly float _chainTop;
            private readonly float _chainLength;

            public Hanging(Transform bucket, Renderer chain)
            {
                _bucket = bucket;
                _chain = chain.transform;
                _bucketPosition = bucket.position;
                _chainPosition = _chain.position;
                _chainScale = _chain.localScale;
                _chainTop = chain.bounds.max.y;
                _chainLength = chain.bounds.size.y;
            }

            public void MoveUp(float metres)
            {
                _bucket.position = _bucketPosition + Vector3.up * metres;

                float stretch = (_chainLength - metres) / _chainLength;
                _chain.localScale = new Vector3(_chainScale.x, _chainScale.y * stretch, _chainScale.z);
                _chain.position = new Vector3(
                    _chainPosition.x, _chainTop - (_chainTop - _chainPosition.y) * stretch, _chainPosition.z);
            }
        }
    }
}
