using UnityEngine;

public class SelectorMinijuego : MonoBehaviour
{
    [Header("UI")]
    public string mensaje = "Presiona E para jugar";

    [Header("Referencias")]
    public GameObject puerta;              // Puerta A (se desactiva al empezar)
    public GameObject puzzleRoot;          // Objeto padre MiniJuegoA_Controller
    public MonoBehaviour playerController; // Script del Player (First Person Controller)
    public Transform spawnPuzzlePoint;     // Empty SpawnPuzzleA dentro del cuarto

    private bool playerEnRango = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerEnRango = true;
            GameManager.Instance.MostrarMensajeInteraccion(mensaje);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerEnRango = false;
            GameManager.Instance.OcultarMensajeInteraccion();
        }
    }

    private void Update()
    {
        if (!playerEnRango) return;

        if (Input.GetKeyDown(KeyCode.E))
        {
            GameManager.Instance.OcultarMensajeInteraccion();

            // 1. Abrir puerta
            if (puerta != null)
                puerta.SetActive(false);

            // 2. Activar el cuarto/puzzle
            if (puzzleRoot != null)
                puzzleRoot.SetActive(true);

            // 3. Mover al jugador dentro del cuarto mirando al puzzle
            if (playerController != null && spawnPuzzlePoint != null)
            {
                // BLOQUEAMOS movimiento mientras está en el puzzle
                playerController.enabled = false;

                Transform t = playerController.transform;
                t.SetPositionAndRotation(
                    spawnPuzzlePoint.position,
                    spawnPuzzlePoint.rotation
                );
            }

            // 4. Liberar el mouse para poder hacer clic en los botones
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            Debug.Log("Minijuego A ACTIVADO y jugador movido al SpawnPuzzleA");
        }
    }

    public void TerminarPuzzle()
    {
        // Bloquear mouse otra vez (modo laberinto)
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        // Volver a activar el control del jugador
        if (playerController != null)
            playerController.enabled = true;

        Debug.Log("Puzzle terminado. Controles restaurados.");
    }
}