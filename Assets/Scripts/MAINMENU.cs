using UnityEngine;
using UnityEngine.SceneManagement;

public class MAINMENU : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created


    public void EscenaJuego()
    {
        SceneManager.LoadScene("JUEGO");
    }
    public void Salir()
    {
        Application.Quit();
    }

}
