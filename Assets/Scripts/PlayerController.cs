using UnityEngine;
using Game.Core.Interfaces;
using Game.Gameplay;

namespace Game.Player
{
    /// <summary>
    /// Player controller with movement, growth, and fall detection.
    /// Subscribes to game events for reactive behavior.
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public class PlayerController : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] private float moveSpeed = 5f;

        [Header("Growth")]
        [SerializeField] private float growthAmount = 0.3f;

        [Header("Fall Detection")]
        [SerializeField] private float fallThreshold = -5f;

        private Rigidbody _rigidbody;
        private Vector3 _moveInput;

        private void Awake()
        {
            _rigidbody = GetComponent<Rigidbody>();
        }

        private void Start()
        {
            GameManager.Instance.OnScoreChanged += HandleGrowth;
        }

        private void OnDestroy()
        {
            if (GameManager.Instance != null)
                GameManager.Instance.OnScoreChanged -= HandleGrowth;
        }

        private void Update()
        {
            float horizontal = Input.GetAxisRaw("Horizontal");
            float vertical = Input.GetAxisRaw("Vertical");
            _moveInput = new Vector3(horizontal, 0f, vertical).normalized;

            // Check if player fell off
            if (transform.position.y < fallThreshold)
            {
                GameManager.Instance.TriggerGameOver();
            }
        }

        private void FixedUpdate()
        {
            Vector3 targetVelocity = _moveInput * moveSpeed;
            _rigidbody.velocity = new Vector3(targetVelocity.x, _rigidbody.velocity.y, targetVelocity.z);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.TryGetComponent(out IInteractable interactable))
            {
                interactable.Interact();
            }
        }

        private void HandleGrowth(int newScore)
        {
            transform.localScale += Vector3.up * growthAmount;
        }
    }
}