using cfg;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MissionChestRewardNode : MonoBehaviour
{

    public TMPro.TextMeshProUGUI txtScore;
    public Image imgChest;
    public Sprite imgClose;
    public Sprite imgOpen;
    public GameObject goEnableBG;
    public int rewardId;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void InitData(MissionState missionStateCfg) {
        goEnableBG.SetActive(false);
        imgChest.sprite = imgClose;
        //已经达成了
        if (UserDataExtra.Instance().userMissionState.dailyScore >= missionStateCfg.Score) {
            //没有领取
            if (UserDataExtra.Instance().userMissionState.GetDailyState().IndexOf(missionStateCfg.UniId) == -1)
            {
                goEnableBG.SetActive(true);
                imgChest.sprite = imgClose;
            }
            else {

                imgChest.sprite = imgOpen;
            }
        }

        txtScore.text = missionStateCfg.Score.ToString();

    }
    public void OnChestClick() {
        print("OnChestClick");

        SocketDelegate.Instance.SendAck(GameOP.C2S_MISSION_STATE_REWARD,
            new Hashtable() { { "typeId", 1 }, { "uniId", rewardId } },
            (data) => {
                RewardDisplayUI.ShowDropRewards(data,()=> { 
                
                });
            }, (msg) => {
                ToastUI.ShowMessage(msg);
            });
    }
}
