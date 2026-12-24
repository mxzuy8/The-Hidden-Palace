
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

    [Header("Puzzle Settings")]
    public string correctCode = "3142";

    void Start()
    {
        submitButton.onClick.AddListener(CheckCode);
        resultText.text = "";
    }

    void CheckCode()
    {
        if (codeInput.text == correctCode)
        {
            resultText.text = "Chính xác! Rương đã được mở.";

            Debug.Log("Giải mật mã thành công!");

            chestCodePanel.SetActive(false);
        }
        else
        {
            resultText.text = "Mật mã không chính xác. Hãy thử lại!";
            codeInput.text = "";
        }
    }
}
