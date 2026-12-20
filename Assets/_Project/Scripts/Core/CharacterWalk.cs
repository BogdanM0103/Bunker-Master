using System.Collections;
using UnityEngine;

namespace BunkerMaster.Core
{
    /// <summary>Waiting for a character to reach a marker, shared by the scripted steps.</summary>
    public static class CharacterWalk
    {
        private const float MissDistance = 1f;

        /// <summary>
        /// Waits until the character is at the spot, then turns it the way the marker faces.
        /// If it takes too long or the way is blocked, it is moved there so the game can't get stuck.
        /// </summary>
        public static IEnumerator WaitForArrival(CharacterMotor character, Transform spot, float timeout)
        {
            float deadline = Time.time + timeout;
            yield return null;
            while (!character.HasArrived && Time.time < deadline) yield return null;

            // HasArrived is also true at the end of a blocked path, so check the real distance.
            Vector3 offset = character.transform.position - spot.position;
            offset.y = 0f;
            if (offset.magnitude > MissDistance)
            {
                Debug.LogWarning($"{character.name} could not reach {spot.name}, so it was moved there. Check the NavMesh.", spot);
                character.Teleport(spot.position);
            }

            character.Face(spot.rotation);
        }
    }
}
