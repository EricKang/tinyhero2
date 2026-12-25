using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NumUtil : MonoBehaviour
{
    
    [Header("经验曲线")]
    public AnimationCurve expCurve;


    /* [Header("怪物曲线")]
     public AnimationCurve monsterCurve;


     [Header("攻击力曲线")]
     public AnimationCurve attackCurve;

     [Header("基础经验")]
     public int baseExp = 100;
     [Header("每个怪物加经验")]
     public int baseAddExp = 10;

     [Header("最高等级")]
     public int maxLevel = 60;

     [Header("每分钟最少敌人数量")]
     public int minMonster = 10;

     [Header("每分钟最多敌人数量")]
     public int maxMonster = 300;

     [Header("预期到顶级时间")]
     public int experctDuration = 30;

     //积分区间秒树
     private int integralSize = 60;

     private int maxHP = 400;
     private int minHP = 200;

     //一共有多少经验
     float totalExp = 0;*/

    private bool isStart = false;
    //1分钟 几级？
    private float lvPerMin = 2.0f;

    //每分钟大概这么些经验
    private float expPerMin = 5000f;

    private float hpBaseVal = 200f;
    private int enemyMaxHP = 200;
    public int maxBossHP = 24000;
    private float runTime = 0f;
    public List<LvupSkillCfg> lvupSkillCfgs;
    
    private static NumUtil _instance;

    public static NumUtil Instance() {
        return _instance;
    }

    // Start is called before the first frame update
    void Awake()
    {
        /*
        int totalSec = experctDuration* 60;

        int frame = totalSec / integralSize;

        totalExp = 0f;
        for (int i = 0; i < frame - 1; i++) {

            float startPos = (i * 1.0f) / frame;

            float endPos = ((i + 1) * 1.0f) / frame;

            float centerPos = startPos + ((endPos - startPos) / 2.0f);

            float integralStep = monsterCurve.Evaluate(centerPos);

            float monsterCount = minMonster + integralStep * maxMonster;

            totalExp = totalExp + monsterCount * 10;

        }*/
        _instance = this;


    }
    public void ResetHPBaseVal(int _val) {
        hpBaseVal = (_val * 0.5f);
    }
    public int GetAttackWithLv(int lv) {
        /*
        float monsterHP = (maxMonster + minMonster) * (maxHP + minHP)/60.0f;
        //float currentPct = ;
        return Mathf.CeilToInt( ((attackCurve.Evaluate(Mathf.Min(1f, lv / (maxLevel*1f))) * monsterHP) / 1.0f) + 20f);*/

        float a = 4.5f;
        //Mathf.Log(a, lv);
        //print("Mathf.Log(a, " + lv + "):" + Mathf.Log(lv + 1, a  ));
        return Mathf.CeilToInt(Mathf.Log(lv + 1, a) * hpBaseVal);
    }
    public void ResetEnemyMaxHP(int enemyMaxHP) {
        this.enemyMaxHP = enemyMaxHP;
    }
    public int GetMaxHP() {
        //return minHP + Mathf.CeilToInt(monsterCurve.Evaluate(Mathf.Min(1f, Time.time / (experctDuration * 60f))) * maxHP);

        //等级
        //float k = 0.1f;
        float hpVal = 50 + (runTime / 700f) * enemyMaxHP ;// Mathf.Ceil(runTime / lvPerMin)*k;

        return (int)hpVal;// Mathf.CeilToInt(hpBaseVal * hpVal);
    }

    public float GetNextCreateEnemyDelay() {

        /*
        //每分钟的数量
        float minCount = (monsterCurve.Evaluate(Mathf.Min(1f, Time.time / (experctDuration * 60f))) * maxMonster) + minMonster;
        //print("minCount:" + minCount);
        //每只间隔时间就是 min count / 60
        return 60.0f/minCount;
        */
        return 0.1f;
    }

    public int GetLvupExpReq(int nowLv) {
        /*
        float nowPct = (nowLv * 1.0f) / maxLevel;
        float nextPct = ((nowLv + 1) * 1.0f) / maxLevel;
        float val = expCurve.Evaluate(nextPct) - expCurve.Evaluate(nowPct);

        return Mathf.CeilToInt(val*totalExp);*/
        //20级开始 1.5分钟1级
        float lv20Exp = expPerMin * 1.5f;

        float currentPct = nowLv / 20.0f;

        if (currentPct > 1.0f) {
            currentPct = 1.0f;
        } 

        return Mathf.CeilToInt(expCurve.Evaluate(currentPct) * lv20Exp);
    }

    // Update is called once per frame
    void Update()
    {
        /*if(isStart)
            runTime += Time.deltaTime;*/
    }

    public void ResetRunTime(float runTime) {

        this.runTime = runTime;
    
    }

    public void StartGame() {
        isStart = true;
    }
    public int GetMaxEnemyCount() {
        return 10 + (int)(Mathf.Min((runTime / 600f), 1f) * 90);
    }
}
