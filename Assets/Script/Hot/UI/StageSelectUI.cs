using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using cfg;
using YooAsset;

public class StageSelectUI : MonoBehaviour
{

    public GameObject topFrame;
    public GameObject rewardParent;
    public TMPro.TextMeshProUGUI txtStageName;
    public TMPro.TextMeshProUGUI txtRewardInfo;
    public GameObject goLock;
    public GameObject goAsyncImage;
    public GameObject goStart;
    public GameObject goClean;
    public GameObject goTxtDescr;

    public GameObject goRewardNode;
    private List<GameObject> rewardList = new List<GameObject>();

    private List<CacheData> animCacheData;


    Stage currentStageCfg;
    private void Awake()
    {
        animCacheData = new List<CacheData>();

        animCacheData.Add(new CacheData(goStart));
        animCacheData.Add(new CacheData(goClean));
        animCacheData.Add(new CacheData(goTxtDescr));
        animCacheData.Add(new CacheData(rewardParent));
        animCacheData.Add(new CacheData(topFrame));
        animCacheData.Add(new CacheData(goAsyncImage));
        animCacheData.Add(new CacheData(goAsyncImage));
        

    }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void PlayUIAnim() {

        animCacheData.ForEach((t) =>
        {
            t.go.transform.DOKill();
            t.go.transform.localScale = t.orgScale * 0.3f;
            t.go.transform.DOScale(t.orgScale, Random.Range(0.8f, 1.3f)).SetEase(Ease.OutBounce);
        });

    }
    public void InitData(Stage stageCfg) {
        currentStageCfg = stageCfg;

        txtStageName.text = stageCfg.Name;
        //print("UserDataExtra.Instance().userStage.level " + UserDataExtra.Instance().userStage.level);
        //print("stageCfg.Id " + stageCfg.Id);
        goLock.SetActive(
            UserDataExtra.Instance().userStage.level < stageCfg.Id
            );

        rewardList.ForEach((t) =>
        {
            Destroy(t);
        });
        rewardList.Clear();

        stageCfg.StageRewards.ForEach((t) =>
        {
            GameObject goNew = Instantiate(goRewardNode);
            goNew.SetActive(true);
            goNew.transform.SetParent(goRewardNode.transform.parent,false);
            rewardList.Add(goNew);
            goNew.GetComponent<CommonRewardNode>().InitWithData(t[0],t[1]);
        });
        goRewardNode.SetActive(false);


        PlayUIAnim();
    }

    public void OnLeftClick()
    {

        var pre = LoadingTable.Instance().Table.TableStage.DataList.Find((t) => {
            return t.Id == currentStageCfg.Id - 1;
        }); 
        if (pre == null)
            return;
        else {
            //currentStageCfg

            InitData(pre);
        }

        //InitData(null);
    }
    public void OnRightClick()
    {
        //InitData(null);

        var next = LoadingTable.Instance().Table.TableStage.DataList.Find((t)=> {
            return t.Id == currentStageCfg.Id + 1;
        });
        if (next == null)
            return;
        else
        {
            //currentStageCfg

            InitData(next);
        }
    }

    public   void OnCleanUpClick() {


        if (currentStageCfg.Id > UserDataExtra.Instance().userStage.level)
        {
            ToastUI.ShowMessage("未解锁");
            return;
        }

        if (UserDataExtra.Instance().userPhysic.GetPhysicInfo().physic < ConstData.PHYSIC_COST)
        {
            ToastUI.ShowMessage("体力不足");
            return;
        }
        SocketDelegate.Instance.SendAck(GameOP.C2S_STAGE_COMPLETE, new Hashtable() {
                {"kills",0 },
                {"bossIdx",0 },
                {"stage",currentStageCfg.Id }
            }, (data) => {

                RewardDisplayUI.ShowDropRewards(data,()=> { 
                
                });

            }, (msg) =>
            {

            });
    }

    public   void OnSelectClick() {


        if (currentStageCfg.Id > UserDataExtra.Instance().userStage.level)
        {
            ToastUI.ShowMessage("未解锁");
            return;
        }

        if (UserDataExtra.Instance().userPhysic.GetPhysicInfo().physic < ConstData.PHYSIC_COST)
        {
            ToastUI.ShowMessage("体力不足");
            return;
        }

        SceneTransAnim.StartTrans(async (ggg)=>{

            StageStartData.STAGE_ID = currentStageCfg.Id;
            StageStartData.HERO_ATTACK = UserDataExtra.Instance().userEquip.GetAttr(1);
            StageStartData.HERO_HP = UserDataExtra.Instance().userEquip.GetAttr(3) + 500;
            StageStartData.ENEMY_MAX_HP = currentStageCfg.EnemyHP;
            StageStartData.ENEMY_BOSS_HP = currentStageCfg.BossHP;
            StageStartData.ENEMY_ATK = currentStageCfg.EnemyAtk;

            var sceneHandler = YooAssets.LoadSceneAsync("LoadingScene");
            await sceneHandler.Task;
            sceneHandler.Release();
        });

    }

    class CacheData {
        public GameObject go;
        public Vector3 orgScale;

        public CacheData(GameObject go) {
            this.go = go;
            this.orgScale = go.transform.localScale;
        
        }
    }

}
