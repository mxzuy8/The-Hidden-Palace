using UnityEngine;
using UnityEngine.InputSystem;

public class AncientKeyPickup : MonoBehaviour
{
    private bool playerInRange = false;
    private bool isCollected = false;

    void Update()
    {
        if (playerInRange && !isCollected &&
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
            Debug.Log("Đã đến gần chìa khóa cổ. Nhấn C để nhặt!");
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
        }
    }

    void CollectKey()
    {
        isCollected = true;

        InventoryManager.Instance.AddItem("Chìa khóa cổ");

        Debug.Log("Đã nhặt Chìa khóa cổ!");

        gameObject.SetActive(false);
    }
}