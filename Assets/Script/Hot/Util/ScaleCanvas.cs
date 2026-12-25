using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScaleCanvas : MonoBehaviour
{
    [Range(0.5f,2)] 
    public float scaleX = 1.0f;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.localScale = new Vector3(scaleX,1,1);
    }
}
