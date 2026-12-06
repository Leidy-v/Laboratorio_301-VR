using UnityEngine;

public class BreakableObject : MonoBehaviour
{
    [SerializeField] private GameObject brokenVersionPrefab; // Arrastra aquí el prefab del tubo roto

    private void OnCollisionEnter(Collision collision)
    {
        // Si choca contra el piso con cierta fuerza o colisiona
        if (collision.gameObject.CompareTag("Floor") || collision.relativeVelocity.magnitude > 3f)
        {
            if (brokenVersionPrefab != null)
            {
                // Instancia la versión rota en la misma posición y rota
                Instantiate(brokenVersionPrefab, transform.position, transform.rotation);
            }
            // Destruye el tubo entero
            Destroy(gameObject);
        }
    }
}