using UnityEngine;
using System.Collections;
using Game.Core.Interfaces;

namespace Game.Gameplay
{
    /// <summary>
    /// Animated collectible box. Opens and releases a ball when player interacts.
    /// Demonstrates Coroutines for sequenced animation logic.
    /// </summary>
    public class CollectibleBox : MonoBehaviour, IInteractable
    {
        [Header("Box Settings")]
        [SerializeField] private int scoreValue = 1;
        [SerializeField] private float openSpeed = 5f;

        [Header("Ball Effect")]
        [SerializeField] private GameObject ballPrefab;
        [SerializeField] private float ballLaunchForce = 5f;
        [SerializeField] private float ballLifetime = 1.2f;

        private bool _isCollected = false;

        public void Interact()
        {
            if (_isCollected) return;
            _isCollected = true;
            StartCoroutine(OpenAndReleaseBall());
        }

        private IEnumerator OpenAndReleaseBall()
        {
            // Spawn ball IMMEDIATELY at box position
            SpawnBall();

            // Animate scale-up + spin
            float t = 0f;
            Vector3 originalScale = transform.localScale;
            Vector3 targetScale = originalScale * 1.5f;

            while (t < 1f)
            {
                t += Time.deltaTime * openSpeed;
                transform.localScale = Vector3.Lerp(originalScale, targetScale, t);
                transform.Rotate(Vector3.up, 720f * Time.deltaTime);
                yield return null;
            }

            GameManager.Instance.AddScore(scoreValue);

            // Shrink and destroy
            t = 0f;
            while (t < 1f)
            {
                t += Time.deltaTime * openSpeed;
                transform.localScale = Vector3.Lerp(targetScale, Vector3.zero, t);
                yield return null;
            }
            Destroy(gameObject);
        }

        private void SpawnBall()
        {
            if (ballPrefab == null) return;

            GameObject ball = Instantiate(ballPrefab, transform.position + Vector3.up * 0.5f, Quaternion.identity);

            // Disable collisions with player so it doesn't push the cube
            Collider ballCollider = ball.GetComponent<Collider>();
            if (ballCollider != null)
            {
                GameObject player = GameObject.FindGameObjectWithTag("Player");
                if (player != null)
                {
                    Collider playerCollider = player.GetComponent<Collider>();
                    if (playerCollider != null)
                    {
                        Physics.IgnoreCollision(ballCollider, playerCollider);
                    }
                }
            }

            // Launch the ball straight up with slight randomness
            Rigidbody ballRb = ball.GetComponent<Rigidbody>();
            if (ballRb != null)
            {
                Vector3 launchDir = Vector3.up + new Vector3(Random.Range(-0.2f, 0.2f), 0, Random.Range(-0.2f, 0.2f));
                ballRb.AddForce(launchDir.normalized * ballLaunchForce, ForceMode.Impulse);
            }

            Destroy(ball, ballLifetime);
        }
    }
}