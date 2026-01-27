using UnityEngine;
using UnityEngine.SceneManagement;

public class GAMEOVER : MonoBehaviour
{

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            
            
            SceneManager.UnloadSceneAsync("JUEGO");
            SceneManager.LoadScene("PANTALLAFINAL");
        }
}
    public void Salir()
    {
        Application.Quit();
    }

}
