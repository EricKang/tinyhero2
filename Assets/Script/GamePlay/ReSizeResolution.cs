using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ReSizeResolution : MonoBehaviour
{
    public float width = 720f;
    public float height = 1280f;
    //上下2边有摄像头， 不属于安全区域， 苹果要求， 所有的UI 必须处于安全区域
    private void Awake()
    {
        RectTransform rect = GetComponent<RectTransform>();


        float ration = 1f * UnityEngine.Screen.height / UnityEngine.Screen.width;
        float max_ration = 1.95f;// 21.0f / 9.0f;
        float min_ration = 1.776f;// 21.0f / 9.0f;
        //rect.sizeDelta.x = 720f;
        if (ration > max_ration)
        {
            rect.sizeDelta = new Vector2(width, max_ration * width);
        }
        else if (ration < min_ration) {

            rect.sizeDelta = new Vector2(width, height);
            float scale = ration / min_ration;
            transform.localScale = new Vector3(scale,scale,scale);
        }
        else {
            rect.sizeDelta = new Vector2(width, ration * width);
        }
        //rect.offsetMax = new Vector2(0, 0);
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
