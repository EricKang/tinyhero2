using GamePlay;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class LightningStrikeSkill : SkillBase
{
    public Unit caster;
    public GameManager gameManager;
    public UnityAction<Unit> onhitAction;
    private GameObject strikPrefab;
    private float duration = 10f;
    private int lvupCD = 0;
    // Start is called before the first frame update
    async void Start()
    {
        var handler = YooAsset.YooAssets.LoadAssetAsync<GameObject>("LightningStrike");
        await handler.Task;
        strikPrefab = (GameObject)handler.AssetObject;

        StartCoroutine(PlayLightningStrike());


        EventMgr.Instance.AddListener("OnSkillSelected", this.OnSkillSelected);
    }

    void OnSkillSelected(string eventname, object obj)
    {
        LvupSkillCfg lvCfg = (LvupSkillCfg)obj;

        if (lvCfg.lvupType == LvupSkillCfg.LvupType.Éý¼¶¼¼ÄÜ)
        {
            if (lvCfg.skillLvupType == LvupSkillCfg.SkillLvupType.Lighting_ReduceCD)
            {
                /*lvupVal = lvupVal + lvCfg.FireExplosionVal;

                duration = cacheDuration * (100.0f / (100.0f + lvupVal));
                */
                lvupCD = lvupCD + lvCfg.LightingCD;
                this.lv++;
                EventMgr.Instance.Emit("RefreshLvInfo", null);
            }

        }
    }
    IEnumerator PlayLightningStrike() {
        while (true) {

            yield return new WaitForSeconds(duration* (100.0f / (100.0f + lvupCD)));


            var unit = gameManager.GetRandomEnemyInRange(10);
            if (unit != null) {
                GameObject goNew = Instantiate(strikPrefab);

                goNew.transform.position = unit.transform.position;

                goNew.GetComponent<CollisionTriggerDelegate>().onEnterTrigger = OnEnterTrigger;

            }

        }
    }


    void OnEnterTrigger(Collider collider)
    {
        Unit unit = collider.GetComponent<Unit>();
        if (unit != null && caster.team != unit.team)
        {
            onhitAction(unit);
        }
    }
    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnDestroy()
    {

        EventMgr.Instance.RemoveListener("OnSkillSelected", this.OnSkillSelected);
    }
}
