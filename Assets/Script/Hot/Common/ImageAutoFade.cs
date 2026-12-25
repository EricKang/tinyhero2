using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class ImageAutoFade : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        Image img = GetComponent<Image>();
        if (img != null) {
            img.DOFade(0, 1f).SetLoops(-1, LoopType.Yoyo);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
