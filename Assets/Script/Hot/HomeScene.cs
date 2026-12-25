using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using YooAsset;

public class HomeScene : MonoBehaviour
{

    public TMPro.TextMeshProUGUI txtCurrentStage;

    public GameObject powerNumGO;
    private int cacheNum;

    public GameObject leftBarGO;
    public GameObject addResTestBtn;
    //public TMPro.TextMeshProUGUI txtNickName;

    // Start is called before the first frame update
    void Start()
    {
        txtCurrentStage.text = LoadingTable.Instance().Table.TableStage.DataMap[(int)UserDataExtra.Instance().userStage.level].Name;
        var ins = MissionNoticeListener.Instance;
        RefreshData();

        SoundManager.Instance().PlayBGM("homeLoop3");

        cacheNum = (int)UserDataExtra.Instance().userPower.power;
        if (!Application.isEditor) {
            addResTestBtn.SetActive(false);
        }
    }

    // Update is called once per frame
    void Update()
    {
        RefreshData();

        if (cacheNum != (int)UserDataExtra.Instance().userPower.power) {

            cacheNum = (int)UserDataExtra.Instance().userPower.power;

            GameObject goNew = Instantiate(powerNumGO);
            goNew.transform.SetParent(powerNumGO.transform.parent,false);
            goNew.SetActive(true);
            var pn = goNew.GetComponentInChildren<PowerNum>();
            pn.ResetData(cacheNum);

            StartCoroutine(DelayDestroy(2f,()=> {
                Destroy(goNew);
            }));
        }


        leftBarGO.SetActive( UserDataExtra.Instance().userRes.adTime == 0 || UserDataExtra.Instance().userRes.adTime == 1);
    }



    IEnumerator DelayDestroy(float delayTime, UnityAction onTimeAction) {
        yield return new WaitForSeconds(delayTime);

        onTimeAction();

    }

    void RefreshData() {
        //PhysicInfo physicInfo = UserDataExtra.Instance().userPhysic.GetPhysicInfo();
        //txtPhysic.text = physicInfo.physic + "/100";

        /*txtNickName.text = UserDataExtra.Instance().GetDefaultName(UserDataExtra.Instance().userBasic.id,"");*/
    }

    public async void OnStartClick() {


        var ui = await UIManager.CreateUI<StageSelectUI>(null, "StageSelectUI");
        ui.InitData(
            LoadingTable.Instance().Table.TableStage.DataList.Find((t) => {
                return t.Id == UserDataExtra.Instance().userStage.level;
            })
            );
        /*
            var sceneHandler = YooAssets.LoadSceneAsync("LoadingScene");
            await sceneHandler.Task;
            sceneHandler.Release();*/

        /**/
    }

    public async void OnTalentClick() {
        await UIManager.CreateUI<TalentUI>(null, "TalentUI");

    }

    public void AddDebugRes() {
        SocketDelegate.Instance.SendAck(GameOP.C2S_GET_PHYSIC, null,  (data) => {

            /*
            DropData dropData = LitJson.JsonMapper.ToObject<DropData>(LitJson.JsonMapper.ToJson(data));
            var ui = await UIManager.CreateUI<RewardDisplayUI>(null, "RewardDisplayUI", () => { });
            ui.ShowRewards(dropData, () =>
            {
                Destroy(gameObject);
            });*/
            //RewardDisplayUI
            RewardDisplayUI.ShowDropRewards(data,()=> { 
            
            });
        }, (msg) => { });
    }

    public async void OnEquipClick() {
        await UIManager.CreateUI<EquipUI>(null, "EquipUI");
    }

    public async void OnIdleClick() {
        //IdleUI
        await UIManager.CreateUI<IdleUI>(null, "IdleUI");
    }

    public async void OnMissionClick() {
        await UIManager.CreateUI<MissionUI>(null, "MissionUI");
    }

    public async void OnSliderBarClick() {
        await UIManager.CreateUI<SliderBarUI>(null, "SliderBarUI");
    }
    private void OnDestroy()
    {
        SoundManager.Instance().RemoveBGM();
    }
}
