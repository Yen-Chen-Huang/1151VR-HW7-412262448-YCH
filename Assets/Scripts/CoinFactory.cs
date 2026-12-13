using System;
using UnityEngine;

public class CoinFactory : MonoBehaviour
{
    [Serializable]
    public class CoinSpawnConfig
    {
        public string coinName;
        public GameObject prefab;
        public int moneyValue = 10;

        [Tooltip("出現權重（Rate），數值越高越常出現")]
        [Min(0f)]
        public float rate = 1f;

        [Tooltip("此類硬幣的掉落速度（Speed）")]
        public float speed = 5f;
    }

    [Header("生成時間與位置")]
    [Tooltip("每隔幾秒產生一顆（Interval）")]
    public float spawnInterval = 0.8f;
    public float spawnY = 6f;
    public float minX = -8f;
    public float maxX = 8f;
    public float destroyY = -6f;

    [Header("硬幣種類與機率/速度設定")]
    public CoinSpawnConfig[] coinConfigs;

    private float timer;
    private GameDirector director;

    private void Awake()
    {
        director = FindFirstObjectByType<GameDirector>();
    }

    private void Update()
    {
        if (director != null && director.IsGameOver) return;

        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            timer = 0f;
            SpawnCoin();
        }
    }

    private CoinSpawnConfig PickCoinByRate()
    {
        if (coinConfigs == null || coinConfigs.Length == 0) return null;

        float totalRate = 0f;
        foreach (var cfg in coinConfigs)
        {
            if (cfg.prefab != null && cfg.rate > 0f)
            {
                totalRate += cfg.rate;
            }
        }

        if (totalRate <= 0f) return null;

        float randomPoint = UnityEngine.Random.Range(0f, totalRate);
        float cumulative = 0f;

        foreach (var cfg in coinConfigs)
        {
            if (cfg.prefab == null || cfg.rate <= 0f) continue;
            cumulative += cfg.rate;
            if (randomPoint <= cumulative)
            {
                return cfg;
            }
        }

        return coinConfigs[0];
    }

    public void SpawnCoin()
    {
        CoinSpawnConfig selected = PickCoinByRate();
        if (selected == null || selected.prefab == null) return;

        float randomX = UnityEngine.Random.Range(minX, maxX);
        Vector3 spawnPos = new Vector3(randomX, spawnY, 0f);

        GameObject coinObj = Instantiate(selected.prefab, spawnPos, selected.prefab.transform.rotation);
        FallingItem item = coinObj.GetComponent<FallingItem>();
        if (item != null)
        {
            item.Initialize(selected.speed, selected.moneyValue, destroyY, director);
        }
    }
}