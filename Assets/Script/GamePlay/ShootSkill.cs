using GamePlay;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShootSkill : SkillBase
{
    public Unit caster;
    static GameObject bulletPrefab;
    public GameManager gameManager;

    //public Transform bulletPrefab;

    private float shotTimeVal = 1.0f;

    public float initShootDuration = 0.5f;

    //攻速提高
    private int addShootSpeed = 0;

    public Transform bulletPosition;
    // Start is called before the first frame update
    void Start()
    {
        //EventMgr.Instance.Emit("OnSkillSelected", lvupCfg);
        EventMgr.Instance.AddListener("OnSkillSelected", this.OnSkillSelected);
    }

    void OnSkillSelected(string eventname , object obj) {
        if (caster.team != 1)
            return;
        LvupSkillCfg lvCfg = (LvupSkillCfg)obj;

        if (lvCfg.lvupType == LvupSkillCfg.LvupType.升级技能) {


            if (lvCfg.skillLvupType == LvupSkillCfg.SkillLvupType.ShootSkill_AddSpeed) {

                addShootSpeed = addShootSpeed + lvCfg.valPct;


                float pct = 100f / (100f + addShootSpeed);

                this.lv++;
                EventMgr.Instance.Emit("RefreshLvInfo", null);

            }

            
        }
    }

    // Update is called once per frame
    void Update()
    {

        shotTimeVal = shotTimeVal - Time.deltaTime;
        if (shotTimeVal <= 0)
        {
            shotTimeVal = initShootDuration * (100f / (100f + addShootSpeed));
            Unit tgt = gameManager.GetClosedEnemy(caster);
            if (tgt != null)
            {
                var dir = tgt.transform.position - transform.position;
                dir.y = 0;
                shoot(dir);
            }
        }

    }


    //射击
    public async  void shoot(Vector3 dir)
    {
        //bulletPrefab.gameObject
        //print(dir);
        //GameObject goBullet = (GameObject)Instantiate(Resources.Load("Prefab/Bullet"));// Instantiate(bulletPrefab.gameObject);
        //print("start shoot");
        GameObject goBullet = null;
        //if (bulletPrefab == null)
        {
            string bulletPrefabName = "Bullet";
            if(caster.team == 2)
                bulletPrefabName = "EnemyBullet";
            var handler = YooAsset.YooAssets.LoadAssetAsync<GameObject>(bulletPrefabName);
            await handler.Task;
            if (this == null)
                return;
            /*if (bulletPrefab == null)
            {
                bulletPrefab = (GameObject)handler.AssetObject;
            }*/
            goBullet = (GameObject)Instantiate(handler.AssetObject); //Instantiate(Resources.Load("Prefab/Bullet"));// Instantiate(bulletPrefab.gameObject);
        }
        /*
        else {
            goBullet = (GameObject)Instantiate(bulletPrefab); 
        }*/
        
        goBullet.SetActive(true);
        //print("start init bullet end");

        Bullet bullet = goBullet.GetComponent<Bullet>();
        bullet.transform.position = this.bulletPosition.position;
        bullet.dir = dir;
        bullet.caster = caster;
        //bullet.

    }

    private void OnDestroy()
    {

        EventMgr.Instance.RemoveListener("OnSkillSelected", this.OnSkillSelected);
    }
}
