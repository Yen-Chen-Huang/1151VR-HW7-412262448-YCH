using UnityEngine;

public class FallingItem : MonoBehaviour
{
    [Header("掉落設定")]
    public float fallSpeed = 5f;
    public float destroyY = -6f;

    [Header("分數設定")]
    public int scoreValue = 10;

    private GameDirector director;

    public void Initialize(float speed, int value, float bottomY, GameDirector gameDirector)
    {
        fallSpeed = speed;
        scoreValue = value;
        destroyY = bottomY;
        director = gameDirector;
    }

    private void Update()
    {
        // 遊戲結束後停止掉落（可依需求保留或停止）
        if (director != null && director.IsGameOver) return;

        // 從上方往下移動
        transform.Translate(Vector3.down * fallSpeed * Time.deltaTime, Space.World);

        // 掉出畫面下方自動 Destroy
        if (transform.position.y < destroyY)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        // 檢查是否碰到角色（支援 Tag "Player" 或掛有 PlayerController）
        if (other.CompareTag("Player") || other.GetComponent<PlayerController>() != null)
        {
            if (director != null)
            {
                director.AddMoney(scoreValue);
            }
            Destroy(gameObject);
        }
    }
}