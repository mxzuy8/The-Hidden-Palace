
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class QuestUIController : MonoBehaviour
{
    [Header("Quest Buttons")]
    public Button questButton01;
    public Button questButton02;
    public Button questButton03;

    [Header("Quest Details")]
    public TMP_Text questDetailTitle;
    public TMP_Text questDetailDescription;

    [Header("Accept Quest")]
    public Button acceptQuestButton;
    public GameObject dialoguePanel;
    public TMP_Text activeQuestText;

    private string selectedQuestTitle;
    private string selectedQuestDescription;

    public static string ActiveQuestTitle;
    public static string ActiveQuestDescription;
    public static bool HasActiveQuest = false;

    // Tiến độ nhiệm vụ 1
    public static int CollectedFragments = 0;

    void Start()
    {
        questButton01.onClick.AddListener(ShowQuest01);
        questButton02.onClick.AddListener(ShowQuest02);
        questButton03.onClick.AddListener(ShowQuest03);

        acceptQuestButton.onClick.AddListener(AcceptSelectedQuest);

        Debug.Log("Quest UI Controller đã khởi động!");

        ShowQuest01();
    }

    void ShowQuest01()
    {
        selectedQuestTitle = "01. Dấu vết trong khu trại";

        selectedQuestDescription =
            "Nhà khảo cổ phát hiện những dấu vết kỳ lạ tại khu vực xung quanh trại.\n\n" +
            "Hãy khám phá khu vực và tìm hiểu nguồn gốc của những dấu vết này.";

        UpdateQuestDetails();
    }

    void ShowQuest02()
    {
        selectedQuestTitle = "02. Bí mật của khu rừng";

        selectedQuestDescription =
            "Trong khu rừng cổ tồn tại những biểu tượng bí ẩn.\n\n" +
            "Hãy tìm kiếm các biểu tượng và khám phá bí mật của chúng.";

        UpdateQuestDetails();
    }

    void ShowQuest03()
    {
        selectedQuestTitle = "03. Hầm thất bí ẩn";

        selectedQuestDescription =
            "Một công trình cổ nằm sâu bên ngoài khu rừng.\n\n" +
            "Hãy khám phá nơi này và tìm hiểu những bí mật còn bị chôn vùi.";

        UpdateQuestDetails();
    }

    void UpdateQuestDetails()
    {
        questDetailTitle.text = selectedQuestTitle;
        questDetailDescription.text = selectedQuestDescription;
    }

    void AcceptSelectedQuest()
    {
        ActiveQuestTitle = selectedQuestTitle;
        ActiveQuestDescription = selectedQuestDescription;
        HasActiveQuest = true;

        if (ActiveQuestTitle.Contains("Dấu vết trong khu trại"))
        {
            CollectedFragments = 0;
            UpdateQuestProgress();
        }
        else
        {
            activeQuestText.text =
                ActiveQuestTitle + "\n\n" + ActiveQuestDescription;
        }

        Debug.Log("Đã nhận nhiệm vụ: " + ActiveQuestTitle);

        dialoguePanel.SetActive(false);
    }

    public static void CollectFragment()
    {
        if (!HasActiveQuest ||
            !ActiveQuestTitle.Contains("Dấu vết trong khu trại"))
            return;

        if (CollectedFragments >= 2)
            return;

        CollectedFragments++;

        QuestUIController controller =
            FindAnyObjectByType<QuestUIController>();

        if (controller != null)
            controller.UpdateQuestProgress();

        Debug.Log("Đã thu thập " + CollectedFragments + "/2 mảnh ghi chép.");
    }

    void UpdateQuestProgress()
    {
        activeQuestText.text =
            ActiveQuestTitle +
            "\n\nMục tiêu:\n" +
            "• Đi đến khu vực khảo sát trong trại\n" +
            "• Thu thập mảnh ghép thứ nhất (" +
            Mathf.Min(CollectedFragments, 1) + "/1)\n" +
            "• Thu thập mảnh ghép thứ hai (" +
            Mathf.Max(CollectedFragments - 1, 0) + "/1)\n" +
            "• Giải mã và mở rương khóa";
    }
}
