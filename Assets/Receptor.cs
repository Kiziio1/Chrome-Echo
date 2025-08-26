using UnityEngine;

public class Receptor : MonoBehaviour
{
    public KeyCode keyToPress; // Asignaremos la tecla en el Inspector
    private bool noteInRange;
    private GameObject noteObject;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Nota")) // Usaremos un Tag para identificar las notas
        {
            noteInRange = true;
            noteObject = other.gameObject;
            Debug.Log("Nota en rango.");
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Nota"))
        {
            noteInRange = false;
            noteObject = null;
            Debug.Log("¡Miss!"); // Si la nota se va sin ser presionada, es un fallo.
        }
    }

    private void Update()
    {
        if (noteInRange && Input.GetKeyDown(keyToPress))
        {
            Debug.Log("¡Hit!");
            Destroy(noteObject); // Destruimos la nota que acertamos
        }
    }
}