using UnityEngine;

public class DeathZone : MonoBehaviour
{
    // Esta función se activa cuando cualquier trigger entra en esta zona.
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Comprobamos si el objeto que entró es una nota.
        if (other.CompareTag("Nota"))
        {
            // Si lo es, lo destruimos.
            Destroy(other.gameObject);
        }
    }
}