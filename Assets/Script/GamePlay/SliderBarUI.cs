using System.Collections;
using System.Collections.Generic;
using TTSDK;
using TTSDK.UNBridgeLib.LitJson;
using UnityEngine;
using UnityEngine.Events;

public class SliderBarUI : MonoBehaviour
{

    public UnityAction onClose;

    public TMPro.TextMeshProUGUI txtBtn;

    // Start is called before the first frame update
    void Start()
    {
        //SetRewardComplete()
        Update();
    }

    // Update is called once per frame
    void Update()
    {
        //txtBtn.text = SDKManager.Instance().rewardState == 1 ? "领取技能" : "去侧边栏";
        txtBtn.text = UserDataExtra.Instance().userRes.adTime == 1 ? "领取奖励" : "去侧边栏";
        //UserDataExtra.Instance().userRes.adTime == 0
    }

    public void OnGetClick() {

        Debug.Log("OnGetClick state:"+ SDKManager.Instance().rewardState);
        /*
        if (SDKManager.Instance().rewardState == 0) {
            var data = new JsonData
            {
                ["scene"] = "sidebar"
            };
            TT.NavigateToScene(data, () =>
            {
                Debug.Log("navigate to scene success");
            }, () =>
            {
                Debug.Log("navigate to scene complete");
            }, (errCode, errMsg) =>
            {
                Debug.Log($"navigate to scene error, errCode:{errCode}, errMsg:{errMsg}");
            });
        }
        else
        {


            if(UserDataExtra.Instance().userRes.adTime == 2){
                OnCloseClick();
            }

            //SDKManager.Instance().SetRewardComplete();
            //OnCloseClick();
        }
        */
        if (UserDataExtra.Instance().userRes.adTime == 0)
        {
            var data = new JsonData
            {
                ["scene"] = "sidebar"
            };
            TT.NavigateToScene(data, () =>
            {
                Debug.Log("navigate to scene success");

                SocketDelegate.Instance.SendAck(GameOP.C2S_LEFT_BAR, null, (data) =>
                {

                }, (msg) =>
                {

                });
            }, () =>
            {
                Debug.Log("navigate to scene complete");
            }, (errCode, errMsg) =>
            {
                Debug.Log($"navigate to scene error, errCode:{errCode}, errMsg:{errMsg}");
            });
        }
        else {

            SocketDelegate.Instance.SendAck(GameOP.C2S_LEFT_BAR, null, (data) =>
            {
                RewardDisplayUI.ShowDropRewards(data,()=> {
                    OnCloseClick();
                });
            }, (msg) =>
            {

            });
        }


    }

    public void OnCloseClick() {
        gameObject.SetActive(false);
        //onClose();
    }

}
