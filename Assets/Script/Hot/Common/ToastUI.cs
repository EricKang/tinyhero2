using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class ToastUI : MonoBehaviour
{
    public TMPro.TextMeshProUGUI txtMsg;
    public static async void ShowMessage(string msg) {

        var handler =  YooAsset.YooAssets.LoadAssetAsync<GameObject>("ToastUI");
        await handler.Task;
        GameObject go = handler.InstantiateSync();
        DefaultCanvas defaultCanvas = GameObject.FindAnyObjectByType<DefaultCanvas>();
        go.transform.SetParent(defaultCanvas.transform,false);
        go.transform.localPosition = go.transform.localPosition + new Vector3(0,100f,0f);
        go.GetComponent<ToastUI>().txtMsg.text = msg;
        go.GetComponent<RectTransform>().DOBlendableLocalMoveBy(new Vector3(0,100f,0f), 0.3f).SetDelay(1.0f).onComplete = () =>
        {
            Destroy(go);
        };
        
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
