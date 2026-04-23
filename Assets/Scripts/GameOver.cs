using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameOver : MonoBehaviour
{
    public TMP_Text textoScore;

    void Start()
    {
        int score = PlayerPrefs.GetInt("Score", 0);
        textoScore.text = "Score: " + score;
    }

    public void Reiniciar()
    {
        SceneManager.LoadScene("GameScene");
    }

    public void MenuPrincipal()
    {
        SceneManager.LoadScene("MainMenu");
    }
}