using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TopState : MonoBehaviour
{

    public TMPro.TextMeshProUGUI txtName;
    public TMPro.TextMeshProUGUI txtLv;
    public Image imgExp;

    // Start is called before the first frame update
    void Start()
    {
        Update();
    }

    // Update is called once per frame
    void Update()
    {
        txtLv.text = UserDataExtra.Instance().userExp.lv.ToString();
        txtName.text = UserDataExtra.Instance().userBasic.nickName; //UserDataExtra.Instance().GetDefaultName(UserDataExtra.Instance().userBasic.id, "");
        //imgExp.GetComponent<RectTransform>().rect.wi 361.85
        imgExp.rectTransform.sizeDelta = new Vector2(361.85f*UserDataExtra.Instance().userExp.GetLvUpPercent(), 104.43f);
    }

    public async void OnAddPhysicClick() {
        //print("OnAddPhysicClick");

        await UIManager.CreateUI<AddPhyUI>(null, "AddPhyUI");
    }

}
