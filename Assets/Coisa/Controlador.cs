using UnityEngine;
using UnityEngine.SceneManagement;

public class Controlador : MonoBehaviour
{
    public void Reiniciar()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ProximoNivel()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("Nível 1");
    }

    public void Acabou()
    {
        Debug.Log("GAME OVER");
    }

    public void Passou()
    {
        Debug.Log("PASSOU DE NÍVEL");
    }
}