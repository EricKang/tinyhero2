using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CommonRewardNode : MonoBehaviour
{

    public AsyncImage icon;

    public List<Image> qualityImages;
    public Color[] qualityColors;

    public TMPro.TextMeshProUGUI txtCount;


    // Start is called before the first frame update
    void Start()
    {
        
    }

    public void InitWithData(int itemId,int count,bool showMyCount = false) {

        cfg.ItemData itemCfg = LoadingTable.Instance().Table.TableItemData[itemId];

        //icon.ResetSpriteWithName(itemCfg.Icon);
        icon.ResetSpriteWithName("icon_" + itemCfg.Id);

        txtCount.text = "x" + FormatNumber(count);// count;
        txtCount.color = Color.white;
        if (showMyCount) {
            txtCount.text =   UserDataExtra.Instance().ItemCount(itemId)+"/"+ FormatNumber(count);
            if (UserDataExtra.Instance().ItemCount(itemId) < count) {
                //txtCount.color = Color.red;

                txtCount.text =  "<color=red>" + UserDataExtra.Instance().ItemCount(itemId) + "</color>/"+ FormatNumber(count);
            }
        }
        qualityImages.ForEach((t) => {
            t.color = qualityColors[itemCfg.Quality - 1];
        });

    }
    public   string FormatNumber(long num)
    {
        if (num >= 1000000)
        {
            // 百万 m
            float value = num / 1000000f;
            return $"{value:F2}m";
        }
        else if (num >= 10000)
        {
            // 千 k
            float value = num / 1000f;
            return $"{value:F2}k";
        }
        else
        {
            // 小于1万直接输出
            return num.ToString();
        }
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
