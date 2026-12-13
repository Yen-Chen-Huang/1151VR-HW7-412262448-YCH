using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("移動設定")]
    public float moveSpeed = 10f;
    public float minX = -8f;
    public float maxX = 8f;

    private GameDirector director;

    private void Awake()
    {
        director = FindFirstObjectByType<GameDirector>();
    }

    private void Update()
    {
        if (director != null && director.IsGameOver) return;

        float horizontal = Input.GetAxisRaw("Horizontal"); // A/D 或 左右方向鍵
        Vector3 nextPos = transform.position + Vector3.right * horizontal * moveSpeed * Time.deltaTime;
        nextPos.x = Mathf.Clamp(nextPos.x, minX, maxX);
        transform.position = nextPos;
    }
}