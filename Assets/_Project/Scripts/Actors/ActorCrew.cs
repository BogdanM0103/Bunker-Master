using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace BunkerMaster.Actors
{
    /// <summary>Picks who answers an order.</summary>
    public static class ActorCrew
    {
        /// <summary>
        /// The free actor nearest to the spot with enough stamina, or null.
        /// An actor in the hidden passage (step 1) is switched off, so he can't take orders yet.
        /// </summary>
        public static Actor NearestFree(IEnumerable<Actor> actors, Vector3 spot, float staminaCost = 0f) =>
            actors.Where(actor => actor.isActiveAndEnabled && !actor.IsBusy && actor.Stamina.CanSpend(staminaCost))
                .OrderBy(actor => Vector3.Distance(actor.transform.position, spot))
                .FirstOrDefault();
    }
}
