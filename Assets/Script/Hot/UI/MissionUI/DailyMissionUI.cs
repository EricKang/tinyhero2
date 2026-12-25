using SuperScrollView;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class DailyMissionUI : MonoBehaviour
{

    public LoopGridView loopGridView;

    public TMPro.TextMeshProUGUI txtScore;

    private List<UserMission> userMissions;

    public List<MissionChestRewardNode> missionChestRewardNodes;
    public Image imgGreen;
    public RectTransform rectRewardParent;
    public GameObject chestGO;
    private int missionType = 2;
    // Start is called before the first frame update
    void Start()
    {
        RefreshMissionList();

        loopGridView.InitGridView(userMissions.Count, OnGetItemByRowColumn);
        //loopGridView.RefreshAllShownItem();

        EventMgr.Instance.AddListener("OnMissionMsg", OnMissionUpdate);
        EventMgr.Instance.AddListener("OnUserMissionStateUpdate", OnMissionUpdate);

        OnMissionUpdate(null,null);
    }

    public void SwitchType(int _type) {
        missionType = _type;
        if (_type == 1)
        {
            rectRewardParent.anchoredPosition = new Vector2(0f, 5.1475f);
            rectRewardParent.sizeDelta = new Vector2(rectRewardParent.sizeDelta.x, 943.01f);
            chestGO.SetActive(false);
            //loopGridView.UpdatemItemSizeWithPadding(new Vector2(loopGridView.ItemSizeWithPadding.x, 20f + 211.35f));
        }
        else {

            rectRewardParent.anchoredPosition = new Vector2(0f, -98.37f);
            rectRewardParent.sizeDelta = new Vector2(rectRewardParent.sizeDelta.x, 736f);
            chestGO.SetActive(true);
            //loopGridView.UpdatemItemSizeWithPadding(new Vector2(loopGridView.ItemSizeWithPadding.x, 20f + 154.8f));

            
        }

        OnMissionUpdate(null, null);
    }
    private void OnEnable()
    {
        //OnMissionUpdate(null, null);
    }
    void OnMissionUpdate(string _,object data)
    {
        txtScore.text = UserDataExtra.Instance().userMissionState.dailyScore.ToString();
        int max = 100;
        LoadingTable.Instance().Table.TableMissionState.DataList.ForEach((t) => {
            if (t.Type == missionType) {
                max = max < t.Score ? t.Score : max;
            }
        });
        missionChestRewardNodes.ForEach((t) => {

            t.InitData( LoadingTable.Instance().Table.TableMissionState.DataList.Find((t2)=> {
                //return t2.
                return t2.UniId == t.rewardId;
            }) );
            
        });

        RefreshMissionList();
        loopGridView.SetListItemCount( userMissions.Count, true);
        loopGridView.RefreshAllShownItem();

        float pct = (UserDataExtra.Instance().userMissionState.dailyScore*1.0f ) / max;
        pct = Mathf.Min(pct,1f);
        imgGreen.transform.localScale = new Vector3(pct, 1,1);

    }
    void RefreshMissionList()
    {
        //userMissions = UserDataExtra.Instance().userMissionList.FindAll((t) => { return t.state <= 1 && t.GetCfg().Type == missionType; });
        userMissions = UserDataExtra.Instance().userMissionList.FindAll((t) => {
            return t.GetCfg().Type == missionType; 
        
        });
        // LINQ 一行排序，无额外循环，性能够用
        userMissions = userMissions
            .OrderByDescending(m => m.state == 1)  // state=1 优先
            .ThenBy(m => m.state == 2)             // state=2 放末尾
            .ThenByDescending(m => m.state == 0 ? m.num : int.MinValue) // state0按num降序
            .ToList();

    }
    LoopGridViewItem OnGetItemByRowColumn(LoopGridView gridView, int index, int row, int column)
    {

        if (index < 0)
        {
            return null;
        }
        //UserMission userMission = userMissions[index];

        //MissionItem
        string missionNodeStr = this.missionType == 2 ? "MissionNode" : "MissionNode";
        LoopGridViewItem item = gridView.NewListViewItem(missionNodeStr);

        item.GetComponent<MissionNode>().InitData(userMissions[index]);


        return item;

    }
    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnDestroy()
    {

        EventMgr.Instance.RemoveListener("OnUserMissionStateUpdate", OnMissionUpdate);
        EventMgr.Instance.RemoveListener("OnMissionMsg", OnMissionUpdate);
    }
}
