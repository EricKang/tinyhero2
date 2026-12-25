using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AroundAttackSkill : SkillBase
{

    public Unit caster;

    List<Unit> enterEnemys = new List<Unit>();

    //private static int testint = 1;

    //private int testint2 = 1;
    float duration = 0.2f;
    float frequency = 0;
    float range = 1.0f;
    // Start is called before the first frame update
    void Start()
    {
        EventMgr.Instance.AddListener("OnSkillSelected", this.OnSkillSelected);

    }

    // Update is called once per frame
    void Update()
    {
        duration = duration - Time.deltaTime;
        if (duration > 0)
            return;
        duration = duration + 0.5f*(1.0f - (frequency / (frequency + 100.0f)));

        List<Unit> deadList = new List<Unit>();
        foreach (var enemy in enterEnemys) {
            if (enemy.isDead())
                deadList.Add(enemy);
        }
        foreach (var deadEnemy in deadList) {
            enterEnemys.Remove(deadEnemy);
        }
        Dictionary<Unit, bool> attcked = new Dictionary<Unit, bool>();
        foreach (var enemy in enterEnemys)
        {
            if (!attcked.ContainsKey(enemy)) {
                attcked[enemy] = true;
                caster.attackTarget(enemy, 0.7f);
            }
            
        }

        //
    }

    void OnSkillSelected(string eventname, object obj)
    {
        LvupSkillCfg lvCfg = (LvupSkillCfg)obj;

        if (lvCfg.lvupType == LvupSkillCfg.LvupType.Éý¼¶¼¼ÄÜ)
        {


            if (lvCfg.skillLvupType == LvupSkillCfg.SkillLvupType.AroundAttackSkill_AddRange)
            {


                range = range + lvCfg.AroundAttackSkillAddRangeVal / 100f;

                //float pct = 100f / (100f + addShootSpeed);
                transform.localScale = transform.localScale * range;
                this.lv++;
                EventMgr.Instance.Emit("RefreshLvInfo", null);

            }
            else if (lvCfg.skillLvupType == LvupSkillCfg.SkillLvupType.AroundAttackSkill_AddFrequency) {
                //frequency AroundAttackSkillAddFrequencyVal
                frequency = frequency + lvCfg.AroundAttackSkillAddFrequencyVal;

                this.lv++;
                EventMgr.Instance.Emit("RefreshLvInfo", null);
            }


        }
    }

    private void OnTriggerEnter(Collider other)
    {
        print("goAroundAttack OnTriggerEnter");
        Unit unit = other.GetComponent<Unit>();
        if (unit != null && unit != caster)
        {
            enterEnemys.Add(unit);
            
        }

    }

    private void OnTriggerExit(Collider other)
    {
        Unit unit = other.GetComponent<Unit>();
        if (unit != null && unit != caster)
        {
            enterEnemys.Remove(unit);

        }
    }

    private void OnDestroy()
    {

        EventMgr.Instance.RemoveListener("OnSkillSelected", this.OnSkillSelected);
    }
}
