using UnityEngine;
using Game.Core.Interfaces;

namespace Game.Gameplay
{
    /// <summary>
    /// Collectible coin. Implements IInteractable so it responds to player interaction.
    /// Notifies the GameManager when collected.
    /// </summary>
    public class Coin : MonoBehaviour, IInteractable
    {
        [SerializeField] private int scoreValue = 10;

        public void Interact()
        {
            GameManager.Instance.AddScore(scoreValue);
            Destroy(gameObject);
        }
    }
}