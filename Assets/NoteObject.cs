using UnityEngine;

public class NoteObject : MonoBehaviour
{
    public float fallSpeed = 5f;

    void Update()
    {
        transform.Translate(Vector2.down * fallSpeed * Time.deltaTime);
    }

    // Esta nueva función detectará la colisión con nuestra HitBox
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Comprobamos si el objeto con el que chocamos tiene el tag "HitBox"
        if (other.CompareTag("HitBox"))
        {
            Debug.Log("¡Hit!");
            Destroy(gameObject); // La nota se destruye al ser golpeada
        }
    }
}