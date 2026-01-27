using UnityEngine;
using UnityEngine.SceneManagement;

public class MENUPRINCIPAL : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void EscenaJuego()
    {
        SceneManager.LoadScene("JUEGO");
    }
    public void Integrantes()
    {
        SceneManager.LoadScene("INTEGRANTES");
    }
    public void Salir()
    {
        Application.Quit();
    }

}
