using UnityEngine;
using UnityEngine.SceneManagement;

public class FINMENU : MonoBehaviour
{

    void Start()
    {
        // Mostrar y desbloquear cursor solo en esta escena
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        Debug.Log("Cursor activado en PantallaFinal");
    }
    public void Regresar()
    {
        SceneManager.LoadScene("MenuPrincipal");
    }

    public void Salir()
    {
        Application.Quit();
    }
}
