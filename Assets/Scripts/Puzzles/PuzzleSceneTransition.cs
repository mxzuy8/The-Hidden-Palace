
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PuzzleSceneTransition : MonoBehaviour
{
    [Header("Puzzle Settings")]
    [SerializeField] private string puzzleSceneName = "Puzzle01Scene";

    [Header("Interaction UI")]
    [SerializeField] private GameObject interactText;

    // Lưu vị trí Player trước khi vào Puzzle
    public static Vector3 returnPosition;
    public static bool hasReturnPosition = false;

    private bool playerNearby = false;
    private bool isLoading = false;

    private void Start()
    {
        if (interactText != null)
        {
            interactText.SetActive(false);
        }
    }

    private void Update()
    {
        if (isLoading || !playerNearby)
            return;

        if (Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            EnterPuzzle();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = true;

            if (interactText != null)
            {
                interactText.SetActive(true);
            }

            Debug.Log("Đã đến gần Puzzle. Nhấn E để vào!");
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = false;

            if (interactText != null)
            {
                interactText.SetActive(false);
            }
        }
    }

    private void EnterPuzzle()
    {
        if (isLoading)
            return;

        isLoading = true;

        // Hoàn thành mục tiêu vào hầm thất của nhiệm vụ 3
        QuestUIController.CompleteEnterDungeon();

        // Tìm Player trong Scene hiện tại
        GameObject player = GameObject.FindGameObjectWithTag("Player");

        if (player != null)
        {
            // Lưu vị trí Player trước khi chuyển Scene
            returnPosition = player.transform.position;
            hasReturnPosition = true;

            Debug.Log("Đã lưu vị trí Player: " + returnPosition);
        }
        else
        {
            Debug.LogWarning("Không tìm thấy Player có Tag Player!");
        }

        Debug.Log("Đang chuyển sang " + puzzleSceneName);

        SceneManager.LoadScene(puzzleSceneName);
    }
}
