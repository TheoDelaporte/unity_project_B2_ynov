using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public void PlayGame()
    {
        SceneManager.LoadScene("Level1");
    }

    public void QuitGame()
    {
        Application.Quit();
    }
    
    [Header("UI En Jeu")]
    public GameObject gameOverPanel;

    public void AfficherGameOver()
    {
        if (gameOverPanel != null) {
            gameOverPanel.SetActive(true);
        }
        Time.timeScale = 0f; 
    }

    public void RelancerPartie()
    {
        // On remet le temps normal AVANT de recharger
        Time.timeScale = 1f; 
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}