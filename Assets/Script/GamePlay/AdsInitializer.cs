//using CrazyGames;
using System;
using UnityEngine;
using UnityEngine.Advertisements;

public class AdsInitializer : MonoBehaviour, IUnityAdsInitializationListener, IUnityAdsLoadListener, IUnityAdsShowListener
{
    string _androidGameId = "5751451";
    string _iOSGameId = "5751450";
    bool _testMode = true;
    private string _gameId;




    string _androidAdUnitId = "Rewarded_Android";
    string _iOSAdUnitId = "Rewarded_iOS";
    string _adUnitId = null;

    static AdsInitializer _instance = null;

    Action<bool> onendAction;

    public static AdsInitializer Instance() {
        if (_instance == null) {
            GameObject go = new GameObject("AdsInitializer");
            _instance = go.AddComponent<AdsInitializer>();
        }
        return _instance;
    }

    void Awake()
    {

#if UNITY_IOS
        _adUnitId = _iOSAdUnitId;
#elif UNITY_ANDROID
        _adUnitId = _androidAdUnitId;
#endif
        if (!UnityEngine.Application.isEditor) {
            _testMode = false;
        }

        DontDestroyOnLoad(gameObject);
        InitializeAds();
    }

    public void InitializeAds()
    {


#if UNITY_IOS
            _gameId = _iOSGameId;
#elif UNITY_ANDROID
        _gameId = _androidGameId;
#elif UNITY_EDITOR
            _gameId = _androidGameId; //Only for testing the functionality in the Editor
#endif

        if (Application.platform == RuntimePlatform.WebGLPlayer) {
            return;
        }
        if (!Advertisement.isInitialized && Advertisement.isSupported)
        {
            Advertisement.Initialize(_gameId, _testMode, this);
        }
    }


    public void OnInitializationComplete()
    {
        Debug.Log("Unity Ads initialization complete.");
    }

    public void OnInitializationFailed(UnityAdsInitializationError error, string message)
    {
        Debug.Log($"Unity Ads Initialization Failed: {error.ToString()} - {message}");
    }

    public void PlayRewardADS(Action<bool> onend) {
        //onend();
        if (Application.platform == RuntimePlatform.WebGLPlayer)
        {
            // for rewarded ad use CrazyAdType.Rewarded
            /*CrazySDK.Ad.RequestAd(CrazyAdType.Midgame, () =>
            {
                
            }, (error) =>
            {
                onend(false);
                
            }, () =>
            {
                onend(true);
                
            });*/
            //onend(true);
            return;
        }
        if (Application.isEditor)
        {
            onend(true);
        }
        else {
            EventMgr.Instance.Emit("StartLoadingAD",null);
            Advertisement.Load(_adUnitId, this);
            onendAction = onend;
        }
        

    }

    public void OnUnityAdsAdLoaded(string placementId)
    {
        EventMgr.Instance.Emit("LoadingADEnd", null);
        //throw new NotImplementedException();
        Advertisement.Show(_adUnitId, this);

    }

    public void OnUnityAdsFailedToLoad(string placementId, UnityAdsLoadError error, string message)
    {
        //throw new NotImplementedException();
        this.onendAction(false);
    }

    public void OnUnityAdsShowFailure(string placementId, UnityAdsShowError error, string message)
    {
        //throw new NotImplementedException();
        this.onendAction(false);
    }

    public void OnUnityAdsShowStart(string placementId)
    {
        //throw new NotImplementedException();
    }

    public void OnUnityAdsShowClick(string placementId)
    {
        //throw new NotImplementedException();
    }

    public void OnUnityAdsShowComplete(string placementId, UnityAdsShowCompletionState showCompletionState)
    {
        //throw new NotImplementedException();

        if (showCompletionState.Equals(UnityAdsShowCompletionState.COMPLETED))
        {
            this.onendAction(true);
        }
        else {
            this.onendAction(false);
        }
    }
    void OnDestroy() {

        _instance = null;
    }
}