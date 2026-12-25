using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using YooAsset;

[RequireComponent(typeof(Image))]
public class AsyncImage : MonoBehaviour
{
    private string orgName = "";

    public bool autoNativeSize = false;
    AssetHandle currentHandler;
    private Coroutine cor;
    public void ResetSpriteWithName(string name) {

        if (orgName.Equals(name)) {
            return;
        }
        orgName = name;
        //if (cor != null)
        //    StopCoroutine(cor);
        //cor = StartCoroutine(LoadImg(name));
        if (string.IsNullOrEmpty(name))
        {

            GetComponent<Image>().color = new Color(1, 1, 1, 0);
        }
        else {
            LoadImgAsync(name);
        }
        
    }

    async void LoadImgAsync(string imag) {
        if (currentHandler != null && !currentHandler.IsDone) {
            currentHandler.Release();
            currentHandler = null;
        }
        
        currentHandler = YooAsset.YooAssets.LoadAssetAsync<Sprite>(imag);
        Color color = GetComponent<Image>().color;
        GetComponent<Image>().color = new Color(1, 1, 1, 0);
        await currentHandler.Task;
        if (this != null) {
            GetComponent<Image>().sprite = (Sprite)currentHandler.AssetObject;
            GetComponent<Image>().color = new Color(color.r, color.g, color.b,1);

            if (autoNativeSize)
                GetComponent<Image>().SetNativeSize();

        }
            
    }
    /*
    IEnumerator LoadImg(string imgName) {
        Color color = GetComponent<Image>().color;
        GetComponent<Image>().color = new Color(1, 1, 1, 0);
        var handler = YooAsset.YooAssets.LoadAssetAsync<Sprite>("aaaaaa");
        print("load img start");
        yield return handler;
        print("load img end");
        if (this == null)
            yield return null;
        if (handler.IsValid) {
            GetComponent<Image>().sprite = (Sprite)handler.AssetObject;
            GetComponent<Image>().color = color;
        }
            
    
    }*/
}
