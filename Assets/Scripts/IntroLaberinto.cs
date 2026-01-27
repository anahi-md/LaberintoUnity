using UnityEngine;

public class IntroLaberinto : MonoBehaviour
{
    public GameObject panelIntro;
    public MonoBehaviour playerController;
    
    private bool introActiva = true;

    void Start()
    {
        if (panelIntro != null)
            panelIntro.SetActive(true);

        if (playerController != null)
            playerController.enabled = false;

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    void Update()
    {
        if (!introActiva) return;

        if (Input.GetKeyDown(KeyCode.E))
        {
            introActiva = false;

            if (panelIntro != null)
                panelIntro.SetActive(false);

            if (playerController != null)
                playerController.enabled = true;

            Cursor.visible = false;
            Cursor.lockState = CursorLockMode.Locked;
        }
    }
}
