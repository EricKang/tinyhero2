using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using UnityEngine.Events;
using TTSDK;
//using GamePlay;
using DG;

namespace GamePlay { 

    public class UIManager : MonoBehaviour
    {

        public Camera gameCamera;
        public Camera uiCamera;

        public TMPro.TextMeshProUGUI txtLv;
        public TMPro.TextMeshProUGUI txtHP;
        public TMPro.TextMeshProUGUI txtTime;
        public Image expBar;
        public Image lvPct;
        public Image myHpPct;

        public GameObject joystick;

        public GameObject startGamePanel;

        public GameObject loadingADPanel;

        public Transform txtParentNode;

        public SelectSkillPanel selectSkillPanel;
        float currentCollectVal = 0f;
        private int score;
        private int maxScore = 0;
        private float scoreTimes = 1.0f;

        public TMPro.TextMeshProUGUI txtScore;

        public GameObject txtAnimPrefab;
        public bool sdkInited = false;

        public GameObject btnAddReward;
        public SliderBarUI sliderBarUI;
        public GameObject btnRewardCollect;
        private bool isRewardCollectUsed = false;
        public GameObject doubleStartButton;

        public GameManager gameManager;

        public GameObject bossUI;
        public TMPro.TextMeshProUGUI txtBossHP;
        public Image imgBossHPPct;
        public GameObject bossDisapareUI;
        public Image lightImage;
        public GameObject darkImg;
        private void Awake()
        {

            //AdsInitializer.Instance();
            /*
            TT.InitSDK((int code, ContainerEnv env) =>
            {
                if (code == 0)
                {
                    sdkInited = true;
                    Debug.Log("SDK初始化成功，宿主：" + env.m_HostEnum);
                    // 监听从侧边栏启动游戏的回调（领奖励核心）

                    TT.CheckScene(TTSideBar.SceneEnum.SideBar, b =>
                    {
                        Debug.Log("check scene success，" + b);

                        TT.GetAppLifeCycle().OnShow += OnGameShow;
                    }, () =>
                    {
                        Debug.Log("check scene complete");
                    }, (errCode, errMsg) =>
                    {
                        Debug.Log($"check scene error, errCode:{errCode}, errMsg:{errMsg}");
                    });


                }
                else
                {
                    Debug.LogError("SDK初始化失败：" + code);
                }
            });
            */

            EventMgr.Instance.AddListener("OnReduceHP", OnReduceHP);
        
            EventMgr.Instance.AddListener("RefreshExp", RefreshExp);
            EventMgr.Instance.AddListener("OnNewEnemy", OnNewEnemy);
            EventMgr.Instance.AddListener("OnLevelUp", OnLevelUp);
            EventMgr.Instance.AddListener("OnCharacterHPChange", OnCharacterHPChange);
            EventMgr.Instance.AddListener("OnSkillSelected", OnSkillSelected);
            EventMgr.Instance.AddListener("LoadingADEnd", LoadingADEnd);
            EventMgr.Instance.AddListener("StartLoadingAD", StartLoadingAD);

            //LoadingADEnd 

            /*startGamePanel.SetActive(true);
            doubleStartButton.transform.DOScale(new Vector3(1.1f, 1.1f, 1.1f), 0.3f).SetLoops(-1,LoopType.Yoyo);*/
            darkImg.SetActive(true);
            txtScore.text = "分数：0";
#if UNITY_ANDROID
            maxScore = 0;
#elif UNITY_WEBGL
            maxScore = TT.PlayerPrefs.GetInt("MaxScore", 0);
#endif



            SceneTransAnim.StartTrans((darkGO)=> {
                
                
                StartCoroutine(SaveMaxScore());
                StartCoroutine(StartAnimEnd());
                Destroy(darkGO);
            },true,()=> {
                darkImg.SetActive(false);
            });
        }
        /*
        IEnumerator DarkFadeOut() {
            var handler = YooAsset.YooAssets.LoadAssetAsync<GameObject>(prefabName);
            yield return handler;
            GameObject goPrefab = (GameObject)handler.AssetObject;

        }*/

        IEnumerator StartAnimEnd()
        {
            startGamePanel.SetActive(true);
            yield return new WaitForSeconds(1.5f);
            startGamePanel.SetActive(false);
            OnStartClick();
        }


        IEnumerator SaveMaxScore() {
            while (true) {
                yield return new WaitForSeconds(3f);
#if UNITY_WEBGL
                TT.PlayerPrefs.SetInt("MaxScore", maxScore);
#endif
            }
        }
        //public TMPro.TextMeshProUGUI txtHp;
        // Start is called before the first frame update
        void Start()
        {

            selectSkillPanel.gameObject.SetActive(false);
            loadingADPanel.SetActive(false);
        }
        /*
        void OnGameShow(Dictionary<string, object> param  ) {
            if (param.ContainsKey("location") && "sidebar_card".Equals(param["location"].ToString())) { 
            
            }
        }*/
        /*void OnGameStart(string eventName ,object data) {

        

        }*/
        public void UpdateBossHP(int hp,int maxHP) {


            imgBossHPPct.rectTransform.sizeDelta = new Vector2(4000f*(hp/(maxHP*1.0f)), 256f);
            txtBossHP.text = (hp < 0 ? 0 : hp) +"/"+maxHP;
        }
        void StartLoadingAD(string eventName, object eventObj) {

            loadingADPanel.SetActive(true);
        }

        void LoadingADEnd(string eventName,object eventObj) {
            loadingADPanel.SetActive(false);
        }

        public void OnDoubleStartClick() {

            UnityAction onend = () =>
            {
                print("On Start Click onend");
                startGamePanel.SetActive(false);
                //startGamePanel.SetActive(false);
                //joystick.SetActive(true);
                scoreTimes = 2f;
                EventMgr.Instance.Emit("OnStartGame", new Hashtable() { { "double",1} });
            };


            if (Application.isEditor)
            {
                onend();
            }
            else
            {
                //EventMgr.Instance.Emit("StartLoadingAD",null);
                //Advertisement.Load(_adUnitId, this);
                UnityAction onendAction = onend;

                var param = new CreateRewardedVideoAdParam { AdUnitId = "1ip2e31v7m3403dd5i" };
                TTRewardedVideoAd ad1 = TT.CreateRewardedVideoAd(param);

                ad1.OnLoad += () =>
                {
                    //EventMgr.Instance.Emit("LoadingADEnd", null);
                    //ad1.Show();
                    Debug.Log("OnLoadOnLoadOnLoadOnLoadOnLoad");
                };
                ad1.OnClose += (succ, code) =>
                {
                    Debug.Log("OnCloseOnCloseOnCloseOnClose" + succ + "  " + code);
                    if (succ)
                        onendAction();
                };
                ad1.Show();
                //onendAction();
            }
        }

        public void OnStartClick()
        {
            UnityAction onend = () =>
            {
                print("On Start Click onend");
                startGamePanel.SetActive(false);
                //startGamePanel.SetActive(false);
                //joystick.SetActive(true);

                EventMgr.Instance.Emit("OnStartGame", null);
            };

            onend();
            /*
            if (Application.platform == RuntimePlatform.IPhonePlayer)
            {

                startGamePanel.SetActive(false);
                //startGamePanel.SetActive(false);
                //joystick.SetActive(true);

                EventMgr.Instance.Emit("OnStartGame", null);
            }
            else { 
        
                startGamePanel.GetComponentInChildren<Button>().interactable = false;

                //loadingADPanel.SetActive(true);
                AdsInitializer.Instance().PlayRewardADS((bool isSuccess)=> {
                    //loadingADPanel.SetActive(false);
                    if (isSuccess)
                    {
                        startGamePanel.SetActive(false);
                        //startGamePanel.SetActive(false);
                        //joystick.SetActive(true);

                        if (Application.platform == RuntimePlatform.WebGLPlayer) {
                            joystick.SetActive(false);
                        }

                        EventMgr.Instance.Emit("OnStartGame", null);
                    }
                    else {
                
                        startGamePanel.GetComponentInChildren<Button>().interactable = true;
                        startGamePanel.SetActive(true);
                        if (Application.isEditor) {
                            startGamePanel.SetActive(false);
                        }
                    }
                });
            }

            */

        }

        public void OnSliderBarClick() {
        
            Time.timeScale = 0f;
            sliderBarUI.gameObject.SetActive(true);
            sliderBarUI.onClose = () => {
                Time.timeScale = 1f;
            };
        }

        private void FixedUpdate()
        {
        
        }

        void OnReduceHP(string eventName, object eventData) {

            Hashtable pms = (Hashtable)eventData;

            Vector3 wordPos = (Vector3)pms["worldPos"];

            int _hp = (int)pms["hp"];

            string txt = _hp > 0 ? "+" + _hp : (-1 * _hp).ToString();

            Vector3 screenPos = wordPositionToUIPosition(wordPos);

            GameObject goHP = Instantiate(txtAnimPrefab) as GameObject; //Instantiate(Resources.Load("Prefab/TxtAnim") as GameObject);
            goHP.GetComponent<TMPro.TextMeshProUGUI>().text = txt;
            goHP.SetActive(true);

            goHP.transform.SetParent(txtParentNode, false);

            goHP.transform.position = screenPos;

            goHP.transform.localPosition = goHP.transform.localPosition;// + new Vector3(Random.Range(-20, 20), Random.Range(-20, 20),0);
            if (pms.ContainsKey("hitCount")) {
                int hitCount = (int)pms["hitCount"];
                goHP.transform.localPosition = goHP.transform.localPosition + new Vector3( 0 , hitCount*20f, 0);
            }
            goHP.GetComponent<TextAnim>().enabled = true;
            //goHP.transform.SetParent(txtParentNode,false);
            //StartCoroutine(goHP.GetComponent<TextAnim>().runAnim());
            if (_hp < 0) {
                score = score + (int)(Mathf.Abs(_hp) * scoreTimes);
                if (score > maxScore) {
                    maxScore = score;
                }
                txtScore.text = "最高分："+ maxScore+" 分数：" +score;
            }
        
        }

        void OnCharacterHPChange(string eventName, object eventData) {
            //0.9875001
            Hashtable pms = (Hashtable)eventData;
            int _hp = (int)pms["hp"];
            int maxHP = (int)pms["maxHP"];

            float pct = (_hp * 1.0f) / (maxHP*1.0f);

            myHpPct.transform.DOScaleX(pct * 0.9875f, 0.1f);

            txtHP.text = _hp + "/" + maxHP;
        }

        void OnLevelUp(string eventName, object eventData) {

            StartCoroutine(WhileEnableUI(()=> {
                Time.timeScale = 0;

                selectSkillPanel.DisplaySkills();
            }));

            

        }

        IEnumerator WhileEnableUI(UnityAction action) {
            while (true) {
                if (
                    gameManager.GetGameState() == GameManager.GameState.PlayingAnim
                    ||
                    gameManager.gamePlayerController.isDead()
                    )
                {
                    yield return 1;
                }
                else {
                    break;
                }
            }
            action();
        }


        void OnSkillSelected(string eventName, object eventData) {

            Time.timeScale = 1;

            selectSkillPanel.HideMe();
        }
        void OnNewEnemy(string eventName, object eventData) {
            currentCollectVal = currentCollectVal + 1;
            //currentCollectVal = Mathf.Min(1 - ((int)eventData) / 300.0f, 1);
            lvPct.transform.DOScaleX(Mathf.Min(currentCollectVal/300.0f, 1), 0.1f);
        }

        void RefreshExp(string eventName, object eventData) {
            Hashtable pms = (Hashtable)eventData;
            txtLv.text = pms["lv"].ToString();
            int exp = (int)pms["exp"];
            int total = (int)pms["total"];

            //expBar.transform.localScale = new Vector3((exp * 1.0f)/total, expBar.transform.localScale.y, expBar.transform.localScale.z);
            expBar.transform.DOScale(new Vector3((exp * 1.0f) / total, expBar.transform.localScale.y, expBar.transform.localScale.z), 0.3f);
        }

        // Update is called once per frame
        void Update()
        {
            //GameTime()
            txtTime.text = Mathf.Ceil(gameManager.GameTime()) + "";// l Mathf.Ceil(Time.time) +"";
            Shader.SetGlobalFloat("_PhysicTime", Time.unscaledTime);


            //btnAddReward.gameObject.SetActive(SDKManager.Instance().IsSliderBarShow());


            /*btnRewardCollect.SetActive(
                SDKManager.Instance().rewardState == 2 && isRewardCollectUsed == false
                
                );*/
        }


        public Vector3 wordPositionToUIPosition(Vector3 wordPos) {
            if (gameCamera == null) {
                Debug.Log("gameCamera is null");
            }
            Vector3 screenPosition = gameCamera.WorldToScreenPoint(wordPos);

            return uiCamera.ScreenToWorldPoint(screenPosition);
    
        }

        public void OnCollectClick() {
            if (currentCollectVal >= 300.0f) {
                currentCollectVal = 0;
                EventMgr.Instance.Emit("CollectExps",null);
            }
        }

        public void OnRewardCollectClick() {
            isRewardCollectUsed = true;//每局只能用一次
            EventMgr.Instance.Emit("CollectExps", null);
        }

        private void OnDestroy()
        {
            EventMgr.Instance.RemoveListener("OnReduceHP", OnReduceHP); 
            EventMgr.Instance.RemoveListener("RefreshExp", RefreshExp);
            EventMgr.Instance.RemoveListener("OnNewEnemy", OnNewEnemy);
            EventMgr.Instance.RemoveListener("OnLevelUp", OnLevelUp);
            EventMgr.Instance.RemoveListener("OnCharacterHPChange", OnCharacterHPChange);
            EventMgr.Instance.RemoveListener("OnSkillSelected", OnSkillSelected);
            EventMgr.Instance.RemoveListener("LoadingADEnd", LoadingADEnd);
            EventMgr.Instance.RemoveListener("StartLoadingAD", StartLoadingAD);
        }
    }

}
