using cfg;
using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RedNote : MonoBehaviour
{

    public enum RedType { 
        MainMission = 1,//主界面任务按钮
        MissionTab = 2,//任务tab
        MainIdle = 3,
        MainEquip = 4,
        MainTalent = 5,
    }

    public RedType redType = RedType.MainMission;

    public GameObject goNode;

    [ShowIf("@this.redType == RedType.MissionTab")]
    public int missionType = 1;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (goNode == null)
            return;
        if (redType == RedType.MainMission)
        {
            var userMission = UserDataExtra.Instance().userMissionList.Find((t) =>
            {
                return t.state == 1;
            });
            goNode.SetActive(userMission != null);
        }
        else if (redType == RedType.MissionTab)
        {
            var userMission = UserDataExtra.Instance().userMissionList.Find((t) =>
            {
                return t.state == 1 && t.GetCfg().Type == missionType;
            });
            goNode.SetActive(userMission != null);
        }
        else if (redType == RedType.MainIdle)
        {
            //UserDataExtra.Instance().userIdleInfo.GetIdleTime() > 60
            goNode.SetActive(UserDataExtra.Instance().userIdleInfo.GetIdleTime() > 60);
        }
        else if (redType == RedType.MainEquip)
        {
            //MainEquip

            goNode.SetActive(false);
            for (int i = 0; i < 6; i++)
            {
                Equip nextCfg = UserDataExtra.Instance().userEquip.GetNextLvCfg(i);
                if (nextCfg != null)
                {
                    List<List<int>> reqList = new List<List<int>>();
                    reqList.Add(new List<int>() { ConstData.ITEM_YUANBAO, nextCfg.ReqCount });
                    if (nextCfg.UpgradeReq.Count < 0)
                    {
                        reqList.Add(nextCfg.UpgradeReq);
                    }
                    if (UserDataExtra.Instance().IsMoneyEnough(reqList))
                    {
                        goNode.SetActive(true);
                        break;
                        //goLvUp.gameObject.SetActive(true);
                    }
                    else
                    {
                        //goLvUp.gameObject.SetActive(false);
                    }
                }
                else
                {
                    //goLvUp.gameObject.SetActive(false);
                }
            }


        }
        else if (redType == RedType.MainTalent) {
            //TalentUI
            Talent talentCfg = LoadingTable.Instance().Table.TableTalent.DataList.Find((t) => {
                return t.Id == UserDataExtra.Instance().userTalent.talent + 1;
            });
            if (talentCfg != null && UserDataExtra.Instance().ItemCount(ConstData.ITEM_YUANBAO) >= talentCfg.ReqCount)
            {

                goNode.SetActive(true);
            }
            else {
                goNode.SetActive(false);
            }
            /*
            TalentNode talentNode = go.GetComponent<TalentNode>();
            if (UserDataExtra.Instance().userTalent.talent >= data[idx].Id)//- 1)
            {
                talentNode.SetColor(true);
            }*/
        }
    }
}
