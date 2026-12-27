
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance;

    [Header("Inventory UI")]
    public GameObject inventoryUI;

    [Header("Item Slot Icons")]
    public Image[] itemSlotIcons;

    [Header("Item Icons")]
    public Sprite fragmentIcon;
    public Sprite fragmentIcon2;
    public Sprite ancientKeyIcon;

    [Header("Item Detail")]
    public ItemDetailViewer itemDetailViewer;

    private List<string> collectedItems = new List<string>();
    private List<Sprite> collectedItemIcons = new List<Sprite>();

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        if (inventoryUI != null)
            inventoryUI.SetActive(false);

        for (int i = 0; i < itemSlotIcons.Length; i++)
        {
            if (itemSlotIcons[i] != null)
                itemSlotIcons[i].enabled = false;

            Button slotButton =
                itemSlotIcons[i].GetComponentInParent<Button>();

            if (slotButton != null)
            {
                int index = i;
                slotButton.onClick.AddListener(() =>
                {
                    if (itemDetailViewer != null)
                        itemDetailViewer.ShowItem(index);
                });
            }
        }
    }

    void Update()
    {
        if (Keyboard.current != null &&
            Keyboard.current.oKey.wasPressedThisFrame)
        {
            if (inventoryUI != null)
                inventoryUI.SetActive(!inventoryUI.activeSelf);
        }
    }

    public void AddItem(string itemName)
    {
        if (collectedItems.Contains(itemName))
            return;

        if (collectedItems.Count >= itemSlotIcons.Length)
        {
            Debug.Log("Túi đồ đã đầy!");
            return;
        }

        Sprite icon = null;

        if (itemName == "Ghi chép của nhà khảo cổ")
            icon = fragmentIcon;

        else if (itemName == "Ghi chép của nhà khảo cổ 2")
            icon = fragmentIcon2;

        else if (itemName == "Chìa khóa cổ")
            icon = ancientKeyIcon;

        if (icon == null)
        {
            Debug.LogWarning("Chưa gán hình cho vật phẩm: " + itemName);
            return;
        }

        collectedItems.Add(itemName);
        collectedItemIcons.Add(icon);

        int slotIndex = collectedItems.Count - 1;

        if (itemSlotIcons[slotIndex] != null)
        {
            itemSlotIcons[slotIndex].sprite = icon;
            itemSlotIcons[slotIndex].preserveAspect = true;
            itemSlotIcons[slotIndex].enabled = true;
        }

        Debug.Log("Đã thêm vào túi đồ: " + itemName);
    }

    public Sprite GetItemIcon(int index)
    {
        if (index < 0 || index >= collectedItemIcons.Count)
            return null;

        return collectedItemIcons[index];
    }

    public List<string> GetItems()
    {
        return collectedItems;
    }
}
