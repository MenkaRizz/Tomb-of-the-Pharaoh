using Unity.FPS.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace Unity.FPS.UI
{
    [RequireComponent(typeof(Text))]
    public class RelicScoreHUD : MonoBehaviour
    {
        private Text scoreText;
        private RelicScore score;

        void Start()
        {
            scoreText = GetComponent<Text>();
            score = FindAnyObjectByType<RelicScore>();
        }

        void Update()
        {
            if (score == null) return;
            scoreText.text = "RELICS: " + score.RelicsCollected +
                "   SCORE: " + score.Score;
        }
    }
}
