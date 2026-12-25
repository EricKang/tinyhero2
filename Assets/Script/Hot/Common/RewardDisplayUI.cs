using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class RewardDisplayUI : MonoBehaviour
{

    public TMPro.TextMeshProUGUI txtTestShow;

    public Transform trRewardParent;

    public CommonRewardNode commonRewardNode;

    private UnityAction onend;

    public FlyRewardItem flyRewardItem;
    public GameObject goExp;
    public GameObject goGem;
    public GameObject goBag;
    public GameObject goPhy;
    //ÈÕ³£½±Àø
    public GameObject goDailyScore;
    DropData cacheDropData;
    // Start is called before the first frame update
    void Start()
    {
        
    }
    public static async void ShowDropRewards(object data, UnityAction onend) {

        DropData dropData = LitJson.JsonMapper.ToObject<DropData>(LitJson.JsonMapper.ToJson(data));
        var ui = await UIManager.CreateUI<RewardDisplayUI>(null, "RewardDisplayUI", () => { });
        ui.StartCoroutine(ui.ShowRewards(dropData, onend));
    }

    public IEnumerator ShowRewards(DropData dropData,UnityAction onend) {
        this.onend = onend;
        //txtTestShow.text = EffectUtil.ParseRewardsToString(dropData);

        //items
        commonRewardNode.gameObject.SetActive(false);
        cacheDropData = dropData;
        foreach (var key in dropData.items.Keys) {
            int count = dropData.items[key];
            if (count > 0) {
                GameObject goNewRw = Instantiate(commonRewardNode.gameObject);

                goNewRw.SetActive(true);

                goNewRw.transform.SetParent(trRewardParent, false);



                int itemId = int.Parse(key);

                CommonRewardNode commonRewardNodeCMP = goNewRw.GetComponent<CommonRewardNode>();

                commonRewardNodeCMP.InitWithData(itemId, count);
                yield return new WaitForSeconds(0.1f);

            }

        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnCloseClick() {

        DefaultCanvas defaultCanvas = GameObject.FindAnyObjectByType<DefaultCanvas>();

        for (int i = 0; i < 5; i++) { 
        
            foreach (var key in cacheDropData.items.Keys)
            {
                int count = cacheDropData.items[key];
                if (count > 0)
                { 
            
                    GameObject goFlyItem = Instantiate(flyRewardItem.gameObject);
                    goFlyItem.transform.SetParent(transform,false);
                    goFlyItem.GetComponent<RectTransform>().anchoredPosition = new Vector2(Random.Range(-200, 200), Random.Range(-100, 100));

                    goFlyItem.transform.SetParent(defaultCanvas.transform,false);

                    GameObject parentGO = goBag;
                    if (int.Parse(key) == ConstData.ITEM_EXP)
                    {
                        parentGO = goExp;
                    }
                    else if (int.Parse(key) == ConstData.ITEM_YUANBAO)
                    {

                        parentGO = goGem;
                    }
                    else if (int.Parse(key) == ConstData.ITEM_PHYSIC)
                    {
                        parentGO = goPhy;
                    }
                    else if (int.Parse(key) == ConstData.ITEM_DAILY_MISSION_SCORE) {

                        parentGO = goDailyScore;
                    }

                    goFlyItem.GetComponent<FlyRewardItem>().PlayFlyToPosition(int.Parse(key), parentGO,i);

                }
            }

        }
        Destroy(gameObject);
        /*if (onend != null)
            onend();*/
    }
    private void OnDestroy()
    {

        if (onend != null)
            onend();
    }
}
