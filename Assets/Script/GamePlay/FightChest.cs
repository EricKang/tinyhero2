using DG.Tweening;
using GamePlay;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FightChest : MonoBehaviour
{
    [Header("金币配置")]
    [Tooltip("生成金币总数量")]
    public int spawnCoinCount = 10;
    [Tooltip("向外炸开的最大半径")]
    public float explodeRadius = 4f;
    [Tooltip("炸开升空高度")]
    public float explodeHeight = 3f;
    [Tooltip("落地Y坐标")]
    public float groundY = 0;

    [Header("弹跳参数")]
    [Tooltip("落地弹跳次数")]
    public int bounceCount = 2;
    [Tooltip("弹跳高度衰减系数")]
    public float bounceScaleFactor = 0.6f;
    [Tooltip("单次弹跳时长")]
    public float singleBounceDuration = 0.3f;

    [Header("飞向目标参数")]
    [Tooltip("收集目标物体(可移动)")]
    public Transform collectTarget;
    [Tooltip("飞行X轴基础速度")]
    public float flyXSpeed = 8f;
    [Tooltip("飞行Z轴基础速度(和X区分开制造错落感)")]
    public float flyZSpeed = 12f;
    [Tooltip("飞行时长随机偏移，避免同步")]
    public float flyTimeRandomOffset = 0.4f;
    [Tooltip("落地后延迟多久飞向目标")]
    public float delayBeforeFly = 0.2f;

    // 金币预制体拖拽赋值
    public GameObject coinPrefab;
    private List<Tween> allCoinTweens = new List<Tween>();
    private List<GameObject> allCoinIns = new List<GameObject>();
    /// <summary>
    /// 外部调用：执行金币掉落收集动画
    /// </summary>
    public IEnumerator StartCoinAnimation(GameManager gameManager)
    {
        ClearAllCoinTween();
        allCoinIns.ForEach((t)=> { Destroy(t); });
        allCoinIns.Clear();
        for (int i = 0; i < spawnCoinCount; i++)
        {
            SpawnSingleCoin(i);
        }


        var handler = YooAsset.YooAssets.LoadAssetAsync<GameObject>("ExpPrefab");
        yield return handler;

        //goExp = Instantiate(Resources.Load("Prefab/ExpPrefab")) as GameObject;
        for (int i = 0; i < 100; i++)
        {
            var goExp = Instantiate(handler.AssetObject) as GameObject;
            goExp.transform.position = transform.position;
            //.position + new Vector3(Random.Range(-10f, 10f), 0f, Random.Range(-10f, 10f))
            goExp.transform.DOMove(goExp.transform.position + new Vector3(Random.Range(-10f, 10f), 0f, Random.Range(-10f, 10f)),0.3f);

            goExp.transform.SetParent(gameManager.transform);
            yield return new WaitForSeconds(0.017f);
        }

        EventMgr.Instance.Emit("CollectExps", null);

        while (true) {
            yield return 1;
            var tmp = allCoinIns.Find((t) => { return t != null; });
            if (tmp == null) {
                break;
            }
        }
        print("动画结束");
    }

    /// <summary>
    /// 单个金币完整动画：从自身本地(0,0,0)炸开 → 落地弹跳 → 飞向目标
    /// </summary>
    private void SpawnSingleCoin(int index)
    {
        // ========== 改动核心：统一在挂载物体本地原点生成 ==========
        Vector3 spawnLocalZero = Vector3.zero;
        GameObject coin = Instantiate(coinPrefab, transform.position, Quaternion.identity);
        Transform coinTrans = coin.transform;

        // 随机散开的地面落点
        float randomX = Random.Range(-explodeRadius, explodeRadius);
        float randomZ = Random.Range(-explodeRadius, explodeRadius);
        Vector3 landPos = new Vector3(transform.position.x + randomX, groundY, transform.position.z + randomZ);
        // 炸开最高点位置
        Vector3 peakPos = new Vector3(transform.position.x + randomX, groundY + explodeHeight, transform.position.z + randomZ);

        Sequence coinSeq = DOTween.Sequence();
        allCoinTweens.Add(coinSeq);

        // 1. 从原点向外飞到最高点（炸开效果）
        coinSeq.Append(coinTrans.DOMove(peakPos, 0.25f).SetEase(Ease.OutQuad));

        // 2. 从高点下落至地面
        coinSeq.Append(coinTrans.DOMoveY(groundY, singleBounceDuration).SetEase(Ease.InQuad));

        // 3. 连续弹跳
        Vector3 bouncePeak = new Vector3(0, explodeHeight * bounceScaleFactor, 0);
        for (int b = 0; b < bounceCount; b++)
        {
            coinSeq.Append(coinTrans.DOMove(landPos + bouncePeak, singleBounceDuration * 0.6f).SetEase(Ease.OutSine));
            bouncePeak *= bounceScaleFactor;
            coinSeq.Append(coinTrans.DOMove(landPos, singleBounceDuration * 0.6f).SetEase(Ease.InSine));
        }

        // 4. 落地停顿延迟
        coinSeq.AppendInterval(delayBeforeFly);

        // 5. 飞向可移动目标，X/Z速度差异化
        /*
        float distX = Mathf.Abs(coinTrans.position.x - collectTarget.position.x);
        float distZ = Mathf.Abs(coinTrans.position.z - collectTarget.position.z);
        float timeX = distX / flyXSpeed;
        float timeZ = distZ / flyZSpeed;

        float flyDuration = (timeX + timeZ) / 2f + Random.Range(-flyTimeRandomOffset, flyTimeRandomOffset);
        flyDuration = Mathf.Max(flyDuration, 0.1f);

        Tween flyTween = coinTrans.DOMove(collectTarget.position, flyDuration)
            .SetEase(Ease.InOutQuad)
            .OnComplete(() => Destroy(coin));

        coinSeq.Append(flyTween);*/
        coinSeq.onComplete = () =>
        {
            var fc = coin.AddComponent<FightChestCoin>();
            fc.target = collectTarget;
        };

        allCoinIns.Add(coin);
    }

    /// <summary>
    /// 清空所有动画与金币
    /// </summary>
    public void ClearAllCoinTween()
    {
        foreach (var tween in allCoinTweens)
        {
            if (tween != null && tween.IsActive())
                tween.Kill();
        }
        allCoinTweens.Clear();

        GameObject[] allCoins = GameObject.FindGameObjectsWithTag("Coin");
        foreach (var c in allCoins)
            Destroy(c);
    }

    private void OnDestroy()
    {
        ClearAllCoinTween();
    }

    [ContextMenu("测试金币掉落动画")]
    private void TestPlay()
    {
        if (collectTarget == null)
        {
            Debug.LogError("请赋值收集目标物体！");
            return;
        }
        if (coinPrefab == null)
        {
            Debug.LogError("请拖拽金币预制体！");
            return;
        }
        //StartCoroutine(StartCoinAnimation());
    }

    // 备用快捷键测试，运行按T触发
    private void Update()
    {
        /*if (Input.GetKeyDown(KeyCode.T))
        {
            StartCoinAnimation();
        }*/
    }
}
