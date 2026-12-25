using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
public class SoundManager : MonoBehaviour
{

    public float seVolumn = 1.0f;
    public float bgmVolumn = 1.0f;
    public bool bgmEnable = true;
    public bool seEnable = true;
    static SoundManager _ins;
    private string currentBgm = "";
    public static SoundManager Instance() {
        return _ins;
    }

    private void Awake()
    {
        _ins = this;
    }
    private float defaltVal = 0.134f;//0.353f;//0.134f
    // Start is called before the first frame update
    void Start()
    {
        DontDestroyOnLoad(gameObject);

        seVolumn = PlayerPrefs.GetFloat("seVolumn", 1.0f);
        bgmVolumn = PlayerPrefs.GetFloat("bgmVolumn", 1.0f);
        bgmEnable = PlayerPrefs.GetInt("BGMEnable",  1 ) == 1?true:false;
        seEnable = PlayerPrefs.GetInt("SEEnable", 1) == 1 ? true : false;
        SetBGMEnable(bgmEnable);
        ResetBGM(bgmVolumn);
    }

    public void ResetSE(float val)
    {
        seVolumn = val;
        PlayerPrefs.SetFloat("seVolumn", val);
    }
    public void ResetBGM(float val)
    {
        bgmVolumn = val;
        if (bgmEnable) {
            GetComponent<AudioSource>().volume = defaltVal * bgmVolumn;
        }
        

        PlayerPrefs.SetFloat("bgmVolumn", val);
    }

    public void SetBGMEnable(bool _enable)
    {
        bgmEnable = _enable;
        PlayerPrefs.SetInt("BGMEnable", _enable ? 1 : 0);
        if (bgmEnable)
        {
            GetComponent<AudioSource>().volume = defaltVal * bgmVolumn;
        }
        else {
            GetComponent<AudioSource>().volume = 0f;
        }
    }
    public void SetSEEnable(bool _enable)
    {
        seEnable = _enable;

        PlayerPrefs.SetInt("SEEnable", _enable ? 1 : 0);
        if (seEnable)
        {
            //GetComponent<AudioSource>().volume = 0.134f * bgmVolumn;
            seVolumn = PlayerPrefs.GetFloat("seVolumn", 1.0f);
        }
        else
        {
            seVolumn = 0f;
        }
    }

    public float GetSEVal() {
        if (seEnable)
            return seVolumn*1.3f;
        else {
            return 0f;
        }
    }

    public float GetBGMVal() {
        return bgmVolumn;
    }

    public void PlayBGM(AudioClip clip,float val = 0.0f) {
        GetComponent<AudioSource>().clip = clip;
        GetComponent<AudioSource>().enabled = false;
        GetComponent<AudioSource>().enabled = true;
        GetComponent<AudioSource>().loop = true;
        if (val > 0.0f)
        {
            GetComponent<AudioSource>().volume = val;
        }
        else {
            GetComponent<AudioSource>().volume = GetBGMVal()*defaltVal;
        }
    }
    public void FadeBGMTo(float val) { 
        GetComponent<AudioSource>() .DOFade(val, 0.3f);
    }
    public void RemoveBGM() {
        currentBgm = "";
        GetComponent<AudioSource>().clip = null;

    }

    public async void PlaySE(string audioName)
    {
        var handler = YooAsset.YooAssets.LoadAssetAsync<AudioClip>(audioName);
        if (handler.IsValid)
        {

            await handler.Task;
            if (this == null)
                return; 
            PlaySE((AudioClip)handler.AssetObject);
        }

    }
    public void PlaySE(AudioClip audioClip) {
        AudioSource audioSource = GetComponent<AudioSource>();
        audioSource.PlayOneShot(audioClip, SoundManager.Instance().GetSEVal());
    }

    public async void  PlayBGM(string bgm,float val = 0.0f) {
        if (bgm.Equals(currentBgm))
            return;
        currentBgm = bgm;
        var handler = YooAsset.YooAssets.LoadAssetAsync<AudioClip>(bgm);
        if (handler.IsValid)
        {

            await handler.Task;
            if (this == null)
                return;
            //AudioSource audioSource = GetComponent<AudioSource>(); 
            //audioSource.PlayOneShot((AudioClip)handler.AssetObject, SoundManager.Instance().get());
            PlayBGM((AudioClip)handler.AssetObject, val);
        }


    }



    // Update is called once per frame
    void Update()
    {
        
    }
}
