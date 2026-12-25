using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FollowCamera : MonoBehaviour
{
    public Transform tar;

    private Vector3 offset;

    private void Awake()
    {
        offset = this.transform.position - tar.position;
    }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (tar != null) {
            Vector3 endPos = tar.position + offset;
            this.transform.position = this.transform.position + (endPos - this.transform.position) / 10.0f;
        }
        
    }


}
