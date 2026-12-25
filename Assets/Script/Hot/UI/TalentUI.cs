using cfg;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TalentUI : MonoBehaviour
{
    public ListGridTableView tableView;
    public GameObject talentPrefab;
    public TMPro.TextMeshProUGUI txtCurrent;
    List<Talent> data;
    public Transform content;
    public GameObject bgSplit;

    public TalentDescrFrame talentDescrFrame;
    // Start is called before the first frame update
    void Start()
    {
        talentDescrFrame.gameObject.SetActive(false);
        data = LoadingTable.Instance().Table.TableTalent.DataList;

        tableView.heightFunc = () =>
        {
            return 250;
        };
        tableView.countFunc = ()=> {
            return data.Count + 2;
        };
        tableView.prefabFunc = (idx) =>
        {
            return  (talentPrefab);
        };
        tableView.onShow = (go,idx) => {
            //go.SetActive(true);
            if (idx >= data.Count)
            {

                var txt = go.GetComponentInChildren<TMPro.TextMeshProUGUI>();
                txt.text = "凑数层";
                go.transform.Find("currentTransform").gameObject.SetActive(false);//.GetComponentInChildren<TalengTag>(true).gameObject.SetActive(false);

                go.transform.Find("currentTransform").gameObject.GetComponent<TalengTag>().enabled = false;
            }
            else {
                //idx = idx - 2;
                //Debug.LogError("idx:"+ idx);
                var txt = go.GetComponentInChildren<TMPro.TextMeshProUGUI>();
                txt.text = data[idx].Name + "+"+data[idx].Num + "  "+ data[idx].Id;

                var btn = go.transform.Find("btnActive").GetComponentInChildren<Button>();
                btn.onClick.RemoveAllListeners();
                btn.onClick.AddListener(()=> {
                    /*
                    SocketDelegate.Instance.SendAck(GameOP.C2S_TALENT_CLICK,null, (data) => { }, (msg) => { 
                    
                    });*/
                    talentDescrFrame.transform.position = btn.transform.position;
                    talentDescrFrame.gameObject.SetActive(true);
                    talentDescrFrame.InitData(data[idx]);
                });

                bool isCurrent = UserDataExtra.Instance().userTalent.talent == data[idx].Id;// - 1;
                //btn.interactable = isCurrent;
                //go.GetComponentInChildren<TalengTag>(true).gameObject.SetActive(isCurrent);
                go.transform.Find("currentTransform").gameObject.SetActive(isCurrent);
                go.transform.Find("currentTransform").gameObject.GetComponent<TalengTag>().enabled = isCurrent;
                //go.transform.Find("btnActive").GetComponent<Button>();
                TalentNode talentNode = go.GetComponent<TalentNode>();
                if (UserDataExtra.Instance().userTalent.talent >= data[idx].Id )//- 1)
                {
                    talentNode.SetColor(true);
                }
                else {
                    talentNode.SetColor(false);
                }
                go.GetComponentInChildren<AsyncImage>().ResetSpriteWithName("attr" + data[idx].Attrs);
                go.transform.Find("LvUp").gameObject.SetActive(UserDataExtra.Instance().userTalent.talent + 1 == data[idx].Id);
                if (UserDataExtra.Instance().userTalent.talent + 1 == data[idx].Id) {
                    
                }
                //go.transform.Find("nodeCurrent").gameObject.SetActive(isCurrent);
                //go.transform.Find("imgBGColor").gameObject.SetActive(data[idx].Id <= UserDataExtra.Instance().userTalent.talent + 1);
            }
            
        };

        tableView.ReloadData();
        int focus = (int)UserDataExtra.Instance().userTalent.talent - 2;
        focus = focus < 0 ? 0 : focus;
        tableView.ScrollToCellAt(focus, duration:0f);
        //tableView

        EventMgr.Instance.AddListener("OnUserTalentUpdate", OnTalentUpdate);
    }
    public   T FindFirstActiveEnabledComponent<T>(Transform parent) where T : MonoBehaviour
    {
        // 遍历自身+全部子物体（深度遍历）
        T[] allComps = parent.GetComponentsInChildren<T>(includeInactive: true);
        foreach (T comp in allComps)
        {
            // 判断物体在层级中激活 + 组件开启
            if (comp.gameObject.activeInHierarchy && comp.enabled)
            {
                return comp;
            }
        }
        return null;
    }

    void RefreshTagPos() {
        TalengTag talengTag = FindFirstActiveEnabledComponent<TalengTag>(content);// content.GetComponentInChildren<TalengTag>(true);
        if (talengTag != null)
        {
            bgSplit.transform.position = talengTag.transform.position;
        }
    }
    private void LateUpdate()
    {
        RefreshTagPos();
    }
    void OnTalentUpdate(string code,object data) { 
        
        tableView.RefreshAllLoadedCells();

    }

    // Update is called once per frame
    void Update()
    {
        txtCurrent.text = "天赋：" + UserDataExtra.Instance().userTalent.talent;

        RefreshTagPos();
    }
    private void OnDestroy()
    {

        EventMgr.Instance.RemoveListener("OnUserTalentUpdate", OnTalentUpdate);
    }
}
