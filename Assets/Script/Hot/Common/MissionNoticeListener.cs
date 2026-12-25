using Common.Singleton;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class MissionNoticeListener : MonoSingleton<MissionNoticeListener>
{
    private Dictionary<long, bool> noticese = new Dictionary<long, bool>();
    private List<UserMission> noticeMissions = new List<UserMission>();
    private GameObject uiNodePrefab;
    
    // Start is called before the first frame update
    async void Start()
    {
        UserDataExtra.Instance().userMissionList.ForEach((t) =>
        {
            if (t.state == 1)
            {
                noticese[t.mid] = true;
            }
        });


        var handler = YooAsset.YooAssets.LoadAssetAsync<GameObject>("MissionCompleteNode");
        await handler.Task;
        uiNodePrefab = (GameObject)handler.AssetObject;
        StartCoroutine(ShowUI()); 
    } 
    // Update is called once per frame
    void Update()
    {

        UserDataExtra.Instance().userMissionList.ForEach((t) =>
        {
            if (t.state == 1)
            {
                if (!noticese.ContainsKey(t.mid)) {
                    noticese[t.mid] = true;
                    ShowCompleteMsg(t);
                }
            }
        });
        if (Input.GetKeyDown("a")) {
            //ShowCompleteMsg(UserDataExtra.Instance().userMissionList[0]);
        }
    }
    IEnumerator ShowUI() {
        while (true) {
            yield return 1;
            if (noticeMissions.Count > 0) {
                UserMission userMission = noticeMissions[0];
                noticeMissions.RemoveAt(0);
                //MissionCompleteNode

                GameObject goNew = Instantiate(uiNodePrefab);
                goNew.transform.Find("txtName").GetComponent<TMPro.TextMeshProUGUI>().text = userMission.GetCfg().Name;
                DefaultCanvas defaultCanvas = GameObject.FindAnyObjectByType<DefaultCanvas>();
                goNew.transform.SetParent(defaultCanvas.transform, false);
                RectTransform rect = goNew.transform.GetComponent<RectTransform>();
                rect.anchoredPosition = new Vector2(rect.anchoredPosition.x + 300f, rect.anchoredPosition.y);
                rect.DOAnchorPos(new Vector2(rect.anchoredPosition.x - 300f, rect.anchoredPosition.y), 0.3f);
                
                yield return new WaitForSeconds(1f);
                goNew.transform.GetComponent<RectTransform>().DOAnchorPos(new Vector2(rect.anchoredPosition.x, rect.anchoredPosition.y + 100f),0.5f);
                goNew.GetComponent<CanvasGroup>().DOFade(0, 0.5f);
                yield return new WaitForSeconds(.5f);
                Destroy(goNew);

            }
        }
    }
    void ShowCompleteMsg(UserMission userMission) {
        noticeMissions.Add(userMission);
    }
}
