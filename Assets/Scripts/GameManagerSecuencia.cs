using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class GameManagerSecuencia : MonoBehaviour
{
    [SerializeField] Btn[] button;
    [SerializeField] int sequenceLength = 3;
    [SerializeField] int maxLevels = 3;
    [SerializeField] int maxLives = 2;
    [SerializeField] float pickDelay = 0.8f;

    [SerializeField] GameObject introPanel;
    [SerializeField] GameObject puzzleRoot;

    [SerializeField] SelectorMinijuego selectorMinijuego;

    List<int> currentSequence = new List<int>();
    int currentLevel = 1;
    int livesRemaining;
    int playerIndex = 0;

    bool acceptingInput = false;
    bool introActiva = true;

    public bool PuedeRecibirInput => acceptingInput;

    void Start()
    {
        SetButtonIndex();

        livesRemaining = maxLives;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        introActiva = true;
        if (introPanel != null)
            introPanel.SetActive(true);
    }

    void Update()
    {
        if (introActiva)
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                introActiva = false;

                if (introPanel != null)
                    introPanel.SetActive(false);

                StartNewLevel();
            }

            return;
        }
    }

    void SetButtonIndex()
    {
        for (int i = 0; i < button.Length; i++)
            button[i].ButtonIndex = i;
    }

    void StartNewLevel()
    {
        Debug.Log("Iniciando Nivel " + currentLevel);

        GenerateRandomSequence();
        playerIndex = 0;

        StartCoroutine(PlaySequence());
    }

    void GenerateRandomSequence()
    {
        currentSequence.Clear();

        for (int i = 0; i < sequenceLength; i++)
        {
            int rnd = Random.Range(0, button.Length);
            currentSequence.Add(rnd);
        }

        Debug.Log("Secuencia generada: " + string.Join(",", currentSequence));
    }

    IEnumerator PlaySequence()
    {
        acceptingInput = false;

        yield return new WaitForSeconds(1f);

        for (int i = 0; i < currentSequence.Count; i++)
        {
            int idx = currentSequence[i];
            button[idx].PressButton();
            yield return new WaitForSeconds(pickDelay);
        }

        playerIndex = 0;
        acceptingInput = true;
    }

    public void PlayersPick(int pick)
    {
        if (!acceptingInput) return;

        Debug.Log("Player clicked: " + pick);

        if (pick == currentSequence[playerIndex])
        {
            playerIndex++;

            if (playerIndex >= sequenceLength)
            {
                acceptingInput = false;

                Debug.Log("Nivel completado: " + currentLevel);

                currentLevel++;

                if (currentLevel > maxLevels)
                {
                    Debug.Log("Minijuego A completado, dando llave");

                    GameManager.Instance.GanarLlaveDesdeMiniJuegoA();

                    if (selectorMinijuego != null)
                        selectorMinijuego.TerminarPuzzle();

                    this.enabled = false;
                }
                else
                {
                    StartNewLevel();
                }
            }
        }
        else
        {
            HandleFail(pick);
        }
    }

    void HandleFail(int wrongPick)
    {
        acceptingInput = false;

        button[wrongPick].ShowError();

        livesRemaining--;
        Debug.Log("Fallaste. Vidas restantes: " + livesRemaining);

        if (livesRemaining > 0)
        {
            StartNewLevel();
        }
        else
        {
            Debug.Log("Sin vidas. Game Over.");
            SceneManager.LoadScene("PANTALLAFINAL");
        }
    }
}
