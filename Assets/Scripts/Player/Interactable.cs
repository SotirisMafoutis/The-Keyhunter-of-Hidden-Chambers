using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Interactable : MonoBehaviour
{
    public bool useEvents;
    public string promptMessage;
    public virtual string OnLook()
    {
        return promptMessage;
    }

    public void BaseInteract()
    {
        if (useEvents)
        {
            InteractionEvent ie = GetComponent<InteractionEvent>();
            if (ie != null)
                ie.OnInteract.Invoke();
        }
        Interact();
    }
    protected virtual void Interact()
    {
        Debug.Log("HealPickup Interact called!");
    }
}
