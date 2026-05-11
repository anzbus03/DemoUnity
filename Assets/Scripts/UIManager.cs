using UnityEngine;
using TMPro;
using UnityEngine.UI;
using Game.Gameplay;

namespace Game.UI
{
    /// <summary>
    /// Manages all UI elements: score, win screen, and game over screen.
    /// </summary>
    public class UIManager : MonoBehaviour
    {
        [Header("Score")]
        [SerializeField] private TextMeshProUGUI scoreText;

        [Header("End Game Panel")]
        [SerializeField] private GameObject endGamePanel;
        [SerializeField] private TextMeshProUGUI endGameText;
        [SerializeField] private Button restartButton;

        private void Start()
        {
            if (endGamePanel != null) endGamePanel.SetActive(false);

            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnScoreChanged += UpdateScoreUI;
                GameManager.Instance.OnGameWon += ShowWinScreen;
                GameManager.Instance.OnGameOver += ShowGameOverScreen;
                UpdateScoreUI(0);
            }

            if (restartButton != null)
                restartButton.onClick.AddListener(() => GameManager.Instance.RestartGame());
        }

        private void OnDestroy()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnScoreChanged -= UpdateScoreUI;
                GameManager.Instance.OnGameWon -= ShowWinScreen;
                GameManager.Instance.OnGameOver -= ShowGameOverScreen;
            }
        }

        private void UpdateScoreUI(int newScore)
        {
            scoreText.text = $"Boxes: {newScore} / {GameManager.Instance.TotalBoxes}";
        }

        private void ShowWinScreen()
        {
            endGamePanel.SetActive(true);
            endGameText.text = "YOU WIN!";
            endGameText.color = Color.green;
        }

        private void ShowGameOverScreen()
        {
            endGamePanel.SetActive(true);
            endGameText.text = "GAME OVER";
            endGameText.color = Color.red;
        }
    }
}