using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossRoomDoor : Interactable
{
    [SerializeField] private int requiredKeys = 4;
    [SerializeField] private Animator doorAnimator;

    private bool isOpen = false;

    protected override void Interact()
    {
        if (isOpen) return;

        int collectedKeys = KeyManager.Instance != null
            ? KeyManager.Instance.GetKeysCollected()
            : 0;

        if (collectedKeys >= requiredKeys)
        {
            // Ανοιγει η πορτα
            isOpen = true;
            doorAnimator.SetBool("IsOpen", true);
            Debug.Log("Boss Room opened!");
        }
        else
        {
            // Δεν εχει αρκετα κλειδια
            int remaining = requiredKeys - collectedKeys;
            PlayerUI ui = FindObjectOfType<PlayerUI>();
            if (ui != null)
                ui.UpdateText($"Need {remaining} more key(s)!");

            Debug.Log($"Need {remaining} more keys! Have {collectedKeys}/{requiredKeys}");
        }
    }
}