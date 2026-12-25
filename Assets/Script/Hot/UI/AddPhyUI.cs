using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AddPhyUI : MonoBehaviour
{

    public TMPro.TextMeshProUGUI txtLeftTime;
    public Button btnAD;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        txtLeftTime.text = "可用次数："+(ConstData.MAX_AD_PHY_TIME - UserDataExtra.Instance().userPhysic.adTime);
        btnAD.interactable = (ConstData.MAX_AD_PHY_TIME - UserDataExtra.Instance().userPhysic.adTime) > 0;
    }

    public void OnAdClick() {
        ADManager.WatchAD(() => {
            SocketDelegate.Instance.SendAck(GameOP.C2S_AD_PHYSIC, null, (data) => {
                RewardDisplayUI.ShowDropRewards(data,()=> { 
                
                });
            }, (msg) => {
                ToastUI.ShowMessage(msg);
            });
        }, () => { });
    }
}
