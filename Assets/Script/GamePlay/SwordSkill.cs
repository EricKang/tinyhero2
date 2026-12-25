using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SwordSkill : SkillBase
{

    public Unit caster;
    public float rotationSpeed = 30f; // 旋转速度


    List<GameObject> swoodList = new List<GameObject>();
    private GameObject swordParent;
    private int swoodNum = 1;
    // Start is called before the first frame update
    void Start()
    {

        CollisionTriggerDelegate[] triggers = GetComponentsInChildren<CollisionTriggerDelegate>();
        foreach (var trigger in triggers) {
            trigger.onEnterTrigger = this.OnTriggerEnter;
        }


        swordParent = new GameObject("SwordParent");
        swordParent.transform.SetParent(transform);
        swordParent.transform.localRotation = new Quaternion(0,0,0,1);
        swordParent.transform.localPosition = Vector3.zero;
        transform.Find("Ghost Trail").SetParent(swordParent.transform);
        transform.Find("go_sword").SetParent(swordParent.transform);


        swoodList.Add(swordParent);
        EventMgr.Instance.AddListener("OnSkillSelected", this.OnSkillSelected);
    }



    void OnSkillSelected(string eventname, object obj)
    {
        LvupSkillCfg lvCfg = (LvupSkillCfg)obj;

        if (lvCfg.lvupType == LvupSkillCfg.LvupType.升级技能)
        {


            if (lvCfg.skillLvupType == LvupSkillCfg.SkillLvupType.SwordSkill_AddNewSword)
            {
                this.lv++;
                EventMgr.Instance.Emit("RefreshLvInfo", null);


                //swoodNum++;
                GameObject gameObjectSword = Instantiate(swordParent);

                gameObjectSword.transform.SetParent(  transform);
                gameObjectSword.transform.localScale = Vector3.one;
                gameObjectSword.transform.localPosition = Vector3.zero;
                swoodList.Add(gameObjectSword );

                float angle = 360f/ swoodList.Count;

                for (int i = 0; i < swoodList.Count; i++) {
                    swoodList[i].transform.localEulerAngles = new  Vector3(0, angle * i, 0 );
                }


                CollisionTriggerDelegate[] triggers = gameObjectSword.GetComponentsInChildren<CollisionTriggerDelegate>();
                foreach (var trigger in triggers)
                {
                    trigger.onEnterTrigger = this.OnTriggerEnter;
                }


            }


        }
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(0, rotationSpeed * Time.deltaTime, 0);
    }

    void OnTriggerEnter(Collider other) {
        Unit unit = other.GetComponent<Unit>();
        if (unit != null) {
            print("swordskill hit target");
            caster.attackTarget(unit,1.5f);
        }
    }

    private void OnDestroy()
    {

        EventMgr.Instance.RemoveListener("OnSkillSelected", this.OnSkillSelected);
    }
}
