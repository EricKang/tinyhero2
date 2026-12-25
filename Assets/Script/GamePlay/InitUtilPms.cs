using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InitUtilPms : MonoBehaviour
{
    // Start is called before the first frame update

    public bool initShootSkill = false;

    [ShowIf("@this.initShootSkill == true")]
    public GameObject shootPosition;
    [ShowIf("@this.initShootSkill == true")]
    public float shootDuration = 10f;
    
    /*
    [ShowIf("@this.initShootSkill == true")]
    public GameObject bulletPrefab;*/


    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
