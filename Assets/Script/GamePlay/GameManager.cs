using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using YooAsset;
using DG.Tweening;
using UnityEngine.Events;

namespace GamePlay {


    public class GameManager : MonoBehaviour
    {

        public Unit gamePlayerController;

        public Unit unitPrefab;

        private List<Unit> enemys = new List<Unit>();

        public float timeScale = 1.0f;

        private int enemyCount = 300;

        private int killdEnemys = 0;

        public NumUtil numUtil;

        private List<string> enabledEnemyModels = new List<string>() { "Bee", "Mushroom", "Seed" };
        private List<string> rangedMonster = new List<string>() { "Bat" };
        
        private bool isPause = true;
        //GetNextCreateEnemyDelay
        private float nextRefreshDelay = 0;
        private float gameTime = 0f;
        // Start is called before the first frame update
        public WindManager windManager;
        private Dictionary<string, GameObject> cachePrefabs = new Dictionary<string, GameObject>();
        public UIManager uiManager;
        private Unit currentBoss;

        bool isPostDead = false;
        private bool isRelife = false;
        public enum GameState { 
            Waiting = 1,//等待开始
            Fighting = 2,//正在打
            PlayingAnim = 3,//正在播放动画
            Boss = 4//打boss
        }
        GameState gameState = GameState.Waiting;
        public TMPro.TextMeshProUGUI txtBossLeftTime;
        private float bossLeftTime = 0;
        int currentBossIdx = 0;
        private Dictionary<int, bool> refreshBossDic = new Dictionary<int, bool>() {
            /*{ 300,false},
            { 600,false},
            { 900,false}*/
            { 120,false},
            { 240,false},
            { 360,false},
            /*{ 60,false},
            { 120,false},
            { 180,false},*/
        };
        //private bool isRunningRelifeUI = false;
        void Start()
        {
            unitPrefab.gameObject.SetActive(false);

            uiManager.bossUI.SetActive(false);
            //gamePlayerController.gameManager = this;
            nextRefreshDelay = numUtil.GetNextCreateEnemyDelay();

            gamePlayerController.CacheEmmColor();

            gamePlayerController.ResetHP(StageStartData.HERO_HP);
            numUtil.ResetHPBaseVal(StageStartData.HERO_ATTACK);
            numUtil.ResetEnemyMaxHP(StageStartData.ENEMY_MAX_HP);
            numUtil.maxBossHP = StageStartData.ENEMY_BOSS_HP;
            SoundManager.Instance().PlayBGM("last-war",0.7f);
            SoundManager.Instance().FadeBGMTo(0.7f);
            EventMgr.Instance.AddListener("OnStartGame", OnStartGame);
            EventMgr.Instance.AddListener("CollectExps", CollectExps);

        }

        public GameState GetGameState() {

            return gameState;
        }
        async void OnStartGame(string eventName,object data) {

            numUtil.StartGame();
            windManager.StartWind();
            List<string> cacheobjs = new List<string>();
            /*cacheobjs.Add("Bee");
            cacheobjs.Add("Mushroom");
            cacheobjs.Add("Seed");
            cacheobjs.Add("Bat");
            */
            enabledEnemyModels.ForEach((t)=> {

                cacheobjs.Add(t);
            });
            rangedMonster.ForEach((t) => {
                cacheobjs.Add(t);
            });

            foreach (var prefabName in cacheobjs) {
                var handler = YooAsset.YooAssets.LoadAssetAsync<GameObject>(prefabName);
                await handler.Task;
                GameObject goPrefab = (GameObject)handler.AssetObject;
                cachePrefabs[prefabName] = goPrefab;
            }
        

            StartGame();
        }

        void CollectExps(string eventName, object data) {
            ExpObject[] expObjs = GetComponentsInChildren<ExpObject>();
            for (int i = 0; i < expObjs.Length; i++) {
                expObjs[i].ForceSetTarget(gamePlayerController.transform);
            }
            //ForceSetTarget
        }

        public void StartGame() {
            isPause = false;
            gameState = GameState.Fighting;
            Debug.Log("isPause = false");
        }



        void CheckPlayerDead()
        {

            if (this.gamePlayerController.isDead() && isPostDead == false)
            {

                HandlerGameOver(()=> { 

                });

            }
        }

        void HandlerGameOver(UnityAction onRelifeCallback) {

            isPostDead = true;
            if (isRelife == false)
            {
                isRelife = true;
                ShowRelifeUI(()=> {
                    isPostDead = false;
                    onRelifeCallback();
                });
            }
            else
            {

                //StartCoroutine(DelaySwitchScene());
                //gameManager.DoDelaySwitchScene();

                ShowResUI();
            }
        }

        async void ShowRelifeUI(UnityAction onRelifeCallback) {
            //RelifeUI
            //isRunningRelifeUI = true;
            var ui = await global::UIManager.CreateUI<RelifeUI>(null, "RelifeUI");

            ui.onRelifeClickAction = () =>
            {
                //isRunningRelifeUI = false;
                Destroy(ui.gameObject);

                //gamePlayerController.addHP(gamePlayerController.GetMaxHP());
                gamePlayerController.Relife();
                onRelifeCallback();
            };
            ui.onCancelClickAction = () =>
            {
                Destroy(ui.gameObject);
                //StartCoroutine(DelaySwitchScene());
                ShowResUI();
            };
        }

        void ShowResUI()
        {
            //C2S_STAGE_COMPLETE
            SocketDelegate.Instance.SendAck(GameOP.C2S_STAGE_COMPLETE, new Hashtable() {
                {"kills",KilledEnemys() },
                {"bossIdx",currentBossIdx },
                {"stage",StageStartData.STAGE_ID }
            }, async (data) => {

                var ui = await global::UIManager.CreateUI<GameWinUI>(null, "GameWinUI");

                DropData dropData = LitJson.JsonMapper.ToObject<DropData>(LitJson.JsonMapper.ToJson(data));
                ui.InitData(dropData, this);
                ui.onConfirmAction = () =>
                {

                    this.DoDelaySwitchScene();
                };
            }, (msg) =>
            {

            });

        }

        /*
        public void Pause()
        {
            isPause = true;
            Time.timeScale = 0f;
        }
        public void Resume()
        {
            isPause = true;
            Time.timeScale = 1f;
        }
        */

        IEnumerator ToBossState() {
            gameState = GameState.PlayingAnim;
            this.bossLeftTime = 120f;
            txtBossLeftTime.text = SecToHisTimeSpan((int)this.bossLeftTime);
            uiManager.lightImage.DOFade(1f, 0.2f);
            yield return new WaitForSeconds(0.2f);
            uiManager.lightImage.DOFade(0f, 0.2f);
            List<Unit> tmp = new List<Unit>();
            tmp.AddRange(enemys);
            tmp.ForEach((t) =>
            {
                t.KillMe();
            });
            yield return new WaitForSeconds(0.2f);
            this.uiManager.bossDisapareUI.SetActive(true);
            yield return new WaitForSeconds(2f);

            this.uiManager.bossDisapareUI.SetActive(false);


            /*
            Vector3 pos = gamePlayerController.transform.position + new Vector3(Random.Range(-10f,10f),0, Random.Range(-10f, 10f)).normalized*30f;

            GameObject go = Instantiate(unitPrefab.gameObject);
            go.SetActive(true);
            go.transform.position = pos;// new Vector3(posX, 1, posZ);
            Unit unit = go.GetComponent<Unit>();
            unit.ResetHP(24000);
            //go.GetComponent<Unit>().target = gamePlayerController.transform;
            unit.gameManager = this;
            AIBase phantomAI = go.AddComponent<PhantomAI>();
            phantomAI.gameManager = this;
            var handler = YooAsset.YooAssets.LoadAssetAsync<GameObject>("Phantom");

            yield return handler;

            GameObject goPrefab = (GameObject)handler.AssetObject;


            GameObject avatar = Instantiate(goPrefab);

            avatar.transform.SetParent(go.transform, false);
            avatar.transform.localPosition = new Vector3(0, -0.98f, 0);
            avatar.transform.localRotation = Quaternion.Euler(Vector3.zero);
            //avatar.transform.localScale = avatar.transform.localScale * 1.3f;
            unit.CacheEmmColor();
            enemys.Add(unit);
            uiManager.bossUI.SetActive(true);

            gameState = GameState.Boss;
            currentBoss = unit;*/

            yield return CreateBoss();



            Vector3 bossPos = currentBoss.transform.position;
            while (true) {

                this.uiManager.UpdateBossHP( currentBoss.GetHP(), currentBoss.GetMaxHP());

                yield return 1;

                this.bossLeftTime = this.bossLeftTime - Time.deltaTime;
                if (StageStartData.IS_TUTO_GAME)//教程关卡不让死亡
                {
                    this.bossLeftTime = this.bossLeftTime + Time.deltaTime;
                    //ToastUI.ShowMessage("请先完成关卡！");
                }
                if (this.bossLeftTime < 0)
                    this.bossLeftTime = 0;
                txtBossLeftTime.text = SecToHisTimeSpan((int)this.bossLeftTime);

                if (this.bossLeftTime <= 0) {
                    bool isRunningRelifeUI = true;
                    this.gamePlayerController.KillMe();
                    HandlerGameOver(()=> {
                        isRunningRelifeUI = false;
                        this.bossLeftTime = 120f;
                    });
                    //yield return null;
                    while (true) {
                        if (isRunningRelifeUI == false)
                        {
                            break;
                        }
                        else {
                            yield return 1;
                        }
                    }
                }

                    

                if (currentBoss == null)
                {
                    break;
                }
                else {
                    bossPos = currentBoss.transform.position;
                }
            }
            currentBossIdx++;
            var handlerChest = YooAsset.YooAssets.LoadAssetAsync<GameObject>("FightChest");

            yield return handlerChest;
            //FightChest




            GameObject chestPrefab = (GameObject)handlerChest.AssetObject;


            GameObject goChest = Instantiate(chestPrefab);

            goChest.transform.position = new Vector3(bossPos.x,0f, bossPos.z);

            yield return new WaitForSeconds(1f);
            var fightChest = goChest.GetComponent<FightChest>();
            fightChest.collectTarget = this.gamePlayerController.transform;
            yield return (fightChest.StartCoinAnimation(this));
             
            Destroy(fightChest.gameObject);

            uiManager.bossUI.SetActive(false);
            if (currentBossIdx == 3)
            {
                gameState = GameState.PlayingAnim;
                ShowResUI();
            }
            else {

                gameState = GameState.Fighting;

            }
            //
            //ShowResUI();

        }

        public static string SecToHisTimeSpan(int totalSeconds)
        {
            System.TimeSpan ts = System.TimeSpan.FromSeconds(totalSeconds);
            // 取出总小时，不用ts.Hours（ts.Hours只取0‑23，超过24会进到Days）
            long totalHours = (long)ts.TotalHours;
            int m = ts.Minutes;
            int s = ts.Seconds;
            return $"{m:D2}:{s:D2}";
        }
        IEnumerator CreateBoss() {


            Vector3 pos = gamePlayerController.transform.position + new Vector3(Random.Range(-10f, 10f), 0, Random.Range(-10f, 10f)).normalized * 20f;

            GameObject go = Instantiate(unitPrefab.gameObject);
            go.SetActive(true);
            go.transform.position = pos;// new Vector3(posX, 1, posZ);
            Unit unit = go.GetComponent<Unit>();
            unit.ResetHP(numUtil.maxBossHP*(currentBossIdx + 1));
            //go.GetComponent<Unit>().target = gamePlayerController.transform;
            unit.gameManager = this;
            AIBase aiBase = null;
            

            GameObject goPrefab = null;
            if (currentBossIdx == 0)
            {
                aiBase = go.AddComponent<PhantomAI>();
                aiBase.gameManager = this;
                var handler = YooAsset.YooAssets.LoadAssetAsync<GameObject>("Phantom");

                yield return handler;

                goPrefab = (GameObject)handler.AssetObject;

            }
            else if (currentBossIdx == 1)
            {
                //SpiderToxin

                aiBase = go.AddComponent<SpiderToxinAI>();
                aiBase.gameManager = this;
                var handler = YooAsset.YooAssets.LoadAssetAsync<GameObject>("SpiderToxin");

                yield return handler;

                goPrefab = (GameObject)handler.AssetObject;
            }
            else {

                aiBase = go.AddComponent<StingAI>();
                aiBase.gameManager = this;
                var handler = YooAsset.YooAssets.LoadAssetAsync<GameObject>("Sting");

                yield return handler;

                goPrefab = (GameObject)handler.AssetObject;
            }


            GameObject avatar = Instantiate(goPrefab);

            avatar.transform.SetParent(go.transform, false);
            avatar.transform.localPosition = new Vector3(0, -0.98f, 0);
            avatar.transform.localRotation = Quaternion.Euler(Vector3.zero);
            //avatar.transform.localScale = avatar.transform.localScale * 1.3f;
            unit.CacheEmmColor();
            enemys.Add(unit);
            uiManager.bossUI.SetActive(true);

            gameState = GameState.Boss;
            currentBoss = unit; 
        }


        void BossStateUpdate() { 
        
        }
        // Update is called once per frame
        void Update()
        {


            if (Input.GetKeyDown("t"))
            {
                //UIManager
                ShowResUI();
            }
            if (Input.GetKeyDown("g"))
            {
                //UIManager
                gamePlayerController.addHP(-1000);
            }
            if (Input.GetKeyDown("f")) {
                this.bossLeftTime = this.bossLeftTime - 30;
            }

            CheckPlayerDead();

            if (gameState == GameState.Waiting)
                return;
            if (gameState == GameState.PlayingAnim)
                return;

            if (gameState == GameState.Boss) {
                BossStateUpdate();
                return;
            }

            if (isPause)
                return;

            if (gamePlayerController.isDead())
                return;

            gameTime = gameTime + Time.deltaTime;

            NumUtil.Instance().ResetRunTime(gameTime);

            int sec = (int)gameTime;

            if (refreshBossDic.ContainsKey(sec) && refreshBossDic[sec] == false) {

                refreshBossDic[sec] = true;
                StartCoroutine(ToBossState());
                return;
            }
            //if(GameTime)//ToBossState()

            //Time.timeScale = timeScale;
            nextRefreshDelay = nextRefreshDelay - Time.deltaTime;
            if (nextRefreshDelay < 0) {
                nextRefreshDelay = nextRefreshDelay + numUtil.GetNextCreateEnemyDelay();
                int maxEnemyCfg = numUtil.GetMaxEnemyCount();
                if (enemys.Count < maxEnemyCfg) {
                    float posX = UnityEngine.Random.RandomRange(gamePlayerController.transform.position.x - 30, gamePlayerController.transform.position.x - 60);
                    float posZ = UnityEngine.Random.RandomRange(gamePlayerController.transform.position.z - 30, gamePlayerController.transform.position.z - 60);
                    int rnd = Random.Range(0, 100);
                    /*if (rnd > 75)
                    {
                        posX = UnityEngine.Random.RandomRange(gamePlayerController.transform.position.x + 30, gamePlayerController.transform.position.x + 60);
                        posZ = UnityEngine.Random.RandomRange(gamePlayerController.transform.position.z + 30, gamePlayerController.transform.position.z + 60);
                    }
                    else if (rnd > 50 && rnd <= 75)
                    {
                        posX = UnityEngine.Random.RandomRange(gamePlayerController.transform.position.x + 30, gamePlayerController.transform.position.x + 60);
                        posZ = UnityEngine.Random.RandomRange(gamePlayerController.transform.position.z - 30, gamePlayerController.transform.position.z - 60);
                    }
                    else if (rnd > 25 && rnd <= 50) {

                        posX = UnityEngine.Random.RandomRange(gamePlayerController.transform.position.x - 30, gamePlayerController.transform.position.x - 60);
                        posZ = UnityEngine.Random.RandomRange(gamePlayerController.transform.position.z + 30, gamePlayerController.transform.position.z + 60);
                    }*/

                    if (rnd > 75)
                    {
                        posZ = gamePlayerController.transform.position.z + 45;// UnityEngine.Random.RandomRange(gamePlayerController.transform.position.z - 30, gamePlayerController.transform.position.z - 60);
                        posX = UnityEngine.Random.RandomRange(gamePlayerController.transform.position.x - 30, gamePlayerController.transform.position.x + 30);
                    }
                    else if (rnd > 50 && rnd <= 75)
                    {
                        posZ = gamePlayerController.transform.position.z - 45;
                        posX = UnityEngine.Random.RandomRange(gamePlayerController.transform.position.x - 30, gamePlayerController.transform.position.x + 30);
                    }
                    else if (rnd > 25 && rnd <= 50)
                    {

                        posX = gamePlayerController.transform.position.x - 45;
                        posZ = UnityEngine.Random.RandomRange(gamePlayerController.transform.position.z - 30, gamePlayerController.transform.position.z + 30);
                    }
                    else {
                        posX = gamePlayerController.transform.position.x + 45;
                        posZ = UnityEngine.Random.RandomRange(gamePlayerController.transform.position.z - 30, gamePlayerController.transform.position.z + 30);
                    }



                    GameObject go = Instantiate(unitPrefab.gameObject);
                    go.SetActive(true);
                    go.transform.position = new Vector3(posX, 1, posZ);

                    go.GetComponent<Unit>().target = gamePlayerController.transform;
                    go.GetComponent<Unit>().gameManager = this;

                    GameObject enemyPrefab = null;


                    /*int randVal = Random.Range(0, 100);
                    if (randVal < 30)
                    {
                        enemyPrefab = cachePrefabs["Bee"];// Resources.Load("Prefab/Bee") as GameObject;
                    }
                    else if (randVal >= 30 && randVal < 60) {

                        enemyPrefab = cachePrefabs["Seed"]; //Resources.Load("Prefab/Seed") as GameObject;
                    }
                    else {
                        enemyPrefab = cachePrefabs["Mushroom"]; //Resources.Load("Prefab/Mushroom") as GameObject;
                    }*/
                    //string[] allKeys = new string[cachePrefabs.Keys.Count];
                    //cachePrefabs.Keys.CopyTo(allKeys, 0);

                    // 2. 随机索引 
                    //int randomIndex = Random.Range(0,allKeys.Length);

                    // 3. 拿到随机key
                    string randomKey = enabledEnemyModels[Random.Range(0, enabledEnemyModels.Count)];//  allKeys[randomIndex];
                    if (Random.Range(0, 100) <= 5) {
                        randomKey = rangedMonster[Random.Range(0, rangedMonster.Count)];
                    }

                    enemyPrefab = cachePrefabs[randomKey];
                    //enemyPrefab = cachePrefabs.Keys.get;

                    GameObject avatar = Instantiate(enemyPrefab);

                    avatar.transform.SetParent(go.transform,false);
                    avatar.transform.localPosition = new Vector3(0,-0.98f,0);
                    avatar.transform.localScale = avatar.transform.localScale * 1.3f;

                    Unit enemyUnit = go.GetComponent<Unit>();

                    enemyUnit.CacheEmmColor();
                    InitUtilPms initUtilPms = avatar.GetComponent<InitUtilPms>();
                    if (initUtilPms != null)
                    {
                        ShootSkill shootSkill = enemyUnit.InitShootSkill();
                        shootSkill.initShootDuration = initUtilPms.shootDuration;
                        shootSkill.bulletPosition = initUtilPms.shootPosition.transform;
                    }


                    //GetMaxHP()
                    enemys.Add(enemyUnit);
                    //Debug.Log("numUtil.GetMaxHP():"+ numUtil.GetMaxHP());
                    enemyUnit.ResetHP(numUtil.GetMaxHP());

                }
            
            }

            /*
            if (enemys.Count < 10) {
                float posX = UnityEngine.Random.RandomRange(gamePlayerController .transform.position.x - 30, gamePlayerController.transform.position.x + 30);
                float posZ = UnityEngine.Random.RandomRange(gamePlayerController.transform.position.z - 30, gamePlayerController.transform.position.z + 30);

                GameObject go = Instantiate(unitPrefab.gameObject);
                go.SetActive(true);
                go.transform.position = new Vector3(posX, 1, posZ);

                go.GetComponent<Unit>().target = gamePlayerController.transform;
                go.GetComponent<Unit>().gameManager = this;

                enemys.Add(go.GetComponent<Unit>());

                enemyCount--;

                EventMgr.Instance.Emit("OnNewEnemy", enemyCount);
            }*/
        }

        public int KilledEnemys() {
            return killdEnemys;
        }

        public void OnUnitDead(Unit deadUnit) {
            enemys.Remove(deadUnit);

            killdEnemys++;
            enemyCount--;

            EventMgr.Instance.Emit("OnNewEnemy", enemyCount);

            //if(deadUnit.is)
            //
            //SceneManager.LoadScene("snowscene");
        }

        public void DoDelaySwitchScene() {
            Time.timeScale = 1;
            StartCoroutine(DelaySwitchScene());
        }
        public float GameTime() {
            return gameTime;
        }

        IEnumerator DelaySwitchScene()
        {
            yield return new WaitForSeconds(1.0f);
            //SceneManager.LoadScene("LoadingScene");
            //YooAsset.YooAssets.load
            Time.timeScale = 0f;
            if (LoadingScene.fromScene.Equals("StartStory"))
            {
                LoadingScene.fromScene = "";
                LoadingScene.nextScene = "AfterStartStory";
            }
            else {
                LoadingScene.nextScene = "HomeScene";
            }
            
            SceneHandle sceneHandle = YooAssets.LoadSceneAsync("LoadingScene");
            yield return sceneHandle.Task;
            

        }

        public List<Unit> GetAllUnits() {
            var tmp = new List<Unit>();
            tmp.AddRange(enemys);
            tmp.Add(gamePlayerController);
            return tmp;
        }

        public Unit GetRandomEnemy()
        {
            if (enemys.Count == 0)
                return null;
            return enemys[Random.Range(0, enemys.Count)];
        }
        public Unit GetRandomEnemyInRange(float range)
        {
            if (enemys.Count == 0 || gamePlayerController.isDead())
                return null;

            List<Unit> tmpList = new List<Unit>();

            enemys.ForEach((enemy)=> {

                if (Vector3.Distance(enemy.transform.position, gamePlayerController.transform.position) <= range) {
                    tmpList.Add(enemy);
                }

            });
            if (tmpList.Count == 0) {
                return null;
            }
            return tmpList[Random.Range(0, tmpList.Count)];
            //return enemys[Random.Range(0, enemys.Count)];
        }

        public Unit GetClosedEnemy(Unit caster = null) {
            if (enemys.Count == 0)
                return null;

            if (caster != null && caster.team == 2)
                return this.gamePlayerController;

            float dis = 9999;
            Unit tar = null;
            foreach (var enemy in enemys) {
                float disEnemy = Vector3.Magnitude(this.gamePlayerController.transform.position - enemy.transform.position);
                if (disEnemy < dis) {
                    tar = enemy;
                    dis = disEnemy;
                }
            }
            /*
            enemys.Sort((Unit a , Unit b) => {
                return Mathf.CeilToInt(Vector3.Magnitude(this.gamePlayerController.transform.position - a.transform.position) - Vector3.Magnitude(this.gamePlayerController.transform.position - b.transform.position)*10000);
            });*/
            return tar;
        }
        public void OnExitClick() {
            if (StageStartData.IS_TUTO_GAME)
            {
                ToastUI.ShowMessage("请先完成关卡！");
            }
            else {
                ConfirmUI.CreateConfirmUI("确定退出吗？", () => {
                    DoDelaySwitchScene();
                }, () => {

                });
            }
            
        }
        private void OnDestroy()
        {
            StageStartData.IS_TUTO_GAME = false;
            EventMgr.Instance.RemoveListener("OnStartGame", OnStartGame);
            EventMgr.Instance.RemoveListener("CollectExps", CollectExps);
        }
    }

}