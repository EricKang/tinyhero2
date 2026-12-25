using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ToggleController : MonoBehaviour
{
    public Toggle targetToggle;    // 拖入你的 Toggle
    public GameObject targetObject; // 拖入要控制的物体
    public bool isRevert = true;
    void Start()
    {
        // 监听 Toggle 值变化事件，并传入取反后的参数
        targetToggle.onValueChanged.AddListener(OnToggleValueChanged);
        
        OnToggleValueChanged(targetToggle.isOn);
    }

    void OnToggleValueChanged(bool isOn)
    {
        isOn = isRevert ? !isOn : isOn;
        // 取反，传给 SetActive
        targetObject.SetActive(isOn);
    }
}
