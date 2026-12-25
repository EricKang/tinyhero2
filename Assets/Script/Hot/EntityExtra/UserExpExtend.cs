using cfg;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class UserExpExtend  
{


    //获取当前升级进度条
    public static float GetLvUpPercent(this UserExp userExp)
    {
        PlayLv lvCfg = LoadingTable.Instance().Table.TablePlayLv.DataMap[(int)userExp.lv];
        return userExp.exp / (lvCfg.RequiredExperience * 1.0f);

        //return (int)userUnit.lv;

    }
}
