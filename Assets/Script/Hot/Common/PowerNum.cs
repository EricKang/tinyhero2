using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PowerNum : MonoBehaviour
{
    public TMPro.TextMeshProUGUI txtNum;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void ResetData(int num) {


        txtNum.text = num.ToString();
    }
}
