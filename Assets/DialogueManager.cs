// DialogueManager.cs (Versión Corregida)
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager instance;
    public GameObject dialogoPanel;
    public TextMeshProUGUI dialogoTexto;
    private Queue<string> frases;

    void Awake()
    {
        // ... (el Awake se queda igual)
        if (instance == null) { instance = this; } else { Destroy(gameObject); }
        frases = new Queue<string>();
    }

    public void IniciarDialogo(string[] nuevasFrases)
    {
        dialogoPanel.SetActive(true);
        frases.Clear();
        foreach (string frase in nuevasFrases) { frases.Enqueue(frase); }
        MostrarSiguienteFrase();
    }

    // Esta es la función que necesitamos. El PlayerInputHandler la llamará.
    public void AdvanceDialogue()
    {
        MostrarSiguienteFrase();
    }

    private void MostrarSiguienteFrase()
    {
        if (frases.Count == 0) { TerminarDialogo(); return; }
        string frase = frases.Dequeue();
        dialogoTexto.text = frase;
    }

    private void TerminarDialogo()
    {
        dialogoPanel.SetActive(false);
    }
}