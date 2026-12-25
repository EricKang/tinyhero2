using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SkillPanelNode : MonoBehaviour
{

    public TMPro.TextMeshProUGUI txtSkillName;

    public TMPro.TextMeshProUGUI txtLv;

    public Image[] gradleImages;

    public Image skillImg;

    private SkillBase skillBase;

    

    public void InitWithSkillBase(SkillBase skillBase) {
        this.skillBase = skillBase;

        if (skillBase.skillCfg != null) {
            if (!string.IsNullOrEmpty(skillBase.skillCfg.icon)) {
                skillImg.GetComponent<AsyncImage>().ResetSpriteWithName(skillBase.skillCfg.icon);
            }
            /*if(skillBase.skillCfg.skillSprite != null)
                skillImg.sprite = skillBase.skillCfg.skillSprite;*/
        }
        //txtSkillName.text = skillBase.name;
        RefreshSkillInfo();
    }

    void RefreshSkillInfo() {
        if (skillBase == null) return;
        txtLv.text = skillBase.lv.ToString();


        Color color = Color.white;
        if (skillBase.lv >= 2)
        {
            color = new Color(0.342396f, 0.3176471f, 0.945098f);
        }
        if (skillBase.lv >= 3)
        {
            color = new Color(0.9326002f, 0.3159488f, 0.9433962f);
        }
        if (skillBase.lv >= 4)
        {
            color = new Color(1f, 0.7179646f, 0.33f);
        }
        foreach (var img in gradleImages)
        {
            img.color = color;
        }

    }

    void OnRefreshLvInfo(string eventName,object obj) {
        RefreshSkillInfo();
    }

    // Start is called before the first frame update
    void Start()
    {
        EventMgr.Instance.AddListener("RefreshLvInfo", OnRefreshLvInfo);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnDestroy()
    {

        EventMgr.Instance.RemoveListener("RefreshLvInfo", OnRefreshLvInfo);
    }
}
