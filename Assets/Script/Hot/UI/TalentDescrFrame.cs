using cfg;
using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TalentDescrFrame : MonoBehaviour
{

    public GameObject btnUpgrad;
    public TMPro.TextMeshProUGUI txtInfo;
    public TMPro.TextMeshProUGUI txtCost;
    // Start is called before the first frame update
    void Start()
    {
        
    }
    private void OnEnable()
    {
        transform.localScale = new Vector3(1.2f, 1.2f, 1f);
        transform.DOScale(new Vector3(1f, 1f, 1f), 0.3f).SetEase(Ease.OutBounce);
    }
    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnCloseClick() {
        gameObject.SetActive(false);
    }
    public void InitData(Talent talentCfg) {
        if (talentCfg.Id == UserDataExtra.Instance().userTalent.talent + 1)
        {
            btnUpgrad.SetActive(true);
        }
        else {
            btnUpgrad.SetActive(false);
        }
        txtInfo.text = talentCfg.Name + "+" + talentCfg.Num;
        txtCost.text = "x"+talentCfg.ReqCount;
    }

    public void OnUpgradeClick() {
        SocketDelegate.Instance.SendAck(GameOP.C2S_TALENT_CLICK, null, (data) => {
            gameObject.SetActive(false);
        }, (msg) => {
            ToastUI.ShowMessage(msg);
        });
    }
}
