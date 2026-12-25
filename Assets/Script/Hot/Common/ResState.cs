using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ResState : MonoBehaviour
{

    public TMPro.TextMeshProUGUI txtCount;

    public AsyncImage icon;

    public int itemId = 0;

    public bool isPhysic = false;
    //public bool listenerItemEvent = false;

    // Start is called before the first frame update
    void Start()
    {  
        EventMgr.Instance.AddListener("OnUserItemUpdate", Refresh);

        /*
        string iconName = LoadingTable.Instance().Table.TableItemData.DataMap[itemId].Icon;
        if (icon != null) {
            icon.ResetSpriteWithName(iconName);
        }
        */
        Refresh("",null);
    }

    // Update is called once per frame
    void Update()
    {
        if (isPhysic) {
            txtCount.text = UserDataExtra.Instance().userPhysic.GetPhysicInfo().physic+ "/100";
        }
    }

    void Refresh(string code, object data) {

        if (itemId != 0) {

            int itemCount = UserDataExtra.Instance().ItemCount(itemId);
            txtCount.text = itemCount.ToString("N0");

        }
        

        //txtCount.text = = 
    }

    public async void OnAddResClick() {
        print("OnAddResClick");
        {
            //ToastUI.ShowMessage("目前没有获取途径");
        }
        

    }

    private void OnDestroy()
    { 
        EventMgr.Instance.RemoveListener("OnUserItemUpdate", Refresh);

    }

}
