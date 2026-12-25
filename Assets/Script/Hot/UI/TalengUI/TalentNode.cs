using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TalentNode : MonoBehaviour
{

    public List<Image> colorImages;
    public Image frame;
    public Image iconImg;
    public Color activeColor;

    public Color disableColor;
    public Color activeFrameColor;

    public Color disableFrameColor;
    
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SetColor(bool isEnabled) {
        if (isEnabled)
        {
            colorImages.ForEach((t) =>
            {
                t.color = activeColor;
            });
            frame.color = activeFrameColor;
            iconImg.color = Color.white;
        }
        else {
            colorImages.ForEach((t) =>
            {
                t.color = disableColor;
            });
            frame.color = disableFrameColor;
            iconImg.color = Color.gray;
        }
    
    }
}
