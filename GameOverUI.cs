using UnityEngine;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] private GameObject gameOverPanel;


    void Start()
    {
        gameOverPanel.SetActive(false);
    }

    void OnEnable()
    {
        GameEvents.OnGameOver += ShowGameOver;
    }

    void OnDisable()
    {
        GameEvents.OnGameOver -= ShowGameOver;
    }

    void ShowGameOver()
    {
        gameOverPanel.SetActive(true);

        Time.timeScale = 0f;
    }
}