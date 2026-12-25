using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MissionUI : MonoBehaviour
{

    public GameObject dailyGO;
    public GameObject archGO;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnDailyOn(bool isOn)
    {
        if (isOn) {
            OnTypeClick(2);
        }
    }
    public void OnArchOn(bool isOn)
    {

        if (isOn)
        {
            OnTypeClick(1);
        }
    }

    public void OnTypeClick(int _type) {

        /*
        archGO.SetActive(false);
        dailyGO.SetActive(false);
        if (_type == 2)
        {
            dailyGO.SetActive(true);

        }
        else {
            archGO.SetActive(true);

        } */
        dailyGO.GetComponent<DailyMissionUI>().SwitchType(_type);

    }

}
