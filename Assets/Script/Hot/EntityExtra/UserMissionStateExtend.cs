using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class UserMissionStateExtend  
{


    //获取当前升级进度条
    public static List<int> GetDailyState(this UserMissionState userMissionState)
    {

        LitJson.JsonData arr = LitJson.JsonMapper.ToObject(userMissionState.dailyGet);
        List<int> tmp = new List<int>();
        for (int i = 0; i < arr.Count; i++) {
            tmp.Add(int.Parse(arr[i].ToString()));
        } 
        return tmp;
    }

    //获取当前升级进度条
    public static List<int> GetWeekState(this UserMissionState userMissionState)
    {

        LitJson.JsonData arr = LitJson.JsonMapper.ToObject(userMissionState.weekGet);
        List<int> tmp = new List<int>();
        for (int i = 0; i < arr.Count; i++)
        {
            tmp.Add(int.Parse(arr[i].ToString()));
        }
        return tmp;
    }
}
