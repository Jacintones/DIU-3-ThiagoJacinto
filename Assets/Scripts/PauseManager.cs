using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseManager : MonoBehaviour
{
    public GameObject painelPause;
    private bool pausado = false;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
            TogglePause();
    }

    void TogglePause()
    {
        pausado = !pausado;
        Time.timeScale = pausado ? 0f : 1f;
        painelPause.SetActive(pausado);
    }

    public void Continuar()
    {
        pausado = false;
        Time.timeScale = 1f;
        painelPause.SetActive(false);
    }

    public void MenuPrincipal()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}