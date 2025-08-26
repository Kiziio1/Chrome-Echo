using UnityEngine;
using UnityEngine.SceneManagement; // Necesario para cambiar de escena

// Primero, definimos la estructura para nuestros diálogos.
// [System.Serializable] hace que aparezca en el Inspector de Unity.
[System.Serializable]
public class DialogoCondicional
{
    public string nombre; // Un nombre para identificar este diálogo fácilmente en el Inspector.
    public int dia; // El día específico en que debe aparecer. Usa 0 para "cualquier día".
    public TimeOfDay momentoDelDia; // El momento del día (Dia o Noche) en que debe aparecer.
    [TextArea(3, 5)] // Hace que el campo de texto en el Inspector sea más grande y cómodo.
    public string[] dialogo; // Las frases del diálogo.
}

public class ObjetoInteractuable : MonoBehaviour
{
    [Header("Diálogos Condicionales")]
    // Esta es nuestra nueva lista de diálogos, reemplaza al antiguo string[]
    public DialogoCondicional[] dialogosDisponibles;

    [Header("Transición de Escena")]
    public bool llevaAUnaNuevaEscena = false;
    public string nombreDeLaEscenaACargar;

    // Esta es la función principal que llama el jugador al presionar 'E'.
    public void Interact()
    {
        // PRIORIDAD 1: Si este objeto es una puerta o un portal, cambia de escena.
        if (llevaAUnaNuevaEscena)
        {
            if (!string.IsNullOrEmpty(nombreDeLaEscenaACargar))
            {
                SceneManager.LoadScene(nombreDeLaEscenaACargar);
            }
            return; // Detenemos la ejecución aquí si es un cambio de escena.
        }

        // PRIORIDAD 2: Si no es un cambio de escena, buscamos el diálogo correcto.
        string[] dialogoAUsar = GetDialogoCorrecto();

        // Si encontramos un diálogo válido (no es null y tiene al menos una frase)...
        if (dialogoAUsar != null && dialogoAUsar.Length > 0)
        {
            // ...se lo pasamos al DialogueManager para que lo muestre.
            DialogueManager.instance.IniciarDialogo(dialogoAUsar);
        }
        else
        {
            // Mensaje útil si no se encuentra un diálogo apropiado para el momento actual.
            Debug.Log("No se encontró un diálogo para " + gameObject.name + " en este momento.");
        }
    }

    // Esta función interna busca en la lista el diálogo que corresponde al momento actual del juego.
    private string[] GetDialogoCorrecto()
    {
        // Si no tenemos un GameTimeManager en la escena, no podemos continuar.
        if (GameTimeManager.instance == null) return null;

        int diaActual = GameTimeManager.instance.currentDay;
        TimeOfDay momentoActual = GameTimeManager.instance.currentTime;

        // Búsqueda 1: Intentamos encontrar un diálogo para el DÍA ESPECÍFICO y el momento actual.
        foreach (var dialogoCond in dialogosDisponibles)
        {
            if (dialogoCond.dia == diaActual && dialogoCond.momentoDelDia == momentoActual)
            {
                return dialogoCond.dialogo; // ¡Encontrado! Devolvemos este diálogo.
            }
        }

        // Búsqueda 2: Si no encontramos uno específico, buscamos uno GENÉRICO (día 0) para el momento actual.
        foreach (var dialogoCond in dialogosDisponibles)
        {
            if (dialogoCond.dia == 0 && dialogoCond.momentoDelDia == momentoActual)
            {
                return dialogoCond.dialogo; // Encontramos un diálogo genérico para este momento del día.
            }
        }

        return null; // Si no encontramos nada, devolvemos null.
    }
    
    // --- Esta parte se mantiene igual, gestiona la detección del jugador ---

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            other.GetComponent<PlayerInputHandler>().SetCurrentInteractable(this);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            other.GetComponent<PlayerInputHandler>().ClearCurrentInteractable();
        }
    }
}