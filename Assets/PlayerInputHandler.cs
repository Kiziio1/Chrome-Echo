using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputHandler : MonoBehaviour
{
    private PlayerControls playerControls;
    private PlayerController playerController;
    private PlayerAttack playerAttack;

    // Guardaremos aquí el objeto con el que podemos interactuar
    private ObjetoInteractuable currentInteractable;

    private void Awake()
    {
        playerControls = new PlayerControls();
        // Obtenemos referencias a los otros componentes del jugador
        playerController = GetComponent<PlayerController>();
        playerAttack = GetComponent<PlayerAttack>();
    }

    private void OnEnable()
    {
        playerControls.Gameplay.Enable();
        // Suscribimos las acciones a sus funciones correspondientes
        playerControls.Gameplay.Attack.performed += HandleAttack;
        playerControls.Gameplay.Interact.performed += HandleInteraction;
    }

    private void OnDisable()
    {
        playerControls.Gameplay.Disable();
        playerControls.Gameplay.Attack.performed -= HandleAttack;
        playerControls.Gameplay.Interact.performed -= HandleInteraction;
    }

    private void Update()
    {
        // Leemos el input de movimiento en cada fotograma...
        Vector2 moveInput = playerControls.Gameplay.Move.ReadValue<Vector2>();
        // ...y se lo pasamos al controlador de movimiento.
        playerController.SetMoveInput(moveInput);
    }

    private void HandleAttack(InputAction.CallbackContext context)
    {
        // Le damos la orden de atacar a nuestro script de ataque.
        playerAttack.PerformAttack();
    }

    // Dentro de PlayerInputHandler.cs
    private void HandleInteraction(InputAction.CallbackContext context)
    {
        // Si el panel de diálogo ya está activo, avanzamos la frase.
        if (DialogueManager.instance.dialogoPanel.activeSelf)
        {
            DialogueManager.instance.AdvanceDialogue();
        }
        // Si no está activo y hay un objeto cerca, iniciamos la interacción.
        else if (currentInteractable != null)
        {
            currentInteractable.Interact();
        }
    }

    // Los objetos interactuables usarán estas funciones para registrarse/desregistrarse
    public void SetCurrentInteractable(ObjetoInteractuable interactable)
    {
        currentInteractable = interactable;
    }

    public void ClearCurrentInteractable()
    {
        currentInteractable = null;
    }
}