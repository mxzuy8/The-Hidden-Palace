
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class ItemDetailViewer : MonoBehaviour
{
    public GameObject itemDetailPanel;
    public Image detailItemImage;

    public void ShowItem(int index)
    {
        Sprite itemSprite = InventoryManager.Instance.GetItemIcon(index);

        if (itemSprite == null)
        {
            Debug.LogWarning("Không tìm thấy hình vật phẩm!");
            return;
        }

        itemDetailPanel.SetActive(true);
        detailItemImage.sprite = itemSprite;
        detailItemImage.preserveAspect = true;
    }

    public void CloseDetail()
    {
        itemDetailPanel.SetActive(false);
    }

    void Update()
    {
        if (Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (itemDetailPanel != null &&
                itemDetailPanel.activeSelf)
            {
                CloseDetail();
            }
        }
    }
}
