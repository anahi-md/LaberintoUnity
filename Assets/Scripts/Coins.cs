using UnityEngine;

public class Coins : MonoBehaviour
{
    private Inventario inventario;

    void Start()
    {
        inventario = GameObject.FindGameObjectWithTag("Player").GetComponent<Inventario>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager.Instance.SumarMoneda();
            Destroy(gameObject);
        }
    }
}
