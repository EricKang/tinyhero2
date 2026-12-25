using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class UserPhysicExtends 
{

    public static PhysicInfo GetPhysicInfo(this UserPhysic userPhysic)
    {

        long timestamp = UserDataExtra.Instance().GetServerTime();

        int physic = (int)userPhysic.physic;
        long physicTime = userPhysic.physicTime;


        int maxPhysic = 100;

        if (physic >= maxPhysic)
        {
            PhysicInfo phinfo = new PhysicInfo();
            phinfo.physic = physic;
            phinfo.physicTime = timestamp;
            return phinfo;
        }
        long costTime = timestamp - physicTime;
        if (costTime < 0)
        {
            //throw new BaseException("计算错误");
        }
        int resumeTime = 60;
        int addPhysic = (int)(costTime / resumeTime);
        int lessPhysic = (maxPhysic - physic);
        int afterPhysic = 0;
        long afterPhysicTime = timestamp;
        if (addPhysic >= lessPhysic)
        {
            // 体力自然恢复不能超过最大值
            afterPhysic = maxPhysic;
        }
        else
        {
            // 体力没满的情况下，返还未增加体力的时间
            afterPhysic = physic + addPhysic;
            afterPhysicTime -= costTime % resumeTime;
        }
        PhysicInfo physicInfo = new PhysicInfo();
        physicInfo.physic = afterPhysic;
        physicInfo.physicTime = afterPhysicTime;


        //cfg.Food foodCfg = LoadingTable.Instance().Table.TableFood.DataMap[(int)userFood.fid];
        //return foodCfg;
        return physicInfo;
    }

    public static int GetPhysicInfoLeftTime(this UserPhysic userPhysic)
    {

        PhysicInfo physicInfo = userPhysic.GetPhysicInfo();
        if (physicInfo.physic >= 35)
        {
            return 0;
        }
        else
        {

            long timestamp = UserDataExtra.Instance().GetServerTime();

            int costTime = (int)(timestamp - physicInfo.physicTime);

            return 60 - costTime;

        }

        //return 0;
    }
}
