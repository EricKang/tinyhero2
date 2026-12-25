using cfg;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class IdleUI : MonoBehaviour
{

    public TMPro.TextMeshProUGUI txtCoinPerSec;
    public TMPro.TextMeshProUGUI txtExpPerSec;
    public TMPro.TextMeshProUGUI txtMaxIdleTime;
    public TMPro.TextMeshProUGUI txtIdleTime;
    public Button btnGet;
    public CommonRewardNode rewardNode;
    public Transform rewardParent;
    private List<GameObject> rewardList;
    // Start is called before the first frame update
    void Start()
    {
        rewardList = new List<GameObject>();
        RefreshItems();
        StartCoroutine(RefreshRewards());

        Update();
    }
    IEnumerator RefreshRewards() {

        while (true) {

            yield return new WaitForSeconds(30f);
            RefreshItems();
        }
    }

    void RefreshItems() {

        List<List<int>> rewards = UserDataExtra.Instance().userIdleInfo.GetIdleRewards();
        rewardList.ForEach((t) => {
            Destroy(t);
        });
        rewardList.Clear();
        rewards.ForEach((t) =>
        {
            GameObject goNewRw = Instantiate(rewardNode.gameObject);
            goNewRw.SetActive(true);
            goNewRw.transform.SetParent(rewardParent, false);
            goNewRw.GetComponent<CommonRewardNode>().InitWithData(t[0], t[1]);
            rewardList.Add(goNewRw);
        });
        rewardNode.gameObject.SetActive(false);

    }
    public   string SecondToHhMm(int totalSeconds)
    {
        // 防止负数
        int sec = Mathf.Max(totalSeconds, 0);

        // 总分钟
        int totalMin = sec / 60;
        int hour = totalMin / 60;
        int minute = totalMin % 60;

        // D2 自动补零，1→01
        return $"{hour}时{minute:D2}分钟";
    }
    // Update is called once per frame
    void Update()
    {
        btnGet.interactable = UserDataExtra.Instance().userIdleInfo.GetIdleTime() > 60;
        Stage stageCfg = LoadingTable.Instance().Table.TableStage.DataMap[(int)UserDataExtra.Instance().userStage.level];

        txtCoinPerSec.text = (stageCfg.IdleCoin * 3600) + "/小时";
        txtExpPerSec.text = (stageCfg.IdleExp * 3600) + "/小时";
        txtIdleTime.text = "巡逻时间：" + SecondToHhMm(UserDataExtra.Instance().userIdleInfo.GetIdleTime());
        txtMaxIdleTime.text = "最长巡逻" + ((int)(stageCfg.IdleMaxTime / 3600)) + "小时";

    }

    public async void OnQuickGetClick() {

        await UIManager.CreateUI<QuickIdleUI>(null, "QuickIdleUI",()=> {

            RefreshItems();
        });
    }
    public void OnGetClick() {
        SocketDelegate.Instance.SendAck(GameOP.C2S_GET_IDLE_REWARD, null, (data) => {

            RewardDisplayUI.ShowDropRewards(data,()=> {
                
                RefreshItems();
            });
        }, (msg) => {
            ToastUI.ShowMessage(msg);
        });
    }
}
