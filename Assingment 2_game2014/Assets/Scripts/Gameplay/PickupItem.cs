using UnityEngine;
using CyberBotEscape.Core;
using CyberBotEscape.Player;

namespace CyberBotEscape.Gameplay
{
    // This script handles items the player can pick up like coins, health, and rapid fire
    public class PickupItem : MonoBehaviour
    {
        // Different types of pickups we can choose in the Inspector
        public enum PickupType
        {
            Coin,
            HealthPack,
            RapidFire
        }

        [Header("Pickup Settings")]
        // What kind of item this object is
        [SerializeField] private PickupType pickupType = PickupType.Coin;
        // Points added to the score when collected
        [SerializeField] private int scoreValue = 5;
        // Health restored if this is a health pack
        [SerializeField] private int healAmount = 10;
        // How long rapid fire lasts in seconds
        [SerializeField] private float rapidFireDuration = 5f;

        [Header("Bob Animation")]
        // How high and fast the item floats up and down
        [SerializeField] private float bobAmplitude = 0.12f;
        [SerializeField] private float bobSpeed = 3f;

        // Remember the starting position so it can bob around it
        private Vector3 startPos;

        private void Start()
        {
            startPos = transform.position;
        }

        private void Update()
        {
            // Move up and down smoothly using a sine wave
            float offsetY = Mathf.Sin(Time.time * bobSpeed) * bobAmplitude;
            transform.position = new Vector3(startPos.x, startPos.y + offsetY, startPos.z);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            // Only let the player collect this item
            if (!other.CompareTag("Player")) return;

            PlayerController player = other.GetComponent<PlayerController>();

            // Apply the effect based on the pickup type
            switch (pickupType)
            {
                case PickupType.Coin:
                    if (GameManager.Instance != null)
                    {
                        GameManager.Instance.RegisterLootCollected(scoreValue);
                    }
                    break;

                case PickupType.HealthPack:
                    if (player != null)
                    {
                        player.Heal(healAmount);
                    }
                    if (GameManager.Instance != null)
                    {
                        GameManager.Instance.RegisterLootCollected(0);
                    }
                    break;

                case PickupType.RapidFire:
                    if (player != null)
                    {
                        player.ActivateRapidFire(rapidFireDuration);
                    }
                    if (GameManager.Instance != null)
                    {
                        GameManager.Instance.RegisterLootCollected(scoreValue);
                    }
                    break;
            }

            // Remove the item after it is picked up
            SoundManager.Instance?.PlayPickup();
            Destroy(gameObject);
        }
    }
}
