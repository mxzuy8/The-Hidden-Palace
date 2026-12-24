
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PuzzleReturnToMap : MonoBehaviour
{
    [SerializeField] private string mapSceneName = "Testsence";

    private bool isLoading = false;

    private void Update()
    {
        if (isLoading || Keyboard.current == null)
            return;

        if (Keyboard.current.bKey.wasPressedThisFrame)
        {
            ReturnToMap();
        }
    }

    public void ReturnToMap()
    {
        if (isLoading) return;

        isLoading = true;

        // Đăng ký sự kiện để khôi phục vị trí sau khi tải Scene
        SceneManager.sceneLoaded += RestorePlayerPosition;

        SceneManager.LoadScene(mapSceneName);
    }

    private static void RestorePlayerPosition(Scene scene, LoadSceneMode mode)
    {
        if (scene.name != "Testsence") return;

        if (PuzzleSceneTransition.hasReturnPosition)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");

            if (player != null)
            {
                player.transform.position =
                    PuzzleSceneTransition.returnPosition;

                Debug.Log("Đã khôi phục vị trí Player!");
            }

            PuzzleSceneTransition.hasReturnPosition = false;
        }

        // Hủy đăng ký sau khi khôi phục
        SceneManager.sceneLoaded -= RestorePlayerPosition;
    }
}
