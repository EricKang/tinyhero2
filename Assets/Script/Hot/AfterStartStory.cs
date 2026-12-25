using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using YooAsset;

public class AfterStartStory : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SwitchToHomeScene() {
        StartCoroutine(SwitchScene());
    }

    IEnumerator SwitchScene() {

        LoadingScene.nextScene = "HomeScene";
        SceneHandle sceneHandle = YooAssets.LoadSceneAsync("LoadingScene");
        yield return sceneHandle.Task;
    }
}
