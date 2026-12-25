using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Playables;

public class SceneTransAnim : MonoBehaviour
{

    public PlayableDirector playableDirector;
    private bool isRevert = false;
    public async static void StartTrans(UnityAction<GameObject> onDark,bool revert = false,UnityAction onLoadEnd = null) {

        var uiTransAnim = await UIManager.CreateUI<SceneTransAnim>(null, "SceneTransAnim");
        if (onLoadEnd != null) onLoadEnd();
        if (revert) {
            /*
            var director = uiTransAnim.playableDirector;
            // 确保Graph构建完成
            if (!director.playableGraph.IsValid())
                director.RebuildGraph();
            director.extrapolationMode = DirectorWrapMode.Hold;
            director.time = director.duration; // 播放头置于末尾
            director.Play();

            int rootCount = director.playableGraph.GetRootPlayableCount();
            for (int i = 0; i < rootCount; i++)
            {
                var rootPlayable = director.playableGraph.GetRootPlayable(i);
                rootPlayable.SetSpeed(-1f); // -1 = 正常速度倒放
            }
            director.Play();*/
            uiTransAnim.RevertTimeline();

        }
        //uiTransAnim.playableDirector
        uiTransAnim.StartCoroutine(uiTransAnim.WaitDark(onDark));

    }

    private void Awake()
    {
        //DontDestroyOnLoad(gameObject);
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }
    IEnumerator WaitDark(UnityAction<GameObject> unityAction) {
        yield return new WaitForSeconds(1.5f);
        unityAction(gameObject);
    }
    public void RevertTimeline() {
        playableDirector.Pause();
        playableDirector.time = playableDirector.duration;
        isRevert = true;
    }
    // Update is called once per frame
    void Update()
    {
        if (isRevert) {
            playableDirector.time = Mathf.Max((float)(playableDirector.time - Time.deltaTime), 0f);
            playableDirector.Play();
        }
        
    }
}
