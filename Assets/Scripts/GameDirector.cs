using UnityEngine;
using TMPro; 

public class GameDirector : MonoBehaviour
{
    [Header("遊戲時間設定")]
    public float totalTime = 60f;
    private float remainingTime;

    [Header("UI 元件（TextMeshPro）")]
    public TMP_Text moneyText;
    public TMP_Text timerText;

    private int currentMoney = 0;
    public bool IsGameOver { get; private set; }

    private void Start()
    {
        remainingTime = totalTime;
        currentMoney = 0;
        IsGameOver = false;

        UpdateMoneyUI();
        UpdateTimerUI();
    }

    private void Update()
    {
        if (IsGameOver) return;

        remainingTime -= Time.deltaTime;
        if (remainingTime <= 0f)
        {
            remainingTime = 0f;
            UpdateTimerUI();
            EndGame();
            return;
        }

        UpdateTimerUI();
    }

    public void AddMoney(int amount)
    {
        if (IsGameOver) return;
        currentMoney += amount;
        UpdateMoneyUI();
    }

    private void UpdateMoneyUI()
    {
        if (moneyText != null)
        {
            moneyText.text = $"Money: ${currentMoney}";
        }
    }

    private void UpdateTimerUI()
    {
        if (timerText != null)
        {
            timerText.text = $"Time: {Mathf.CeilToInt(remainingTime)}s";
        }
    }

    private void EndGame()
    {
        IsGameOver = true;
        Debug.Log($"時間到！遊戲結束，最終金額：{currentMoney}");


    }
}