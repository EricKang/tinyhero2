using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class RelifeUI : MonoBehaviour
{

    public UnityAction onRelifeClickAction;
    public UnityAction onCancelClickAction;

    public TMPro.TextMeshProUGUI txtCD;
    // Start is called before the first frame update
    void Start()
    {
        txtCD.text = "10";
        StartCoroutine(CountDown());
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    IEnumerator CountDown() {
        int sec = 10;
        while (true) {
            yield return new WaitForSeconds(1.0f);
            sec--;
            txtCD.text = sec.ToString();
            if (sec == 0)
                break;
        }
        onCancelClickAction();

    }

    public void OnRelifeClick() {
        ADManager.WatchAD(onRelifeClickAction, () => { 
        
        });
        //onRelifeClickAction();
    }

    public void OnCancelClick() {
        onCancelClickAction();
    }

}
