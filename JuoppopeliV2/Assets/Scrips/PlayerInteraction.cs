using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    [Header("Interaction")]
    [SerializeField] private float interactRange = 3f;
    [SerializeField] private LayerMask interactionMask;
    [SerializeField] private Camera cam;
    [SerializeField] private InteractionUI interactionUI;

    private IInteractable currentInteractable;
    [HideInInspector] public bool isInteracting = false;

    // Called from Input System "Interact" action
    public void OnInteract()
    {
        if (currentInteractable != null && !isInteracting)
        {
            if (currentInteractable is Interactable baseInteractable)
            {
                switch (baseInteractable.GetInteractionType())
                {
                    case InteractionType.Pickup:
                        // Maybe play a pickup sound
                        break;

                    case InteractionType.Talk:
                        // Open dialogue UI
                        break;

                    case InteractionType.Inspect:
                        // Show examine popup
                        break;
                }
            }

            currentInteractable.Interact(gameObject);
            isInteracting = true;
        }

    }

    private void Update()
    {
        CheckForInteractable();
    }

    private void CheckForInteractable()
    {
        Ray ray = new Ray(cam.transform.position, cam.transform.forward);

        if (Physics.Raycast(ray, out RaycastHit hit, interactRange, interactionMask))
        {
            if (hit.collider.TryGetComponent(out IInteractable interactable))
            {
                if (interactable != currentInteractable)
                {
                    currentInteractable = interactable;

                    InteractionType type = InteractionType.Use;

                    if (interactable is Interactable baseInteractable)
                        type = baseInteractable.GetInteractionType();

                    interactionUI.Show(interactable.GetInteractionPrompt());
                }
                return;
            }
        }

        // No interactable hit
        if (currentInteractable != null)
        {
            currentInteractable = null;
            interactionUI.Hide();
        }
    }
}
