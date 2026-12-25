using GamePlay;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class FireExplosionSkill : SkillBase
{

    public float duration = 10f;
    private float cacheDuration;
    public float tmpDuration = -1;
    public GameManager gameManager;
    public Unit caster;
    public UnityAction<Unit> onHit;
    private int lvupVal = 0;
    // Start is called before the first frame update
    void Start()
    {
        cacheDuration = duration;
        EventMgr.Instance.AddListener("OnSkillSelected", this.OnSkillSelected);

    }

    void OnSkillSelected(string eventname, object obj)
    {
        LvupSkillCfg lvCfg = (LvupSkillCfg)obj;

        if (lvCfg.lvupType == LvupSkillCfg.LvupType.Éý¼¶¼¼ÄÜ)
        {
            if (lvCfg.skillLvupType == LvupSkillCfg.SkillLvupType.FireExplosion_ReduceCD)
            {
                lvupVal = lvupVal + lvCfg.FireExplosionVal;

                duration = cacheDuration* (100.0f/(100.0f+ lvupVal));
                this.lv++;
                EventMgr.Instance.Emit("RefreshLvInfo", null);
            }

        }
    }

    // Update is called once per frame
    void Update()
    {
        if (tmpDuration == -1f) {
            tmpDuration = duration;
        }
        tmpDuration = tmpDuration - Time.deltaTime;
        if (tmpDuration < 0) {
            tmpDuration = duration;

            CreateFireExp();
        }
        
    }

    async void CreateFireExp() {
        var randEnemy = gameManager.GetRandomEnemyInRange(10);
        if (randEnemy != null) {
            Vector3 posEnemy = randEnemy.transform.position;

            var handler = YooAsset.YooAssets.LoadAssetAsync<GameObject>("FireExplosion");
            await handler.Task;

            GameObject goPrefab = (GameObject)handler.AssetObject;
            GameObject newIns = Instantiate(goPrefab);
            newIns.transform.position = posEnemy;

            CollisionTriggerDelegate  collisionTriggerDelegate = newIns.GetComponentInChildren<CollisionTriggerDelegate>();

            collisionTriggerDelegate.onEnterTrigger = onEnterTriggerAction;
            //newIns.AddComponent<AllIn1VfxToolkit.allin1au>
        }
    }

    void onEnterTriggerAction(Collider collider) {
        Unit unit = collider.GetComponent<Unit>();
        if (unit != null && caster.team != unit.team) {

            onHit(unit);
        }
    }

    private void OnDestroy()
    {
        EventMgr.Instance.RemoveListener("OnSkillSelected", this.OnSkillSelected);

    }
}
