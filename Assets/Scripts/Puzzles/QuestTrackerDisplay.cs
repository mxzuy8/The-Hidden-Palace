using UnityEngine;
using TMPro;

public class QuestTrackerDisplay : MonoBehaviour
{
    [Header("Quest Tracker UI")]
    public GameObject questTrackerPanel;
    public TMP_Text questContentText;

    private string lastDisplayedContent = "";

    void Start()
    {
        if (QuestUIController.HasActiveQuest &&
            QuestUIController.ActiveQuestTitle != null &&
            QuestUIController.ActiveQuestTitle.Contains("Hầm thất bí ẩn"))
        {
            QuestUIController.CompleteEnterDungeon();
        }

        RefreshQuestTracker();
    }

    void Update()
    {
        string currentContent = GetQuestContent();

        if (currentContent != lastDisplayedContent)
        {
            RefreshQuestTracker();
        }
    }

    string GetQuestContent()
    {
        if (!QuestUIController.HasActiveQuest)
            return "";

        string content = QuestUIController.ActiveQuestTitle;

        // NHIỆM VỤ 1
        if (QuestUIController.ActiveQuestTitle.Contains("Dấu vết trong khu trại"))
        {
            int collected = QuestUIController.CollectedFragments;

            content +=
                "\n\nMục tiêu:\n" +
                "• Đi đến khu vực khảo sát trong trại\n" +
                "• Thu thập mảnh ghép thứ nhất (" +
                Mathf.Min(collected, 1) + "/1)\n" +
                "• Thu thập mảnh ghép thứ hai (" +
                Mathf.Max(collected - 1, 0) + "/1)\n" +
                "• Giải mã và mở rương khóa";
        }

        // NHIỆM VỤ 3
        else if (QuestUIController.ActiveQuestTitle.Contains("Hầm thất bí ẩn"))
        {
            content +=
                "\n\nMục tiêu:\n" +
                (QuestUIController.EnteredDungeon ? "[X] " : "[ ] ") +
                "Tiến vào hầm thất cổ\n" +
                (QuestUIController.ReadAncientJournal ? "[X] " : "[ ] ") +
                "Tìm và đọc ghi chép cổ\n" +
                (QuestUIController.OpenedFirstChest ? "[X] " : "[ ] ") +
                "Giải mã và mở rương thứ nhất\n" +
                "[ ] Đưa 4 khối đá vào đúng vị trí (" +
                QuestUIController.CorrectStoneBlocks + "/4)\n" +
                (QuestUIController.OpenedSecondChest ? "[X] " : "[ ] ") +
                "Mở rương thứ hai và thu thập cổ vật";
        }

        // CÁC NHIỆM VỤ KHÁC
        else
        {
            content += "\n\n" +
                QuestUIController.ActiveQuestDescription;
        }

        return content;
    }

    void RefreshQuestTracker()
    {
        string content = GetQuestContent();

        lastDisplayedContent = content;

        if (string.IsNullOrEmpty(content))
        {
            questTrackerPanel.SetActive(false);
        }
        else
        {
            questTrackerPanel.SetActive(true);
            questContentText.text = content;
        }
    }
}