
using UnityEngine;
using UnityEngine.InputSystem;

public class NPCInteraction : MonoBehaviour
{
    public GameObject interactText;
    public GameObject dialoguePanel;

    private bool playerInRange = false;

    void Start()
    {
        interactText.SetActive(false);
        dialoguePanel.SetActive(false);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            interactText.SetActive(true);
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            interactText.SetActive(false);
            dialoguePanel.SetActive(false);
        }
    }

    void Update()
    {
        if (playerInRange && Keyboard.current != null)
        {
            if (Keyboard.current.eKey.wasPressedThisFrame)
            {
                interactText.SetActive(false);
                dialoguePanel.SetActive(true);
            }
        }
    }
}
