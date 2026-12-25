using DG.Tweening;
using GamePlay;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class GameWinUI : MonoBehaviour
{
    public Transform dropItemParent;
    public CommonRewardNode rwPrefab;

    public TMPro.TextMeshProUGUI txtKills;
    public TMPro.TextMeshProUGUI txtTime;

    public UnityAction onConfirmAction;

    public GameObject doubleButton;
    DropData cachData;
    // Start is called before the first frame update
    void Start()
    {
        doubleButton.transform.DOScale(new Vector3(1.1f, 1.1f, 1.1f), 0.3f).SetLoops(-1, LoopType.Yoyo);

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void InitData(DropData dropData,GameManager gameManager) {
        cachData = dropData;
        txtKills.text = "击杀：" + gameManager.KilledEnemys();
        //txtTime.text = ""; Mathf.Ceil(gameManager.GameTime())
        txtTime.text = SecondsToMMSS(gameManager.GameTime());
        //DropData dropData = null;
        foreach (var key in dropData.items.Keys)
        { 
            int count = dropData.items[key];
            if (count > 0) {
                GameObject goNewRw = Instantiate(rwPrefab.gameObject);

                goNewRw.SetActive(true);

                goNewRw.transform.SetParent(dropItemParent, false);


                int itemId = int.Parse(key);

                CommonRewardNode commonRewardNodeCMP = goNewRw.GetComponent<CommonRewardNode>();

                commonRewardNodeCMP.InitWithData(itemId, count);
            }
            
        }
        rwPrefab.gameObject.SetActive(false);
    }
    public   string SecondsToMMSS(float totalSeconds)
    {
        // 向下取整总秒数
        int sec = Mathf.FloorToInt(totalSeconds);
        // 计算分钟
        int minute = sec / 60;
        // 剩余秒数
        int second = sec % 60;

        // D2 不足两位自动补0
        return $"{minute:D2}:{second:D2}";
    }
    public void OnConfirmClick() {
        if (onConfirmAction == null)
            return;
        RewardDisplayUI.ShowDropRewards(cachData, () =>
        {

            var tmp = onConfirmAction;
            onConfirmAction = null;
            tmp();
            //onConfirmAction();
        });
        
    }

    //双倍
    public void OnDoubleConfirmClick() {
        if (onConfirmAction == null)
            return;
        ADManager.WatchAD(() => {
            SocketDelegate.Instance.SendAck(GameOP.C2S_DOUBLE_REWARD, null, (data) => {
                DropData dropData = new DropData();
                dropData.items = new Dictionary<string, int>();
                foreach (var key in cachData.items.Keys)
                {
                    //cachData.items[key] = cachData.items[key] * 2;
                    dropData.items.Add(key, cachData.items[key] * 2);
                }
                RewardDisplayUI.ShowDropRewards(dropData, () =>
                {
                    var tmp = onConfirmAction;
                    onConfirmAction = null;
                    tmp();
                    //onConfirmAction();
                });
            }, (msg) =>
            {
                
            });
        }, () =>
        {

        });
        

        
    }
}
