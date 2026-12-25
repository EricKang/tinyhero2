using SuperScrollView;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ArchMissionUI : MonoBehaviour
{
    public LoopGridView loopGridView;
    private List<UserMission> userMissions;

    // Start is called before the first frame update
    void Start()
    {
        RefreshMissionList();
        loopGridView.InitGridView(userMissions.Count, OnGetItemByRowColumn);

        OnMissionUpdate(null, null);

        EventMgr.Instance.AddListener("OnMissionMsg", OnMissionUpdate);
    }
    private void OnEnable()
    {
        //OnMissionUpdate(null,null);
    }
    void OnMissionUpdate(string _, object data)
    { 

        RefreshMissionList();
        loopGridView.RefreshAllShownItem();
         

    }
    LoopGridViewItem OnGetItemByRowColumn(LoopGridView gridView, int index, int row, int column)
    {

        if (index < 0)
        {
            return null;
        }
        //UserMission userMission = userMissions[index];

        //MissionItem
        //LoopGridViewItem item = gridView.NewListViewItem("ArchMissionNode");
        LoopGridViewItem item = gridView.NewListViewItem("ArchMissionNode");

        item.GetComponent<MissionNode>().InitData(userMissions[index]);


        return item;

    }
    void RefreshMissionList()
    {
        //userMissions = UserDataExtra.Instance().userMissionList.FindAll((t) => { return t.state <= 1 && t.GetCfg().Type == missionType; });
        userMissions = UserDataExtra.Instance().userMissionList.FindAll((t) => {
            return t.GetCfg().Type == 1;

        });
        // LINQ 一行排序，无额外循环，性能够用
        userMissions = userMissions
            .OrderByDescending(m => m.state == 1)  // state=1 优先
            .ThenBy(m => m.state == 2)             // state=2 放末尾
            .ThenByDescending(m => m.state == 0 ? m.num : int.MinValue) // state0按num降序
            .ToList();
    }
    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnDestroy()
    {
        EventMgr.Instance.RemoveListener("OnMissionMsg", OnMissionUpdate);

    }
}
