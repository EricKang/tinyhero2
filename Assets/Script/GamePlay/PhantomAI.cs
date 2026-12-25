using GamePlay;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
public class PhantomAI : AIBase
{ 


    private float delay = 0f;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    
    protected override void Update()
    {

        
        //PhantomSkill1
        //if ()
        if (aiType == AIType.Normal) {
            var target = gameManager.gamePlayerController;
            if (!target.isDead())
            {
                unit.agent.SetDestination(target.transform.position);
            }
            delay = delay + Time.deltaTime;
            if (delay > 10f) {
                StartCoroutine(ToSkillState());
            }
        }
        
    }

    IEnumerator ToSkillState() {
        aiType = AIType.Skill;

        unit.agent.isStopped = true;
        yield return 1;

        var handler = YooAsset.YooAssets.LoadAssetAsync<GameObject>("PhantomSkill1");

        yield return handler;

        GameObject goPrefab = (GameObject)handler.AssetObject;
        
        GameObject goSkill = Instantiate(goPrefab);
        this.AddRefObjs(goSkill);
        goSkill.transform.SetParent(transform);
        goSkill.transform.localPosition = Vector3.zero;
        goSkill.transform.localRotation = Quaternion.Euler(Vector3.zero);
        goSkill.transform.parent = null;
        CollisionTriggerDelegate collisionTriggerDelegate = goSkill.GetComponentInChildren<CollisionTriggerDelegate>(true);
        collisionTriggerDelegate.onEnterTrigger = (collider) => {
            Unit tarUnit = collider.GetComponent<Unit>();
            if (unit != null && tarUnit != null && tarUnit.team != unit.team)
            {
                GamePlayerController gamePlayerController = (GamePlayerController)tarUnit;
                //gamePlayerController.addHP(-100);
                gamePlayerController.addHP(-1 * StageStartData.ENEMY_ATK);
                gamePlayerController.EmitHPMsg( );
            }
        };
        yield return new WaitForSeconds(1.0f);
        Transform trTar = goSkill.transform.Find("GOWarningArea/GOTar");
        var animator = unit.GetComponentInChildren<Animator>();
        animator.CrossFade("Skill1Attack", 0.1f);
        transform.DOMove(trTar.position,0.3f);
        yield return new WaitForSeconds(0.5f);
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
