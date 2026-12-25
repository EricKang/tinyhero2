using cfg;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EquipUI : MonoBehaviour
{

    public GameObject heroPrefab;

    public RawImage rawImage;

    private GameObject heroGO;
    RenderTexture rt;

    public List<EquipUINode> equipUINodes;

    private EquipUINode current;

    public TMPro.TextMeshProUGUI txtCost;
    public TMPro.TextMeshProUGUI txtAttr;

    public CommonRewardNode currentRewardNode;

    // Start is called before the first frame update
    void Start()
    {

        heroGO = Instantiate(heroPrefab);
        Camera camera = heroGO.GetComponentInChildren<Camera>();

        rt = RenderTexture.GetTemporary((int)rawImage.rectTransform.rect.width, (int)rawImage.rectTransform.rect.height);
        camera.targetTexture = rt;
        rawImage.texture = rt;


        equipUINodes.ForEach((t) => {

            t.onClickAction = OnEquipNodeClick;
        });

        EventMgr.Instance.AddListener("OnUserEquipUpdate", RefreshCurrent);
        OnEquipNodeClick(equipUINodes[0]);
    }

    void OnEquipNodeClick(EquipUINode equipNode) {

        //equipUINodes

        equipUINodes.ForEach((t) =>
        {
            t.SetSelected(t == equipNode);
        });

        current = equipNode;

        RefreshCurrent(null,null);
    }

    void RefreshCurrent(string _,object data) {

        Equip equipNextCfg = UserDataExtra.Instance().userEquip.GetNextLvCfg(current.listenerId);
        Equip equipCfg = UserDataExtra.Instance().userEquip.GetLvCfg(current.listenerId);
        string attr = "攻击力";
        switch (equipCfg.Attrs)
        {
            case 1:
                break;
            case 2:
                attr = "防御力";
                break;
            case 3:
                attr = "血量";
                break;
            case 4:
                attr = "加血";
                break;
        }
        txtAttr.text = attr + " +" +equipCfg.Num;

        if (equipNextCfg != null)
        {
            txtCost.text = FormatNumber(UserDataExtra.Instance().ItemCount(ConstData.ITEM_YUANBAO))+"/" + FormatNumber(equipNextCfg.ReqCount);
            if (equipNextCfg.ReqCount > UserDataExtra.Instance().ItemCount(ConstData.ITEM_YUANBAO)) {
                txtCost.text = "<color=red>"+ FormatNumber(UserDataExtra.Instance().ItemCount(ConstData.ITEM_YUANBAO)) + "</color>/" + FormatNumber(equipNextCfg.ReqCount);
            }

            if (equipNextCfg.UpgradeReq.Count > 0)
            {
                //UserDataExtra.Instance().ItemCount(itemId)
                currentRewardNode.transform.parent.gameObject.SetActive(true);
                currentRewardNode.InitWithData(equipNextCfg.UpgradeReq[0], equipNextCfg.UpgradeReq[1],true);
            }
            else
            {
                currentRewardNode.transform.parent.gameObject.SetActive(false);
            }
        }
        else
        {
            txtCost.text = "已满级";
            //currentRewardNode.gameObject.SetActive(false);
            currentRewardNode.transform.parent.gameObject.SetActive(false);
        }

    }


    public string FormatNumber(long num)
    {
        if (num >= 1000000)
        {
            // 百万 m
            float value = num / 1000000f;
            return $"{value:F2}m";
        }
        else if (num >= 10000)
        {
            // 千 k
            float value = num / 1000f;
            return $"{value:F2}k";
        }
        else
        {
            // 小于1万直接输出
            return num.ToString();
        }
    }
    public void OnLvUpClick() {
        //print("OnLvUpClick");

        SocketDelegate.Instance.SendAck(GameOP.C2S_LVUP_EQUIP, new Hashtable() { { "idx", current.listenerId } }, (data) => { 
        
        }, (msg) => {
            ToastUI.ShowMessage(msg);
        });

    }
    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnDestroy()
    {
        Destroy(heroGO);

        RenderTexture.ReleaseTemporary(rt);
        EventMgr.Instance.RemoveListener("OnUserEquipUpdate", RefreshCurrent);
    }
}
