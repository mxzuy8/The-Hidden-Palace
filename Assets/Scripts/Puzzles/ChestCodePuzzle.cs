
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class ChestCodePuzzle : MonoBehaviour
{
    [Header("UI References")]
    public TMP_InputField codeInput;
    public Button submitButton;
    public TMP_Text resultText;
    public GameObject chestCodePanel;
    public CanvasGroup chestCanvasGroup;


    [Header("Chest Animation")]
    public Animator chestAnimator;
    public GameObject ancientKey;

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

            chestCanvasGroup.alpha = 0;
            chestCanvasGroup.interactable = false;
            chestCanvasGroup.blocksRaycasts = false;

            resultText.text = "Chính xác! Rương đã được mở.";

            chestAnimator.SetTrigger("Open");

            // Cho chìa khóa xuất hiện sau khi mở rương
            if (ancientKey != null)
            {
                ancientKey.SetActive(true);
                StartCoroutine(AnimateAncientKey());
            }

            Debug.Log("Giải mật mã thành công!");

            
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

    IEnumerator AnimateAncientKey()
    {
        Vector3 groundPosition = ancientKey.transform.position;
        Vector3 peakPosition = groundPosition + Vector3.up * 1.2f;

        float elapsed = 0f;
        float duration = 0.25f;

        // Chìa khóa bay lên
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;

            ancientKey.transform.position =
                Vector3.Lerp(groundPosition, peakPosition, t);

            yield return null;
        }

        elapsed = 0f;
        duration = 0.4f;

        // Chìa khóa rơi xuống
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;

            ancientKey.transform.position =
                Vector3.Lerp(peakPosition, groundPosition, t);

            yield return null;
        }

        ancientKey.transform.position = groundPosition;

        chestCodePanel.SetActive(false);
    }
}
