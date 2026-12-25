using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FightChestCoin : MonoBehaviour
{

    public Transform target;

    // Start is called before the first frame update
    void Start()
    {
        Update();
    }

    // Update is called once per frame
    void Update()
    {
        if (target != null) {
            Vector3 dis = target.position - transform.position;
            //dir = dir.normalized;
            if (dis.magnitude <= 1f)
            {
                Destroy(gameObject);
            }
            else {
                transform.position = transform.position + dis * 0.05f;
            }
            
            
        }
    }
}
