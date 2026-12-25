using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class UserIdleInfoExtend  
{

    public static List<List<int>> GetIdleRewards(this UserIdleInfo userIdleInfo,int addsec = 0) {
        var stageCfg = LoadingTable.Instance().Table.TableStage.DataMap[(int)UserDataExtra.Instance().userStage.level];
        List<List<int>> rewards = new List<List<int>>();
        int idleTime = userIdleInfo.GetIdleTime();
        if (idleTime <= 2) {
            idleTime = 2;
        }
        if (addsec != 0)
            idleTime = idleTime + addsec;

        rewards.Add(new List<int>() { ConstData.ITEM_YUANBAO, stageCfg.IdleCoin* idleTime });
        rewards.Add(new List<int>() { ConstData.ITEM_EXP, stageCfg.IdleExp * idleTime });

        int chestCount = idleTime / stageCfg.IdleChest;
        if (chestCount > 0) {
            rewards.Add(new List<int>() { stageCfg.IdleChestId , chestCount });
        }

        return rewards;
    }

    public static int GetIdleTime(this UserIdleInfo userIdleInfo) {

        long tmp = UserDataExtra.Instance().GetServerTime() - userIdleInfo.idleGetTime;
        if (tmp > userIdleInfo.GetMaxIdleTime()) {
            tmp = userIdleInfo.GetMaxIdleTime();
        }
        return (int)tmp;
    }

    public static int GetMaxIdleTime(this UserIdleInfo userIdleInfo)
    {

        var stageCfg = LoadingTable.Instance().Table.TableStage.DataMap[(int)UserDataExtra.Instance().userStage.level];

        return stageCfg.IdleMaxTime;

        /*PlayLv lvCfg = LoadingTable.Instance().Table.TablePlayLv.DataMap[(int)userExp.lv];
        return userExp.exp / (lvCfg.RequiredExperience * 1.0f);*/

        //return (int)userUnit.lv;

    }
}
