using UnityEngine;
using CyberBotEscape.Player;

namespace CyberBotEscape.UI
{
    /// <summary>
    /// Binds the on-screen mobile touch buttons to the PlayerController in the scene.
    /// </summary>
    public class MobileControls : MonoBehaviour
    {
        [SerializeField] private TouchButton leftButton;
        [SerializeField] private TouchButton rightButton;
        [SerializeField] private TouchButton jumpButton;
        [SerializeField] private TouchButton shootButton;

        private void Start()
        {
            PlayerController player = FindObjectOfType<PlayerController>();
            if (player != null)
            {
                player.SetTouchControls(leftButton, rightButton, jumpButton, shootButton);
            }
        }
    }
}
