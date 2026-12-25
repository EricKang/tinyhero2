using Sirenix.OdinInspector;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class LvupSkillCfg
{

    public enum LvupType { 
        增加攻击力百分比 = 1,
        新技能 = 2,
        升级技能 = 3
    }

    public enum SkillType { 
        ShootSkill = 1,
        AroundAttackSkill = 2,
        SwordSkill = 3,
        RockSkill = 4,
        FireExplosion = 5, //火球炸弹,
        Drone = 6, //无人机
        Lightning = 7 //闪电剑
    }


    //shootskill 升级
    public enum SkillLvupType { 
        ShootSkill_AddSpeed = 1,//加攻击速度
        AroundAttackSkill_AddRange = 2,  //矩阵技能增加范围
        AroundAttackSkill_AddFrequency = 3,  //矩阵升级，增加出发频率
        SwordSkill_AddNewSword = 4,//大宝剑升级，增加一把剑
        RockSkill_AddFrequency = 5,//岩石路升级，增加频率
        RockSkill_AddDuration = 6,//岩石路升级，增加持续时间
        FireExplosion_ReduceCD = 7,//火球术降低CD
        Drone_AddBullet = 8,//
        Lighting_ReduceCD = 9 //降低闪电CD
    }

    public enum Gradle { 
        White = 1,
        Blue = 2,
        Purple = 3,
        Gold = 4
    }

    

    public bool isTesting = false;

    public int id;

    public LvupType lvupType;

    [ShowIf("@this.lvupType == LvupType.新技能")]
    public Sprite skillSprite;

    [Header("增加伤害")]
    [ShowIf("@this.lvupType == LvupType.增加攻击力百分比")]
    public int valPct = 5;


    [ShowIf("@this.lvupType == LvupType.新技能")]
    public SkillType skillType;


    [ShowIf("@this.lvupType == LvupType.升级技能")]
    public SkillType lvupSkill;


    [ShowIf("@this.lvupType == LvupType.升级技能")]
    public SkillLvupType skillLvupType;


    [ShowIf("@this.skillLvupType == SkillLvupType.ShootSkill_AddSpeed")]
    [Header("加攻速值")]
    public int shootSkillAddSpeedVal = 5;


    [ShowIf("@this.skillLvupType == SkillLvupType.AroundAttackSkill_AddRange")]
    [Header("加攻击范围")]
    public int AroundAttackSkillAddRangeVal = 1;

    [ShowIf("@this.skillLvupType == SkillLvupType.AroundAttackSkill_AddFrequency")]
    [Header("加攻击频率")]
    public int AroundAttackSkillAddFrequencyVal = 10;



    [ShowIf("@this.skillLvupType == SkillLvupType.RockSkill_AddFrequency")]
    [Header("加攻击频率")]
    public int RockSkillSkillAddFrequencyVal = 10;

    [ShowIf("@this.skillLvupType == SkillLvupType.RockSkill_AddDuration")]
    [Header("加攻击持续时间")]
    public float RockSkillSkillAddDurationVal = 0.1f;

    public int FireExplosionVal = 20;

    public int DRONE_BULLET = 5;//子弹数量

    public int LightingCD = 10;

    public Gradle gradle = Gradle.White;

    public string name = "升级名称";

    public string descr = "描述内容";

    public string icon = "";

}
