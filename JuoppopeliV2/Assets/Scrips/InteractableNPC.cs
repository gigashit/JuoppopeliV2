using UnityEngine;

public class InteractableNPC : Interactable
{
    public string npcName;

    public override void Interact(GameObject interactor)
    {
        Debug.Log("Talked to NPC!");
    }
}

