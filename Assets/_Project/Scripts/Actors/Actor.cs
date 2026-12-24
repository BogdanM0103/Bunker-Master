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

        // The NavMesh area on the 3Z doorway. Without it, the only way from the GM room is through End, Radio and Bars.
        private const string FrontWayArea = "ActorFrontWay";

        private bool _isBusy;

        public CharacterMotor Motor { get; private set; }
        public StaminaModel Stamina { get; private set; }

        /// <summary>Where the GM sent him to wait, or null. He can be there already or still on his way.</summary>
        public ActorPost Post { get; set; }

        /// <summary>True while he carries out an order. A new order ends his waiting, and he can use the 3Z door again.</summary>
        public bool IsBusy
        {
            get => _isBusy;
            set
            {
                _isBusy = value;
                if (!value) return;
                Post = null;
                Motor.SetAreaAllowed(FrontWayArea, true);
            }
        }

        /// <summary>
        /// Sends him to wait at the post without using the 3Z door. From the GM room that means the back way:
        /// End, Radio, Bars, Level 0 and Gates.
        /// </summary>
        public void GoWaitAt(ActorPost post, Vector3 spot)
        {
            Post = post;
            Motor.SetAreaAllowed(FrontWayArea, false);
            Motor.WalkTo(spot);
        }

        private void Awake()
        {
            Motor = GetComponent<CharacterMotor>();
            Stamina = new StaminaModel(_maxStamina);
            Post = _startPost;
        }
    }
}
