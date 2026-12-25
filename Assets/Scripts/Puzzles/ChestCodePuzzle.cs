
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ChestCodePuzzle : MonoBehaviour
{
    [Header("UI References")]
    public TMP_InputField codeInput;
    public Button submitButton;
    public TMP_Text resultText;
    public GameObject chestCodePanel;

    [Header("Chest Animation")]
    public Animator chestAnimator;

    [Header("Puzzle Settings")]
    public string correctCode = "3142";

    private bool chestOpened = false;

    void Start()
    {
        submitButton.onClick.AddListener(CheckCode);
        resultText.text = "";
    }

    void CheckCode()
    {
        if (chestOpened) return;

        if (codeInput.text.Trim() == correctCode)
        {
            chestOpened = true;

            resultText.text = "Chính xác! Rương đã được mở.";

            chestAnimator.SetTrigger("Open");

            Debug.Log("Giải mật mã thành công!");

            chestCodePanel.SetActive(false);
        }
        else
        {
            resultText.text = "Mật mã không chính xác. Hãy thử lại!";
            codeInput.text = "";
        }
    }

    void OnDestroy()
    {
        if (submitButton != null)
        {
            submitButton.onClick.RemoveListener(CheckCode);
        }
    }
}
