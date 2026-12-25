using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExpObject : MonoBehaviour
{

    private Transform target;

    float speed = 20;

    public bool isBig = false;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (target != null) {
            float distance = speed * Time.deltaTime;

            float myDis = (target.position - transform.position).sqrMagnitude;
            if (myDis < distance)
            {
                transform.position = target.position;
                target.GetComponent<GamePlayerController>().AddExp(isBig?20:10);
                Destroy(gameObject);
            }
            else {
                transform.position = transform.position + (target.position - transform.position).normalized * distance;
            }
        }
    }

    public void ForceSetTarget(Transform _target) {
        target = _target;
    }


    void OnTriggerEnter(Collider other)
    {
        if (target != null)
            return;
        GamePlayerController unit = other.GetComponent<GamePlayerController>();
        if (unit != null)
        {
            //print("swordskill hit target");
            target = unit.transform;
        }
    }

}
