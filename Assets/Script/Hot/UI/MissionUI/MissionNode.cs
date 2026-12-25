using cfg;
using LitJson;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MissionNode : MonoBehaviour
{

    public TMPro.TextMeshProUGUI txtName;
    public TMPro.TextMeshProUGUI txtPct;
    public TMPro.TextMeshProUGUI txtScore;
    public Image imgGreen;

    public GameObject goComplete;
    public GameObject btnGet;
    public GameObject btnGoto;

    UserMission userMission;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void InitData(UserMission userMission) {

        this.userMission = userMission;
        //815.66
        Mission missionCfg = userMission.GetCfg();

        //imgGreen.rectTransform.rect.width = 815.66f* userMission.num * 1.0f / missionCfg.TargetValue;
        float pct = userMission.num * 1.0f / missionCfg.TargetValue;
        if (pct > 1.0f) {
            pct = 1.0f;
        }
        imgGreen.rectTransform.sizeDelta = new Vector2(815.66f * pct, imgGreen.rectTransform.sizeDelta.y);

        txtPct.text = userMission.num+"/"+ missionCfg.TargetValue;
        txtName.text = missionCfg.Name;
        txtScore.text = "10";

        btnGet.SetActive(false);
        goComplete.SetActive(false);
        btnGoto.SetActive(false);
        btnGet.GetComponent<Button>().interactable = true;

        if (userMission.state == 0)
        {
            if (IsEnableToGoTo(missionCfg))//; missionCfg.Target == 1
            {
                //看广告
                btnGoto.SetActive(true);
            }
            else
            {
                btnGet.SetActive(true);
                btnGet.GetComponent<Button>().interactable = false;
            }
        }
        else if (userMission.state == 1)
        {

            btnGet.SetActive(true);
            btnGet.GetComponent<Button>().interactable = true;
        }
        else {
            goComplete.SetActive(true);
        }


    }

    public void OnGetClick() {
        JsonData jsonData = new JsonData(); 
        JsonData idList = new JsonData();
        idList.Add(userMission.id);
        GameOP gameOP = GameOP.C2S_MISSION_COMPLETE; 
        jsonData["idList"] = idList;
        SocketDelegate.Instance.SendAck(gameOP,
        jsonData, (data) =>
        {
            RewardDisplayUI.ShowDropRewards(data, () => { 
                
            });
        }, (msg) => {

        });
    }

    public async void OnGoToClick() {

        //815.66
        Mission missionCfg = userMission.GetCfg();

        if (missionCfg.Target == 1)
        {
            //看广告
            ADManager.WatchAD(() =>
            {
                SocketDelegate.Instance.SendAck(GameOP.C2S_MISSION_COMPLETE_CLIENT,
                    new Hashtable() { { "target", 1 } }, (data) =>
                {

                }, (msg) =>
                {

                });
            }, () =>
            {

            });

        }
        else if (missionCfg.Target == 2)
        {

            //升级装备
            await UIManager.CreateUI<EquipUI>(null, "EquipUI");
        }
        else if (missionCfg.Target == 3)
        {
            await UIManager.CreateUI<EquipUI>(null, "EquipUI");
        }
        else if (missionCfg.Target == 6)
        {
            //类型6：巡逻获取x次
            await UIManager.CreateUI<IdleUI>(null, "IdleUI");
        }
        else if (missionCfg.Target == 8)
        {
            //类型8：看视频获得一次体力
            await UIManager.CreateUI<AddPhyUI>(null, "AddPhyUI");
        }

    }
    bool IsEnableToGoTo(Mission missionCfg)
    {
        return missionCfg.Target == 1
            || missionCfg.Target == 2
            || missionCfg.Target == 3
            || missionCfg.Target == 6
            || missionCfg.Target == 8;
    }

}
