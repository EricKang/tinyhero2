using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class QuickIdleUI : MonoBehaviour
{

    public CommonRewardNode rewardNode;
    public Transform rewardParent;
    public Button getBtn;
    public TMPro.TextMeshProUGUI txtLeftTime;

    private List<GameObject> rewardList;
    // Start is called before the first frame update
    void Start()
    {
        rewardList = new List<GameObject>();
        //
        Refresh();
    }
    void Refresh() {

        List<List<int>> rewards = UserDataExtra.Instance().userIdleInfo.GetIdleRewards(300*60);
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
        getBtn.interactable = ConstData.MAX_IDLE_PHY_EXCHANGE_TIME > UserDataExtra.Instance().userIdleInfo.phyGet ;
        txtLeftTime.text = "可用次数："+(ConstData.MAX_IDLE_PHY_EXCHANGE_TIME - UserDataExtra.Instance().userIdleInfo.phyGet);
    }
    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnGetClick() {
        SocketDelegate.Instance.SendAck(GameOP.C2S_GET_IDLE_REWARD, new Hashtable() { { "withPhy",1} }, (data) => {

            RewardDisplayUI.ShowDropRewards(data, () => {

                Refresh();
            });
        }, (msg) => {
            ToastUI.ShowMessage(msg);
        });
    }

}
