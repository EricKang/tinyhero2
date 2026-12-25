using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using YooAsset;

public class LoadingScene : MonoBehaviour
{
    public static string nextScene;
    public static string fromScene = "";
    // Start is called before the first frame update
    void Start()
    {
        //EventMgr.Instance.RemoveAll();

        StartCoroutine(ToSceneEnumerator());
    }


    IEnumerator ToSceneEnumerator() {
        Time.timeScale = 1f;
        yield return new WaitForSeconds(0.2f);
        string nextSceneStr = string.IsNullOrEmpty(nextScene) ? "snowscene" : nextScene;
        nextScene = "";
        YooAssets.LoadSceneAsync(nextSceneStr);
        //SceneManager.LoadScene("snowscene"); 
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
