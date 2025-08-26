using UnityEngine;

public class NoteSpawner : MonoBehaviour
{
    public GameObject notePrefab; // Arrastraremos nuestro Prefab de Nota aquí

    void Start()
    {
        // Para este prototipo, simplemente generamos una nota cada segundo.
        InvokeRepeating("SpawnNote", 2f, 1f);
    }

    void SpawnNote()
    {
        Instantiate(notePrefab, transform.position, Quaternion.identity);
    }
}