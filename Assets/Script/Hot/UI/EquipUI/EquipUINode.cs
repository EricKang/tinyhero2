using cfg;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using DG.Tweening;

public class EquipUINode : MonoBehaviour
{

    public Color[] gradeColor;
    public List<Image> imgBG;
    public int listenerId = 0;
    public GameObject lightNode;
    public TMPro.TextMeshProUGUI txtLv;
    public UnityAction<EquipUINode> onClickAction;

    public GameObject goLvUp;
    public GameObject goLvUpEffect;
    int oldLv = 0;
    // Start is called before the first frame update
    void Start()
    {
        goLvUpEffect.SetActive(false);
        oldLv = UserDataExtra.Instance().userEquip.GetLvWithPos(listenerId);
        Refresh(null,null);

        EventMgr.Instance.AddListener("OnUserEquipUpdate", Refresh);
        
        goLvUp.GetComponent<RectTransform>().DOLocalMoveY(20, 0.5f).SetLoops(-1, LoopType.Yoyo);
    }

    public void SetSelected(bool isSel) {

        lightNode.SetActive(isSel);

    }
    /*
    IEnumerator PlayLvUpEffect() {
        goLvUpEffect.SetActive(false);
        goLvUpEffect.SetActive(true);
        yield return new WaitForSeconds(2f);
    }*/

    void Refresh(string _ ,object data) {

        int lv = UserDataExtra.Instance().userEquip.GetLvWithPos(listenerId);
        if (oldLv < lv) {

            oldLv = lv;
            goLvUpEffect.SetActive(false);
            goLvUpEffect.SetActive(true);
            txtLv.transform.DOScale(new Vector3(1.05f, 1.05f, 1.05f), 0.1f).onComplete = () =>
            {
                txtLv.transform.DOScale(new Vector3(1.0f, 1.0f, 1.0f), 0.1f);
            };
        }
        txtLv.text = "+"+lv;

        imgBG.ForEach((t)=> {
            int idx = (int)(lv / 10);
            t.color = gradeColor[idx];
        });

        //goLvUp next
        Equip nextCfg = UserDataExtra.Instance().userEquip.GetNextLvCfg(listenerId);
        if (nextCfg != null)
        {
            List<List<int>> reqList = new List<List<int>>();
            reqList.Add(new List<int>() { ConstData.ITEM_YUANBAO, nextCfg.ReqCount });
            if (nextCfg.UpgradeReq.Count < 0) {
                reqList.Add(nextCfg.UpgradeReq);
            }
            if (UserDataExtra.Instance().IsMoneyEnough(reqList))
            {
                goLvUp.gameObject.SetActive(true);
            }
            else {
                goLvUp.gameObject.SetActive(false);
            }
        }
        else {
            goLvUp.gameObject.SetActive(false);
        }
    }
    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnEquipClick() {
        onClickAction(this);
    }

    private void OnDestroy()
    {

        EventMgr.Instance.RemoveListener("OnUserEquipUpdate", Refresh);
    }
}
