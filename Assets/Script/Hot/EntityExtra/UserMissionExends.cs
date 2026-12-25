using cfg;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class UserMissionExends  
{

    public static Mission GetCfg(this UserMission userMission) {

        return LoadingTable.Instance().Table.TableMission.DataMap[(int)userMission.mid];
    
    }

    
}
