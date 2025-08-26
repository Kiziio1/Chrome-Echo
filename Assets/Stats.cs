using UnityEngine;

public class Stats : MonoBehaviour
{
    // Instancia estática para el patrón Singleton
    public static Stats instance;

    // Estadísticas sociales
    public int conocimiento;
    public int percepcion;
    public int agallas;

    private void Awake()
    {
        // Lógica del Singleton
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Funciones para modificar las estadísticas
    public void AumentarConocimiento(int cantidad)
    {
        conocimiento += cantidad;
        Debug.Log("Conocimiento aumentado a: " + conocimiento);
    }

    public void AumentarPercepcion(int cantidad)
    {
        percepcion += cantidad;
        Debug.Log("Percepción aumentada a: " + percepcion);
    }

    public void AumentarAgallas(int cantidad)
    {
        agallas += cantidad;
        Debug.Log("Agallas aumentadas a: " + agallas);
    }
}