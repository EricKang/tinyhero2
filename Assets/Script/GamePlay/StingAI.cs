using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StingAI : AIBase
{
    float delay = 0f;
    protected override void Update()
    {


        //PhantomSkill1
        //if ()
        if (aiType == AIType.Normal)
        {
            var target = gameManager.gamePlayerController;
            if (!target.isDead())
            {
                unit.agent.SetDestination(target.transform.position);
            } 
            delay = delay + Time.deltaTime;
            if (delay > 10f)
            {
                StartCoroutine(ToSkillState());
            } 
        }

    }


    IEnumerator ToSkillState()
    {
        aiType = AIType.Skill;

        unit.agent.isStopped = true;
        yield return 1;

        var handler = YooAsset.YooAssets.LoadAssetAsync<GameObject>("StingSkill1");

        yield return handler;

        GameObject goPrefab = (GameObject)handler.AssetObject;

        GameObject goSkill = Instantiate(goPrefab);
        this.AddRefObjs(goSkill);
        goSkill.transform.SetParent(transform);
        goSkill.transform.localPosition = Vector3.zero;
        goSkill.transform.localRotation = Quaternion.Euler(Vector3.zero);
        goSkill.transform.parent = null;
        CollisionTriggerDelegate[] collisionTriggerDelegates = goSkill.GetComponentsInChildren<CollisionTriggerDelegate>(true);
        for (int i = 0; i < collisionTriggerDelegates.Length; i++) {
            var collisionTriggerDelegate = collisionTriggerDelegates[i];

            collisionTriggerDelegate.onEnterTrigger = (collider) => {
                Unit tarUnit = collider.GetComponent<Unit>();
                if (unit != null && tarUnit != null && tarUnit.team != unit.team)
                {
                    GamePlayerController gamePlayerController = (GamePlayerController)tarUnit;
                    //gamePlayerController.addHP(-100);

                    gamePlayerController.addHP(-3 * StageStartData.ENEMY_ATK);
                    gamePlayerController.EmitHPMsg();
                }
            };
        }

        var animator = unit.GetComponentInChildren<Animator>();
        //animator.CrossFade("Skill1Idle", 0.1f);
        yield return new WaitForSeconds(1.8f);


        animator.CrossFade("Skill1", 0.1f);

        yield return new WaitForSeconds(0.3f);
        animator.CrossFade("Run", 0.1f);

        Destroy(goSkill);
        delay = 0f;
        aiType = AIType.Normal;
        unit.agent.isStopped = false;
        //goSkill.GetComponentInChildren
        //
        //this.addHP(-3);

    }
}
