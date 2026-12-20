using BunkerMaster.Core;
using UnityEngine;

namespace BunkerMaster.Actors
{
    /// <summary>One member of the crew: his stamina, and whether he is busy with an order.</summary>
    [RequireComponent(typeof(CharacterMotor))]
    public class Actor : MonoBehaviour
    {
        [SerializeField, Min(1f)] private float _maxStamina = 100f;

        public CharacterMotor Motor { get; private set; }
        public StaminaModel Stamina { get; private set; }
        public bool IsBusy { get; set; }

        private void Awake()
        {
            Motor = GetComponent<CharacterMotor>();
            Stamina = new StaminaModel(_maxStamina);
        }
    }
}
