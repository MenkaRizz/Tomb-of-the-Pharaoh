using Unity.FPS.Gameplay;
using UnityEngine;
using UnityEngine.UI;

namespace Unity.FPS.UI
{
    [RequireComponent(typeof(Slider))]
    public class StaminaHUD : MonoBehaviour
    {
        public Text staminaText;
        private Slider staminaBar;
        private PlayerCharacterController player;

        void Start()
        {
            staminaBar = GetComponent<Slider>();
            staminaBar.minValue = 0f;
            staminaBar.maxValue = 1f;
            staminaBar.interactable = false;
            player = FindAnyObjectByType<PlayerCharacterController>();
        }

        void Update()
        {
            if (player == null) return;
            staminaBar.value = player.StaminaRatio;

            if (staminaText != null)
            {
                string status = player.IsSprintExhausted ? "RECHARGING" :
                    player.IsSprinting ? "SPRINTING" : "STAMINA";
                staminaText.text = status + ": " +
                    Mathf.RoundToInt(player.StaminaRatio * 100f) + "%";
            }
        }
    }
}
