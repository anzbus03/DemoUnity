using UnityEngine;
using System;

namespace Game.Gameplay
{
    /// <summary>
    /// Core game manager with win/lose state management.
    /// Implements Singleton pattern and event-driven architecture.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        public event Action<int> OnScoreChanged;
        public event Action OnGameWon;
        public event Action OnGameOver;

        [SerializeField] private int totalBoxesToCollect = 5;

        private int _currentScore;
        private bool _isGameActive = true;

        public int CurrentScore => _currentScore;
        public int TotalBoxes => totalBoxesToCollect;
        public bool IsGameActive => _isGameActive;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        public void AddScore(int amount)
        {
            if (!_isGameActive) return;

            _currentScore += amount;
            OnScoreChanged?.Invoke(_currentScore);

            if (_currentScore >= totalBoxesToCollect)
            {
                TriggerWin();
            }
        }

        public void TriggerGameOver()
        {
            if (!_isGameActive) return;
            _isGameActive = false;
            OnGameOver?.Invoke();
            Debug.Log("GAME OVER");
        }

        private void TriggerWin()
        {
            _isGameActive = false;
            OnGameWon?.Invoke();
            Debug.Log("YOU WIN!");
        }

        public void RestartGame()
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene(
                UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex
            );
        }
    }
}