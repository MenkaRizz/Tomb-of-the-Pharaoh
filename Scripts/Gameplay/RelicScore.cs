using UnityEngine;

namespace Unity.FPS.Gameplay
{
    public class RelicScore : MonoBehaviour
    {
        public int Score { get; private set; }
        public int RelicsCollected { get; private set; }

        public void AddRelic(int points)
        {
            Score += points;
            RelicsCollected++;
        }
    }
}
