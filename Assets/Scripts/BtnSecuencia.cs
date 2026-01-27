using Unity.VisualScripting;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class Btn : MonoBehaviour
{
    public int ButtonIndex { get; set; }
    [SerializeField] GameManagerSecuencia gms;
    [SerializeField] Color defaultColor;
    [SerializeField] Color highlightColor;
    [SerializeField] Color errorColor;

    [SerializeField] float resetDelay = .25f;

    [SerializeField] AudioClip normalClip;
    [SerializeField] AudioClip errorClip;

    AudioSource audioSource;
    MeshRenderer meshRenderer;
    void Awake()
    {
        meshRenderer = GetComponent<MeshRenderer>();
        audioSource = GetComponent<AudioSource>();
    }
    void Start()
    {
        meshRenderer.material.color = defaultColor;
    }
    void OnMouseDown()
    {
        if (gms != null && gms.PuedeRecibirInput)
        {
            gms.PlayersPick(ButtonIndex);
        }
    }

    public void PressButton()
    {
        PlaySound(normalClip);
        meshRenderer.material.color = highlightColor;
        Invoke("ResetButton", resetDelay);

    }

    void ResetButton()
    {
        meshRenderer.material.color = defaultColor;
    }

    void PlaySound(AudioClip clip)
    {
        if (clip != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }
    public void ShowError()
    {
        PlaySound(errorClip);
        meshRenderer.material.color = errorColor;
        Invoke("ResetButton", resetDelay);
    }
}
