using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

public class GamePlayerController : Unit
{
	//private CharacterController character;
	public float speedRate = 4f;


	private float testVal = 1.0f;

	public List<SkillBase> runningSkills = new List<SkillBase>();

	public CollisionTriggerDelegate hurtTrigger;

	static GamePlayerController _instance;

	private Vector3 moveDirection;
	
	public AudioClip ac;

	public GameObject arroundAttackPrefab;
	public GameObject swordSkillPrefab;
	public GameObject rockSkillPrefab;
	public GameObject shootSkillPrefab;



	public GameObject iceSkillPrefab;
	public GameObject iceBulletParent;

	public static GamePlayerController Instance() {
		return _instance;
	}

	private void Awake()
	{
		_instance = this;
		this.team = 1;//初始化队伍
	}

	public void Start()
	{
		base.Start();
		//character = GetComponent<CharacterController>();
		/*
		GameObject goShoot = new GameObject("shootSkill"); //Instantiate(shootSkillPrefab) as GameObject; //Instantiate(Resources.Load("Prefab/ShootSkill")) as GameObject; ;
		ShootSkill shootSkill = goShoot.AddComponent<ShootSkill>();
		shootSkill.caster = this;
		shootSkill.gameManager = this.gameManager;
		shootSkill.bulletPosition = this.bulletPosition;
		goShoot.transform.SetParent(transform,false);
		runningSkills.Add(shootSkill);
		shootSkill.skillName = "火球术";
		*/

		ShootSkill shootSkill = InitShootSkill();
		runningSkills.Add(shootSkill);

		EventMgr.Instance.Emit("OnNewSkill", shootSkill);
		/*

		GameObject goAroundAttack = Instantiate(Resources.Load("Prefab/PolarPlane") ) as GameObject;
		goAroundAttack.SetActive(true);
		AroundAttackSkill aroundSkill = goAroundAttack.GetComponent<AroundAttackSkill>();
		goAroundAttack.transform.SetParent(transform, false);
		goAroundAttack.transform.localPosition = new Vector3(0,0.1f,0);
		aroundSkill.caster = this;

		GameObject goSwordSkill = Instantiate(Resources.Load("Prefab/SwordSkill")) as GameObject;
		goSwordSkill.SetActive(true);
		SwordSkill swordSkill = goSwordSkill.GetComponent<SwordSkill>();
		swordSkill.transform.SetParent(transform, false);
		swordSkill.transform.localPosition = new Vector3(0, 0f, 0);
		swordSkill.caster = this;


		GameObject goRockSkill = Instantiate(Resources.Load("Prefab/RockSkill")) as GameObject;
		goRockSkill.SetActive(true);
		RockSkill rockSkill = goRockSkill.GetComponent<RockSkill>();
		rockSkill.transform.SetParent(transform, false);
		rockSkill.transform.localPosition = new Vector3(0, 0f, 0);
		rockSkill.caster = this;
		*/

		hurtTrigger.onEnterTrigger = onEnemyTrigger;

		AddExp(0);



		EventMgr.Instance.AddListener("OnSkillSelected", OnSkillSelected);

		//CreateLightningStrikeSkill();
		EmitHPMsg();
	}

	SkillBase CreateLightningStrikeSkill() {

		GameObject goLightningStrikeSkill = new GameObject("LightningStrikeSkill");

		goLightningStrikeSkill.transform.SetParent(transform);

		goLightningStrikeSkill.transform.localPosition = Vector3.zero;
		LightningStrikeSkill lightningStrikeSkill = goLightningStrikeSkill.AddComponent<LightningStrikeSkill>();
		lightningStrikeSkill.gameManager = this.gameManager;
		lightningStrikeSkill.caster = this;
		lightningStrikeSkill.onhitAction = (hitUnit) =>
		{
			this.attackTarget(hitUnit, 0.6f);
		};
		return lightningStrikeSkill;
	}

	SkillBase CreateIceBulletShoot() {
		//iceBulletParent
		GameObject goNew = Instantiate(iceSkillPrefab);
		goNew.transform.SetParent(iceBulletParent.transform);
		goNew.transform.localPosition = Vector3.zero;
		IceBulletShoot iceBulletShoot = goNew.GetComponent<IceBulletShoot>();
		iceBulletShoot.gameManager = gameManager;
		iceBulletShoot.caster = this;
		iceBulletShoot.onhitAction = (hitUnit) =>
		{
			this.attackTarget(hitUnit, 0.3f);
		};
		return iceBulletShoot;
	}


	void OnSkillSelected(string eventName, object eventData) {
		LvupSkillCfg skillCfg = (LvupSkillCfg)eventData;

		if (skillCfg.lvupType == LvupSkillCfg.LvupType.新技能) {
			if (skillCfg.skillType == LvupSkillCfg.SkillType.RockSkill)
			{


				//GameObject goRockSkill = Instantiate(Resources.Load("Prefab/RockSkill")) as GameObject;
				GameObject goRockSkill = Instantiate(rockSkillPrefab) as GameObject;
				goRockSkill.SetActive(true);
				RockSkill rockSkill = goRockSkill.GetComponent<RockSkill>();
				rockSkill.transform.SetParent(transform, false);
				rockSkill.transform.localPosition = new Vector3(0, 0f, 0);
				rockSkill.caster = this;
				rockSkill.skillCfg = skillCfg;
				runningSkills.Add(rockSkill);
				rockSkill.skillName = "岩石路";

				EventMgr.Instance.Emit("OnNewSkill", rockSkill);
			}
			else if (skillCfg.skillType == LvupSkillCfg.SkillType.SwordSkill)
			{

				//GameObject goSwordSkill = Instantiate(Resources.Load("Prefab/SwordSkill")) as GameObject;
				GameObject goSwordSkill = Instantiate(swordSkillPrefab) as GameObject;
				//swordSkillPrefab
				goSwordSkill.SetActive(true);
				SwordSkill swordSkill = goSwordSkill.GetComponent<SwordSkill>();
				swordSkill.transform.SetParent(transform, false);
				swordSkill.transform.localPosition = new Vector3(0, 0f, 0);
				swordSkill.caster = this;
				runningSkills.Add(swordSkill);
				swordSkill.skillName = "大宝剑";
				swordSkill.skillCfg = skillCfg;
				EventMgr.Instance.Emit("OnNewSkill", swordSkill);
			}
			else if (skillCfg.skillType == LvupSkillCfg.SkillType.AroundAttackSkill)
			{

				//GameObject goAroundAttack = Instantiate(Resources.Load("Prefab/PolarPlane")) as GameObject;
				GameObject goAroundAttack = Instantiate(arroundAttackPrefab) as GameObject;
				//arroundAttackPrefab
				goAroundAttack.SetActive(true);
				AroundAttackSkill aroundSkill = goAroundAttack.GetComponent<AroundAttackSkill>();
				goAroundAttack.transform.SetParent(transform, false);
				goAroundAttack.transform.localPosition = new Vector3(0, 0.1f, 0);
				aroundSkill.caster = this;
				runningSkills.Add(aroundSkill);
				aroundSkill.skillName = "矩阵攻击";
				aroundSkill.skillCfg = skillCfg;
				EventMgr.Instance.Emit("OnNewSkill", aroundSkill);
			}
			else if (skillCfg.skillType == LvupSkillCfg.SkillType.FireExplosion)
			{
				//FireExplosionSkill
				GameObject fireExp = new GameObject("FireExplosionSkill");
				fireExp.transform.SetParent(transform);
				fireExp.transform.localPosition = Vector3.zero;

				FireExplosionSkill fireExplosionSkill = fireExp.AddComponent<FireExplosionSkill>();
				fireExplosionSkill.duration = 3f;
				fireExplosionSkill.gameManager = gameManager;
				fireExplosionSkill.caster = this;
				fireExplosionSkill.onHit = (hitUnit) =>
				{
					this.attackTarget(hitUnit, 0.5f);
				};
				fireExplosionSkill.skillName = "陨落石";
				fireExplosionSkill.skillCfg = skillCfg;

				runningSkills.Add(fireExplosionSkill);
				EventMgr.Instance.Emit("OnNewSkill", fireExplosionSkill);
			}
			else if (skillCfg.skillType == LvupSkillCfg.SkillType.Drone)
			{
				SkillBase iceBullet = CreateIceBulletShoot();

				iceBullet.skillName = "无人机";
				iceBullet.skillCfg = skillCfg;
				runningSkills.Add(iceBullet);
				EventMgr.Instance.Emit("OnNewSkill", iceBullet);
			}
			else if (skillCfg.skillType == LvupSkillCfg.SkillType.Lightning) {
				SkillBase lightingSkill = CreateLightningStrikeSkill();
				lightingSkill.skillName = "闪电箭";
				lightingSkill.skillCfg = skillCfg;

				runningSkills.Add(lightingSkill);
				EventMgr.Instance.Emit("OnNewSkill", lightingSkill);
			}
			else
			{
				Debug.LogError("技能未实现");
			}
		}


	}

	public void onEnemyTrigger(Collider collider) {
		Unit enemy = collider.GetComponent<Unit>();
		if (enemy != null)
		{
			//this.addHP(-3);
			this.addHP(-1 * StageStartData.ENEMY_ATK);

			EmitHPMsg();


		}
	}

	public override void addHP(int hp) {
		if (StageStartData.IS_TUTO_GAME) {
			hp = 0;//教程关卡不掉血
		}
		base.addHP(hp);
		//CheckPlayerDead();
	}
	/*
	void CheckPlayerDead() {

		if (this.isDead() && isPostDead == false)
		{

			isPostDead = true;

			//StartCoroutine(DelaySwitchScene());
			//gameManager.DoDelaySwitchScene();

			ShowResUI();
		}
	}*/
	/*
	void ShowResUI() {
		//C2S_STAGE_COMPLETE
		SocketDelegate.Instance.SendAck(GameOP.C2S_STAGE_COMPLETE, new Hashtable() { 
			{"kills",gameManager.KilledEnemys() } 
		}, async (data) => {

			var ui = await UIManager.CreateUI<GameWinUI>(null, "GameWinUI");

			DropData dropData = LitJson.JsonMapper.ToObject<DropData>(LitJson.JsonMapper.ToJson(data));
			ui.InitData(dropData, gameManager);
			ui.onConfirmAction = () =>
			{

				gameManager.DoDelaySwitchScene();
			};
		}, (msg) =>
		{

		});
		
	}
	*/


	/*
	IEnumerator DelaySwitchScene() {
		yield return new WaitForSeconds(1.0f);
		SceneManager.LoadScene("LoadingScene");
	}*/

	public void EmitHPMsg() {
		EventMgr.Instance.Emit("OnCharacterHPChange", new Hashtable() { { "hp", this.hp }, { "maxHP", this.GetMaxHP() } });
	}

	public void AddExp(int exp) {

		this.exp = this.exp + exp;
		int nextLvupExp = NumUtil.Instance().GetLvupExpReq(this.lv);
		//print("this.exp ：" + this.exp);
		if (nextLvupExp == 0) { 
			return;
		}

		if (exp > 0) {
			//ac.pl
			AudioSource.PlayClipAtPoint(ac, transform.position);
		}
		//加经验
		while (this.exp > nextLvupExp) {
			this.lv = this.lv + 1;
			this.exp = this.exp - nextLvupExp;

			//OnLevelUp

			EventMgr.Instance.Emit("OnLevelUp",null);
		}

		EventMgr.Instance.Emit("RefreshExp", new Hashtable() { { "lv", lv }, { "exp", this.exp }, { "total", nextLvupExp } });
	}
	/*
	public void OnJoystickOutput(Vector2 dir) {

		//float hor = Input.GetAxisRaw("Horizontal");
		//Input.GetAxisRaw
		//float ver = Input.GetAxisRaw("Vertical");

		moveDirection = new Vector3(dir.x, 0, dir.y);

	}*/
	public void OnJoystickMove(Vector2 dir) {
		moveDirection = new Vector3(dir.x, 0, dir.y);

		//print("v2:"+v2);

	}

	private  void Update()
	{

		if (UnityEngine.Application.isEditor || Application.platform == RuntimePlatform.WebGLPlayer) {
			float hor = Input.GetAxisRaw("Horizontal");
			//Input.GetAxisRaw
			float ver = Input.GetAxisRaw("Vertical");

			//moveDirection = new Vector3(hor, 0, ver);
		}
		

		//animator.SetFloat("Speed",moveDirection.magnitude);

		DoMove();

		/*
		NavMeshAgent agent = GetComponent<NavMeshAgent>();

		if (Input.GetMouseButtonDown(0)) {
			if (Physics.Raycast(Camera.main.ScreenPointToRay(Input.mousePosition), out var hit)) {
				print(hit.collider.name);

				agent.isStopped = false;

				agent.SetDestination(hit.point);
			}
		}*/
	}

	void DoMove() {

		if (moveDirection != Vector3.zero)
		{

			//Vector3 speed = moveDirection.normalized * speedRate;
			Vector3 speed = avatar.forward * speedRate;



			this.transform.position += speed * Time.deltaTime;


			Quaternion targetRotation = Quaternion.LookRotation(moveDirection);


			//float rotationSpeed = 10.0f; 
			avatar.transform.rotation = Quaternion.RotateTowards(avatar.transform.rotation, targetRotation, 1000 * Time.deltaTime);


			//avatar.rotation = targetRotation;  

			//animator.Play("Run");
			this.PlayAnim("Run");
		}
		else
		{
			//animator.Play("idle");
			this.PlayAnim("idle");
		}
	}

    private void OnDestroy()
    {

		EventMgr.Instance.RemoveListener("OnSkillSelected", OnSkillSelected);
	}
}
