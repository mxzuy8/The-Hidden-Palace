
using UnityEngine;
using UnityEngine.InputSystem;

public class ChestInteraction : MonoBehaviour
{
    public GameObject chestCodePanel;

    private bool playerInRange = false;
    private bool chestOpened = false;
    private bool closePanelPending = false;

    void Start()
    {
        chestCodePanel.SetActive(false);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            Debug.Log("Player đã vào vùng rương!");
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            closePanelPending = true;
        }
    }

    void Update()
    {
        // Đóng bảng ngoài sự kiện Trigger
        if (closePanelPending)
        {
            chestCodePanel.SetActive(false);
            closePanelPending = false;
        }

        // Nhấn E để mở bảng nhập mật mã
        if (playerInRange && !chestOpened &&
            Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            CanvasGroup group = chestCodePanel.GetComponent<CanvasGroup>();

            if (group != null)
            {
                group.alpha = 1;
                group.interactable = true;
                group.blocksRaycasts = true;
            }

            chestCodePanel.SetActive(true);
        }
    }
}
