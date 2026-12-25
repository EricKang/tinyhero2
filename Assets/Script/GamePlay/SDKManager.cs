using System.Collections;
using System.Collections.Generic;
using TTSDK;
using UnityEngine;

public class SDKManager : MonoBehaviour
{

    static SDKManager _ins;
    public static SDKManager Instance() {

        if (_ins == null) {
            GameObject goNew = new GameObject("SDKManager");
            _ins = goNew.AddComponent<SDKManager>();
        }
        return _ins;
    }

    public bool sdkInited = false;
    //public bool isSliderBarShow = false;
    public int rewardState = 3;//0功能可用  1 可以领取奖励， 2 以及领取了 ， 3没有这个功能

    string cacheKey = "sidebar_reward_claimed2";
    private void Awake()
    {
        DontDestroyOnLoad(gameObject);

        TT.InitSDK((int code, ContainerEnv env) =>
        {
            if (code == 0)
            {
                sdkInited = true;
                Debug.Log("SDK初始化成功，宿主：" + env.m_HostEnum);

                TT.CheckScene(TTSideBar.SceneEnum.SideBar, b =>
                {
                    Debug.Log("check scene success，" + b);
                    if (b)
                    {

                        // 监听从侧边栏启动游戏的回调（领奖励核心）
                        int hasClaim = TT.PlayerPrefs.GetInt(cacheKey, 0);
                        rewardState = hasClaim;
                        if (hasClaim != 2)
                        {
                            //isSliderBarShow = true;

                        }
                        else { 
                        }
                        
                        TT.GetAppLifeCycle().OnShow += OnGameShow;
                    }
                    else
                    {
                        rewardState = 3;
                    }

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
    }
    public void LoginToTT() {
        /*TT.Login((code, anonymousCode, isLogin) =>
        {

        }, (errMsg) =>
        {
            ToastUI.ShowMessage(errMsg);
        });*/
    }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    void OnGameShow(Dictionary<string, object> param)
    {
        print("OnGameShowOnGameShowOnGameShowOnGameShowOnGameShow");
        if((param["launchFrom"].ToString() == "homepage" && param["location"].ToString() == "sidebar_card"))
        //if (param.ContainsKey("location") && "sidebar_card".Equals(param["location"].ToString()))
        {
            //isSliderBarShow = true;
            TT.PlayerPrefs.SetInt(cacheKey, 1);
            rewardState = 1;
            TT.PlayerPrefs.Save();
        }
    }

    public void SetRewardComplete() {
        TT.PlayerPrefs.SetInt(cacheKey, 2);
        TT.PlayerPrefs.Save();
        rewardState = 2;
    }

    public bool IsSliderBarShow (){
        return rewardState <= 1;
    }

}
