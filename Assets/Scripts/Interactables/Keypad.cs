using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Keypad : Interactable
{
    [SerializeField] private GameObject door;
    [SerializeField] private Collider bulletBlocker;
    [SerializeField] private float autoCloseTime = 3f;
    [SerializeField] private int requiredKeys = 0;

    private bool doorOpen;
    private Coroutine autoCloseCoroutine;

    protected override void Interact()
    {
        if (requiredKeys > 0)
        {
            int collectedKeys = KeyManager.Instance != null
                ? KeyManager.Instance.GetKeysCollected()
                : 0;

            if (collectedKeys < requiredKeys)
            {
                int remaining = requiredKeys - collectedKeys;
                PlayerUI ui = FindObjectOfType<PlayerUI>();
                if (ui != null)
                    ui.StartCoroutine(ui.ShowTempMessage($"Need {remaining} more key(s)!", 2f));
                return;
            }
        }

        doorOpen = !doorOpen;
        door.GetComponent<Animator>().SetBool("IsOpen", doorOpen);

        if (bulletBlocker != null)
            bulletBlocker.enabled = !doorOpen;

        if (doorOpen)
        {
            if (autoCloseCoroutine != null)
                StopCoroutine(autoCloseCoroutine);
            if (autoCloseTime > 0)
                autoCloseCoroutine = StartCoroutine(AutoClose());
        }
    }

    private IEnumerator AutoClose()
    {
        yield return new WaitForSeconds(autoCloseTime);
        doorOpen = false;
        door.GetComponent<Animator>().SetBool("IsOpen", false);
        if (bulletBlocker != null)
            bulletBlocker.enabled = true;
    }
}