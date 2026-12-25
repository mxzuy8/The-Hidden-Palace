
using UnityEngine;
using UnityEngine.InputSystem;

public class QuestItemPickup : MonoBehaviour
{
    public GameObject pickupPrompt;
    public string itemName = "Ghi chép của nhà khảo cổ";

    private bool playerInRange = false;
    private bool isCollected = false;

    void Start()
    {
        if (pickupPrompt != null)
        {
            pickupPrompt.SetActive(false);
        }
    }

    void Update()
    {
        if (playerInRange && !isCollected)
        {
            if (Keyboard.current != null &&
                Keyboard.current.cKey.wasPressedThisFrame)
            {
                CollectItem();
            }
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !isCollected)
        {
            playerInRange = true;

            if (pickupPrompt != null)
            {
                pickupPrompt.SetActive(true);
            }
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;

            if (pickupPrompt != null)
            {
                pickupPrompt.SetActive(false);
            }
        }
    }

    void CollectItem()
    {
        if (InventoryManager.Instance != null)
        {
            InventoryManager.Instance.AddItem(itemName);

            QuestUIController.CollectFragment();

            Debug.Log("Đã nhặt mảnh ghi chép: " + itemName);
        }
        else
        {
            Debug.LogWarning("Không tìm thấy InventoryManager!");
            return;
        }

        isCollected = true;

        if (pickupPrompt != null)
        {
            pickupPrompt.SetActive(false);
        }

        gameObject.SetActive(false);
    }
}
