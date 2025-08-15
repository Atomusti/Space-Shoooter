using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    [Header("ZORUNLU - Mutlaka Ata")]
    [SerializeField] PlayerController playerController;
    [SerializeField] public GameObject gameStartMenu;
    [SerializeField] public GameObject gameRestartMenu;
    [SerializeField] public TextMeshProUGUI score;
    [SerializeField] public TextMeshProUGUI mainScore;

    [Header("İHTİYARİ - Boş bırakabilirsin")]
    [SerializeField] public TextMeshProUGUI healthText;

    private bool gameEnded = false;

    void Start()
    {
        if (gameStartMenu != null) gameStartMenu.SetActive(true);
        if (gameRestartMenu != null) gameRestartMenu.SetActive(false);
        gameEnded = false;
    }

    void Update()
    {
        if (playerController == null) return;

        if (mainScore != null && playerController.isStart && !playerController.isDead)
        {
            mainScore.text = "Score: " + playerController.score;
        }

        if (healthText != null)
        {
            healthText.text = "Health: " + playerController.Health;
        }

        if (playerController.isDead && !gameEnded)
        {
            gameEnded = true;
            Invoke(nameof(ShowRestartMenu), 2f);
        }
    }

    void ShowRestartMenu()
    {
        if (gameRestartMenu != null)
        {
            gameRestartMenu.SetActive(true);
        }

        if (score != null)
        {
            score.text = "Final Score: " + playerController.score;
        }
    }

    public void StartGame()
    {
        if (gameStartMenu != null)
        {
            gameStartMenu.SetActive(false);
        }

        if (playerController != null)
        {
            playerController.isStart = true;
            if (playerController.myAnim != null)
            {
                playerController.myAnim.SetBool("Run", true);
            }
        }
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}