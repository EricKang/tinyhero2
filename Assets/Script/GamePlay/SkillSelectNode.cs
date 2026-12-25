using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SkillSelectNode : MonoBehaviour
{

    public List<GameObject> selShowList;
    public List<Image> gradleImages;
    private bool isSelected = false;

    public TMPro.TextMeshProUGUI txtName;

    public TMPro.TextMeshProUGUI txtDescr;


    public TMPro.TextMeshProUGUI txtIncrease;

    private LvupSkillCfg lvupCfg;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void InitData(LvupSkillCfg lvupSkillCfg) {
        lvupCfg = lvupSkillCfg;
        txtName.text = lvupSkillCfg.name;

        txtDescr.text = lvupSkillCfg.descr;

        Color color = Color.white;
        if (lvupCfg.gradle == LvupSkillCfg.Gradle.Blue)
        {
            color = new Color(0.342396f, 0.3176471f, 0.945098f);
        }
        else if (lvupCfg.gradle == LvupSkillCfg.Gradle.Purple)
        {
            color = new Color(0.9326002f, 0.3159488f, 0.9433962f);
        }
        else if (lvupCfg.gradle == LvupSkillCfg.Gradle.Gold)
        {
            color = new Color(1f, 0.7179646f, 0.33f);
        }
        foreach (var img in gradleImages) {
            img.color = color;
        }

        if (lvupCfg.lvupType == LvupSkillCfg.LvupType.新技能)
        {
            txtIncrease.text = "新增";
        }
        else {
            txtIncrease.text = "增强";
        }
    }

    public LvupSkillCfg SetSelected(bool sel) {
        //LvupSkillCfg retCfg = null;
        if (isSelected && sel) {

            EventMgr.Instance.Emit("OnSkillSelected", lvupCfg);
            return lvupCfg;
        }
        isSelected = sel;
        selShowList.ForEach( (GameObject go)=> {

            go.SetActive(sel);
        });
        return null;
    }



}
