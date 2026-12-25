using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RockSkill : SkillBase
{

    public Unit caster;
    //石头预制体
    public GameObject rockPrefab;
    private List<RockSubItem> subRockes = new List<RockSubItem>();
    private Vector3 lastCastPosition;

    private int disval = 0;

    private float duration = 3f;
    // Start is called before the first frame update
    void Start()
    {
        rockPrefab.SetActive(false);
        lastCastPosition = caster.transform.position;


        EventMgr.Instance.AddListener("OnSkillSelected", this.OnSkillSelected);
    }



    void OnSkillSelected(string eventname, object obj)
    {
        LvupSkillCfg lvCfg = (LvupSkillCfg)obj;

        if (lvCfg.lvupType == LvupSkillCfg.LvupType.升级技能)
        {


            if (lvCfg.skillLvupType == LvupSkillCfg.SkillLvupType.RockSkill_AddFrequency)
            {

                disval = disval + lvCfg.RockSkillSkillAddFrequencyVal;

                this.lv++;
                EventMgr.Instance.Emit("RefreshLvInfo", null);

            }
            else if (lvCfg.skillLvupType == LvupSkillCfg.SkillLvupType.RockSkill_AddDuration) {
                duration = duration + lvCfg.RockSkillSkillAddDurationVal;
                this.lv++;
                EventMgr.Instance.Emit("RefreshLvInfo", null);
            }

        }
    }


    // Update is called once per frame
    void Update()
    {

        float dis = 5f;
        float discount = 1f - (disval * 1.0f) / (100.0f + disval);
        dis = dis * discount;
        if ((caster.transform.position - lastCastPosition).sqrMagnitude >= dis) {
            lastCastPosition = caster.transform.position;


            GameObject subRock = Instantiate(rockPrefab);
            subRock.SetActive(true);
            subRock.transform.position = lastCastPosition;
            subRock.transform.localRotation = Quaternion.Euler(0, Random.Range(0, 360), 0); //new Quaternion(0, Random.Range(0,3600), 0, 1);
            RockSubItem subItem = subRock.GetComponent<RockSubItem>();
            CollisionTriggerDelegate collisionTriggerDelegate = subRock.GetComponent<CollisionTriggerDelegate>();
            collisionTriggerDelegate.onEnterTrigger = onEnterTrigger;
            //collisionTriggerDelegate.onExitTrigger = onEnterTrigger;
            subRockes.Add(subItem);

        }

        List<RockSubItem> removes = new List<RockSubItem>();
        foreach (var subItem in subRockes) {
            if (subItem.duration > duration) {
                removes.Add(subItem);
            }
        }

        foreach (var subItem in removes) {
            Destroy(subItem.gameObject);
            subRockes.Remove(subItem);
        }
    }

    void onEnterTrigger(Collider other) {
        Unit unit = other.GetComponent<Unit>();
        if (unit != null)
        {
            //print("RockSkill hit target");
            caster.attackTarget(unit,0.7f);
        }
    }

    void onExitTrigger(Collider other) { 
    
    }

    private void OnDestroy()
    {

        EventMgr.Instance.RemoveListener("OnSkillSelected", this.OnSkillSelected);
    }
}
