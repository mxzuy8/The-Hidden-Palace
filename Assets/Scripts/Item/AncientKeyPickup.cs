
using UnityEngine;
using UnityEngine.InputSystem;

public class AncientKeyPickup : MonoBehaviour
{
    public GameObject pickupPrompt;

    private bool playerInRange = false;
    private bool isCollected = false;

    void Start()
    {
        if (pickupPrompt != null)
            pickupPrompt.SetActive(false);
    }

    void Update()
    {
        if (playerInRange &&
            !isCollected &&
            Keyboard.current != null &&
            Keyboard.current.cKey.wasPressedThisFrame)
        {
            CollectKey();
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;

            if (pickupPrompt != null)
                pickupPrompt.SetActive(true);
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;

            if (pickupPrompt != null)
                pickupPrompt.SetActive(false);
        }
    }

    void CollectKey()
    {
        if (InventoryManager.Instance == null)
            return;

        InventoryManager.Instance.AddItem("Chìa khóa cổ");

        isCollected = true;

        if (pickupPrompt != null)
            pickupPrompt.SetActive(false);

        gameObject.SetActive(false);

        Debug.Log("Đã nhặt Chìa Khóa Cổ!");
    }
}
