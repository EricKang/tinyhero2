using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ImageAnimUtil : MonoBehaviour
{

    public float val = 0.5f;
    public Image img;

    private void Awake()
    {
        //¸´ÖÆÒ»·Ý
        img.material = Instantiate(img.material);
    }

    // Start is called before the first frame update
    void Start()
    {
        Update();
    }

    // Update is called once per frame
    void Update()
    {
        img.material.SetFloat("_val",val);
    }
}
