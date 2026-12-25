using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using GamePlay;
using UnityEngine.Events;

public class IceBulletShoot : SkillBase
{

    public float duration = 3f;

    public float tmpDuration = 0f;

    public GameObject bulletPrefab;
    public GameObject spark;
    public GameObject lightEffect;
    public Unit caster;
    public UnityAction<Unit> onhitAction;
    public GameManager gameManager;
    private int bullletCount = 5;
    // Start is called before the first frame update
    void Start()
    {
        bulletPrefab.SetActive(false);
        spark.SetActive(false);
        StartCoroutine(PlayLightEffect());

        EventMgr.Instance.AddListener("OnSkillSelected", this.OnSkillSelected);

    }

    void OnSkillSelected(string eventname, object obj)
    {
        LvupSkillCfg lvCfg = (LvupSkillCfg)obj;

        if (lvCfg.lvupType == LvupSkillCfg.LvupType.Éý¼¶¼¼ÄÜ)
        {
            if (lvCfg.skillLvupType == LvupSkillCfg.SkillLvupType.Drone_AddBullet)
            {
                /*lvupVal = lvupVal + lvCfg.FireExplosionVal;

                duration = cacheDuration * (100.0f / (100.0f + lvupVal));
                */
                bullletCount = bullletCount + lvCfg.DRONE_BULLET;
                this.lv++;
                EventMgr.Instance.Emit("RefreshLvInfo", null);
            }

        }
    }
    IEnumerator PlayLightEffect() {
        while (true) {
            yield return new WaitForSeconds(Random.Range(3f,5f));
            lightEffect.SetActive(false);
            lightEffect.SetActive(true);
        }
    }

    // Update is called once per frame
    void Update()
    {
        tmpDuration = tmpDuration - Time.deltaTime;
        if (tmpDuration <= 0f) {
            tmpDuration = duration;

            StartCoroutine(ShootBullet());

        }
    }

    IEnumerator ShootBullet() {

        float addX = Random.Range(2f, 4f);
        if (Random.Range(0, 100) < 50)
            addX = addX * (-1);
        for (int i = 0; i <= bullletCount; i++) {

            GameObject goNew = Instantiate(bulletPrefab);
            goNew.SetActive(true);
            goNew.transform.position = transform.position;
            Vector3 pos = goNew.transform.position;



            Vector3 toPos = new Vector3(pos.x + addX + i*1.5f*(addX > 0?1:-1), 0, pos.z - Random.Range(1f,3f));


            if (gameManager != null)
            {
                Unit unit = gameManager.GetRandomEnemyInRange(15);
                if (unit != null)
                {
                    pos = unit.transform.position;
                    toPos = new Vector3(pos.x +  i * 1.5f * (addX > 0 ? 1 : -1), 0, pos.z - Random.Range(-1f, 1f));
                }
            }

            goNew.transform.DOMoveX(toPos.x, 20f).SetSpeedBased(true).onComplete = () => {
                Destroy(goNew);
                GameObject hitGO = Instantiate(spark);
                hitGO.transform.position = goNew.transform.position + new Vector3(0,0.5f,0f);
                hitGO.SetActive(true);

                hitGO.GetComponent<CollisionTriggerDelegate>().onEnterTrigger = OnEnterTrigger;
            };//;
            goNew.transform.DOMoveZ(toPos.z, 20f).SetSpeedBased(true);
            goNew.transform.DOMoveY(toPos.y, 30f).SetSpeedBased(true).SetEase(Ease.OutQuad);
            yield return new WaitForSeconds(0.2f);


        }

    }

    void OnEnterTrigger(Collider collider) {
        Unit unit = collider.GetComponent<Unit>();
        if (unit != null && caster.team != unit.team) {
            onhitAction(unit);
        }
    }


    private void OnDestroy()
    {
        EventMgr.Instance.RemoveListener("OnSkillSelected", this.OnSkillSelected);

    }
}
