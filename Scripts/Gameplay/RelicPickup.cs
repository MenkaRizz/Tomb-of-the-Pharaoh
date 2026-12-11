using UnityEngine;

namespace Unity.FPS.Gameplay
{
    public class RelicPickup : Pickup
    {
        public int points = 100;
        private bool collected;

        protected override void OnPicked(PlayerCharacterController player)
        {
            if (collected) return;
            RelicScore score = player.GetComponent<RelicScore>();
            if (score == null) return;

            collected = true;
            score.AddRelic(points);
            PlayPickupFeedback();
            Destroy(gameObject);
        }
    }
}
