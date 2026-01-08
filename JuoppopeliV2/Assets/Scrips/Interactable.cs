using UnityEngine;

public abstract class Interactable : MonoBehaviour, IInteractable
{
    [SerializeField] private string promptText = "Interact";
    [SerializeField] private InteractionType interactionType = InteractionType.Use;

    public string GetInteractionPrompt() => promptText;
    public InteractionType GetInteractionType() => interactionType;
    public abstract void Interact(GameObject interactor);
}

public enum InteractionType
{
    Use,
    Pickup,
    Talk,
    Inspect,
    Custom
}

