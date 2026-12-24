using BunkerMaster.Core;
using UnityEngine;

namespace BunkerMaster.Actors
{
    /// <summary>One member of the crew: his stamina, and whether he is busy with an order.</summary>
    [RequireComponent(typeof(CharacterMotor))]
    public class Actor : MonoBehaviour
    {
        [SerializeField, Min(1f)] private float _maxStamina = 100f;
        [SerializeField, Tooltip("Set this if he starts the scene already waiting somewhere. Place him there too")] private ActorPost _startPost;

        private bool _isBusy;

        public CharacterMotor Motor { get; private set; }
        public StaminaModel Stamina { get; private set; }

        /// <summary>Where the GM sent him to wait, or null. He can be there already or still on his way.</summary>
        public ActorPost Post { get; set; }

        /// <summary>True while he carries out an order. A new order ends his waiting.</summary>
        public bool IsBusy
        {
            get => _isBusy;
            set
            {
                _isBusy = value;
                if (value) Post = null;
            }
        }

        private void Awake()
        {
            Motor = GetComponent<CharacterMotor>();
            Stamina = new StaminaModel(_maxStamina);
            Post = _startPost;
        }
    }
}
