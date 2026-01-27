using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public Inventario inventario;
    public TextMeshProUGUI coinsText;
    public TextMeshProUGUI timerText;
    public GameObject introPanelLaberinto;

    private bool introActiva = true;

    public float timeRemaining = 180f;
    private bool gameEnded = false;

    public GameObject objetoSalida;

    public bool tieneLlave = false;
    public TextMeshProUGUI llaveText;
    public TextMeshProUGUI textoInter;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        inventario = GameObject.FindGameObjectWithTag("Player").GetComponent<Inventario>();
        objetoSalida = GameObject.FindGameObjectWithTag("Objetivo");

        if (introActiva)
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                introActiva = false;

                if (introPanelLaberinto != null)
                    introPanelLaberinto.SetActive(false);

                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }

            return;
        }


        ActualizarMonedasUI();
        ActualizarTimerUI();
    }

    void Update()
    {
        if (introActiva)
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                introActiva = false;

                if (introPanelLaberinto != null)
                    introPanelLaberinto.SetActive(false);

                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }

            return;
        }


        if (gameEnded) return;

        timeRemaining -= Time.deltaTime;

        if (timeRemaining <= 0)
        {
            timeRemaining = 0;
            gameEnded = true;
            UnityEngine.SceneManagement.SceneManager.LoadScene("PANTALLAFINAL");
        }

        ActualizarTimerUI();


        if (!gameEnded && objetoSalida != null)
        {
            bool tieneTodasMonedas = inventario != null && inventario.Cantidad >= 5;

            if (tieneTodasMonedas && tieneLlave)
            {
                Destroy(objetoSalida);
                objetoSalida = null;
                Debug.Log("Salida abierta: jugador tiene 5 monedas y la llave.");
            }
        }
    }

    public void ActualizarMonedasUI()
    {
        coinsText.text = $"Monedas: {inventario.Cantidad}/5";
    }

    public void ActualizarTimerUI()
    {
        int minutes = Mathf.FloorToInt(timeRemaining / 60f);
        int seconds = Mathf.FloorToInt(timeRemaining % 60f);
        timerText.text = $"Tiempo: {minutes:00}:{seconds:00}";
    }

    public void SumarMoneda()
    {
        inventario.Cantidad++;
        ActualizarMonedasUI();
    }

    public void GanarLlaveDesdeMiniJuegoA()
    {
        tieneLlave = true;
        ActualizarLlaveUI();
    }

    public void ActualizarLlaveUI()
    {
        if (llaveText != null)
            llaveText.text = tieneLlave ? "Llave: Sí" : "Llave: No";
    }

    public void MostrarMensajeInteraccion(string mensaje)
    {
        if (textoInter != null)
        {
            textoInter.text = mensaje;
            textoInter.gameObject.SetActive(true);
        }
    }

    public void OcultarMensajeInteraccion()
    {
        if (textoInter != null)
            textoInter.gameObject.SetActive(false);
    }
}
