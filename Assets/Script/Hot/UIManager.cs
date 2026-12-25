using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Events;
using DG.Tweening;

public class UIManager : MonoBehaviour
{
    private UnityAction onEnd;
     
    public bool withAnim = true;

    public static int UI_NUM = 0;
    public async static Task<T> CreateUI<T>(Transform parent,string prefabName,   UnityAction onend = null) {

        //async
        EventSystemLockUtil.LockUI();
        if (parent == null) {
            parent = FindObjectOfType<DefaultCanvas>().transform;
        }
        var handler = YooAsset.YooAssets.LoadAssetAsync<GameObject>(prefabName);
        await handler.Task;
        GameObject goUI = handler.InstantiateSync();
        goUI.transform.SetParent(parent,false);
        EventSystemLockUtil.UnLockUI();
        /*
        if (onCreate != null) {
            onCreate();
        }*/

        var uiManager = goUI.GetComponent<UIManager>();
        if (uiManager != null)
            uiManager.onEnd = onend;
        else
            throw new Exception("没有UIManager 组件");
        AddNumVal(1);
        return goUI.GetComponent<T>();
    }


    public UnityAction GetOnEndAction() {
        return this.onEnd;
    }

    public void CleanOnEndAction() {
        this.onEnd = null;
    }

    public void OnCloseClick() {

        Destroy(gameObject);
    }

    private void Start()
    {
        if (withAnim) {
            transform.localScale = new Vector3(1.2f, 1.2f, 1f);
            transform.DOScale(new Vector3(1f, 1f, 1f), 0.3f).SetEase(Ease.OutBounce);
        }
        
        //transform.do

    }

    private void OnDestroy()
    {
        //UI_NUM--;
        AddNumVal(-1);
        if (onEnd != null)
            onEnd();
    }

    public static void AddNumVal(int val) {

        UI_NUM = UI_NUM + val;

        EventMgr.Instance.Emit("OnUINumUpdate", null);
    
    }

}
