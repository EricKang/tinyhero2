using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using YooAsset;

public class StartStory : MonoBehaviour
{
    public GameObject goNameUI;

    public PlayableDirector playableDirector;
    private void Awake()
    {
        SoundManager.Instance().PlayBGM("last-war",1.0f);
        StartCoroutine(OnPlayableEnd());
    }

    IEnumerator OnPlayableEnd() {
        yield return new WaitForSeconds(1064 /60.0f);

        goNameUI.SetActive(true);

        //playableDirector.Pause();
        double nowTime = playableDirector.time;
        while (goNameUI.gameObject.activeSelf) {
            playableDirector.time = nowTime;
            yield return 1;
        }
        
        //playableDirector.Resume();
        yield return new WaitForSeconds((float)(playableDirector.duration - (1064 / 60.0f)));

        //yield return new WaitForSeconds((float)playableDirector.duration);

        SceneTransAnim.StartTrans(async (ggg) => {

            StageStartData.STAGE_ID = 1;
            StageStartData.IS_TUTO_GAME = true;
            LoadingScene.fromScene = "StartStory";
            var sceneHandler = YooAssets.LoadSceneAsync("LoadingScene");
            await sceneHandler.Task;
            sceneHandler.Release();
        });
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
