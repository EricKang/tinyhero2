using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NameUI : MonoBehaviour
{

    public TMPro.TMP_InputField inputName;

    // Start is called before the first frame update
    void Start()
    {
        OnRandomNameClick();
    }
    public void OnRandomNameClick() {
        inputName.text = RandomNameUtil.GetRandomName();
    }
    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnConfirmClick() {

        SocketDelegate.Instance.SendAck(GameOP.C2S_UPDATE_NAME, new Hashtable() { { "nickName", inputName.text } }, (data) =>
        {

            gameObject.SetActive(false);
        }, (msg) => {
            ToastUI.ShowMessage(msg);
        });

    }
}
