using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using DG.Tweening;
using GamePlay;

public class Unit : MonoBehaviour
{
    public NavMeshAgent agent;

    public GameManager gameManager;

    public Transform target;


    public Animator animator;
    public Transform avatar;


    public Transform bulletPosition;
    public Transform bulletPrefab;

    public GameObject deadEffectPrefab;

    //public NumUtil numUtil;

    protected int exp = 0;

    protected int lv = 1;


    protected int hp = 200;
    private int maxHP = 200;

    private string state = "normal";
    private int frame = 0;
    public int team = 2;//∂”ŒÈ
    private Coroutine hitCor;
    
    Color cacheEmissionColor = Color.white;

    protected enum EnemyType { 
        Normal = 1,
        Boss = 2
    }
    protected EnemyType enemyType = EnemyType.Normal;
    private int hitCount = 0;
    // Start is called before the first frame update
    public void Start()
    {
        //hp = 200;
    }
    public void SetBossType() {
        enemyType = EnemyType.Boss;
    }
    IEnumerator ReduceHitCount() {
        yield return new WaitForSeconds(0.3f);
        hitCount--;
    }
    public bool IgnoreWind() {
        return enemyType == EnemyType.Boss;
    }

    public void ResetHP(int _hp) {

        this.hp = _hp;
        this.maxHP = _hp;
    }

    public int GetMaxHP() {
        return this.maxHP;
    }
    public int GetHP() {
        return this.hp;
    }
    // Update is called once per frame
    public virtual void Update()
    {

        if (target != null && enemyType == EnemyType.Normal)
            agent.SetDestination(target.position);
    }

    public void PlayAnim(string animName) {
        if (animator != null) {
            animator.Play(animName);
        }
    }

    public void CacheEmmColor() {

        Renderer[] skinnedMeshRenderers = this.GetComponentsInChildren<Renderer>();
        for (int i = 0; i < skinnedMeshRenderers.Length; i++)
        {
            //skinnedMeshRenderers[i].material.DOBlendableColor(Color.red, 0.15f);

            cacheEmissionColor = skinnedMeshRenderers[i].material.GetColor("_EmissionColor" ); 
            //SetColor("_EmissionColor", whiteEmission);

        }
    }

    /*
    //…‰ª˜
    public void shoot(Vector3 dir) {
        //bulletPrefab.gameObject
        //print(dir);
        GameObject goBullet = Instantiate(bulletPrefab.gameObject);
        goBullet.SetActive(true);

        Bullet bullet = goBullet.GetComponent<Bullet>();
        bullet.transform.position = this.bulletPosition.position;
        bullet.dir = dir;
        bullet.caster = this;
        //bullet.

    }
    */
    public void attackTarget(Unit target,float hurtVal = 1.0f) {
        int _hp = NumUtil.Instance().GetAttackWithLv(this.lv);
        target.addHP( Mathf.CeilToInt(-1 * (Random.RandomRange(0.97f, 1.03f)) * _hp * hurtVal));
    }
    public void Relife() {
        //print("RelifeRelifeRelifeRelifeRelife");
        state = "normal";
        gameObject.SetActive(true);
        addHP(GetMaxHP());
    }
    public virtual void addHP(int _hp) {

        this.hp = this.hp + _hp;
        if (this.hp < 0)
            this.hp = 0;

        if (this.hp > this.GetMaxHP()) {
            this.hp = this.GetMaxHP();
        }

        if (hitCor != null) {
            StopCoroutine(hitCor);
        }

        hitCor = StartCoroutine(DoHitColor());

        hitCount++;
        StartCoroutine(ReduceHitCount());
        EventMgr.Instance.Emit("OnReduceHP", new Hashtable() { { "worldPos", transform.position }, { "hp", _hp }, { "hitCount", hitCount } });

        if (this.hp <= 0) {
            //OnDead();
            StartCoroutine(OnDead());
        }
    }

    IEnumerator DoHitColor() {


        float emissionIntensity = 1f;
        int maxFrame = 5;
        for (int k = 0; k < maxFrame; k++) {
            float progress = k / (maxFrame * 1f);
            Color whiteEmission = Color.white * Mathf.Lerp(0, emissionIntensity, progress);

            Renderer[] skinnedMeshRenderers = this.GetComponentsInChildren<Renderer>();
            for (int i = 0; i < skinnedMeshRenderers.Length; i++)
            {
                //skinnedMeshRenderers[i].material.DOBlendableColor(Color.red, 0.15f);

                skinnedMeshRenderers[i].material.SetColor("_EmissionColor", whiteEmission); ;
                //SetColor("_EmissionColor", whiteEmission);

            }

            //yield return new WaitForSeconds(0.15f);
            yield return 1;
            /*
            for (int i = 0; i < skinnedMeshRenderers.Length; i++)
            {
                skinnedMeshRenderers[i].material.DOBlendableColor(Color.white, 0.15f);
            }*/
        }


        for (int k = 0; k < maxFrame; k++)
        {
            float progress = k / (maxFrame * 1f);
            Color whiteEmission = Color.white * Mathf.Lerp(emissionIntensity, 0, progress);

            Renderer[] skinnedMeshRenderers = this.GetComponentsInChildren<Renderer>();
            for (int i = 0; i < skinnedMeshRenderers.Length; i++)
            {
                //skinnedMeshRenderers[i].material.DOBlendableColor(Color.red, 0.15f);
                skinnedMeshRenderers[i].material.SetColor("_EmissionColor", whiteEmission); ;
                //SetColor("_EmissionColor", whiteEmission);

            }

            //yield return new WaitForSeconds(0.15f);
            yield return 1;
        }
        {
            Renderer[] skinnedMeshRenderers = this.GetComponentsInChildren<Renderer>();
            for (int i = 0; i < skinnedMeshRenderers.Length; i++)
            {
                //skinnedMeshRenderers[i].material.DOBlendableColor(Color.red, 0.15f);
                skinnedMeshRenderers[i].material.SetColor("_EmissionColor", cacheEmissionColor); ;
                //SetColor("_EmissionColor", whiteEmission);

            }
        }
        
    }
    public ShootSkill InitShootSkill() {

        GameObject goShoot = new GameObject("shootSkill"); //Instantiate(shootSkillPrefab) as GameObject; //Instantiate(Resources.Load("Prefab/ShootSkill")) as GameObject; ;
        ShootSkill shootSkill = goShoot.AddComponent<ShootSkill>();
        shootSkill.caster = this;
        shootSkill.gameManager = this.gameManager;
        shootSkill.bulletPosition = this.bulletPosition;
        goShoot.transform.SetParent(transform, false);
        //runningSkills.Add(shootSkill);
        shootSkill.skillName = "ª«Ú ı";
        return shootSkill;
    }
    public bool isDead() {
        return state.Equals("dead");
    }
    public void KillMe() {
        StartCoroutine(OnDead());
        
    }
    IEnumerator OnDead() {
        if (isDead())
            yield return  null;
        state = "dead";
        if (this.team == 1)
        {
            print("player dead");
            gameObject.SetActive(false);
        }
        else {


            GameObject goEff = Instantiate(deadEffectPrefab);
            goEff.transform.position = transform.position;
            goEff.SetActive(true);
            if (enemyType == EnemyType.Boss)
            {
                var anmt = GetComponentInChildren<Animator>();
                if (anmt != null)
                {
                    anmt.CrossFade("DIE", 0.1f);
                    yield return new WaitForSeconds(0.5f);
                }

            }
            GameObject goExp = null;
            if (Random.Range(0, 100) > 10)
            {
                var handler = YooAsset.YooAssets.LoadAssetAsync<GameObject>("ExpPrefab");
                yield return handler;

                //goExp = Instantiate(Resources.Load("Prefab/ExpPrefab")) as GameObject;
                goExp = Instantiate(handler.AssetObject) as GameObject;
            }
            else
            {
                //goExp = Instantiate(Resources.Load("Prefab/ExpPrefabBig")) as GameObject;

                var handler = YooAsset.YooAssets.LoadAssetAsync<GameObject>("ExpPrefabBig");
                yield return handler;
                //goExp = Instantiate(Resources.Load("Prefab/ExpPrefab")) as GameObject;
                goExp = Instantiate(handler.AssetObject) as GameObject;
            }
            goExp.transform.SetParent(gameManager.transform);


            goExp.transform.position = this.transform.position;
            goExp.transform.position = new Vector3(goExp.transform.position.x, 0, goExp.transform.position.z);

            gameManager.OnUnitDead(this);

            Destroy(gameObject);
        }
        
    }
}
