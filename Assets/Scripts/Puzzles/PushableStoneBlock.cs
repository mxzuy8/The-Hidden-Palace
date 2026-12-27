
using UnityEngine;
using System.Collections;

public class PushableStoneBlock : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 4f;

    private bool isMoving = false;
    private Rigidbody2D rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public bool CanPush()
    {
        return !isMoving;
    }

    public void Push(Vector2 direction)
    {
        if (isMoving)
            return;

        StartCoroutine(MoveBlock(direction));
    }

    private IEnumerator MoveBlock(Vector2 direction)
    {
        isMoving = true;

        Vector3 startPosition = transform.position;

        Vector3 targetPosition = startPosition +
            new Vector3(direction.x, direction.y, 0f);

        while (Vector3.Distance(transform.position, targetPosition) > 0.01f)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                targetPosition,
                moveSpeed * Time.deltaTime
            );

            yield return null;
        }

        transform.position = targetPosition;

        isMoving = false;
    }
}
