using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{

    public float speed = 15f;

    public Vector3 dir = Vector3.zero;

    public Unit caster;

    public float maxDuration = 1.0f;

    float duration = 0;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = transform.position + dir.normalized * speed*Time.deltaTime;

        duration = duration + Time.deltaTime;

        if (duration > maxDuration) {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        //print("OnTriggerEnter");
        Unit unit = other.GetComponent<Unit>();
        if (unit != null && unit != this.caster && unit.team != this.caster.team) {
            //print("hit hit");
            this.GetComponent<Collider>().enabled = false;

            //GamePlayerController

            //this.caster.attackTarget(unit,2.5f);
            if (this.caster.team == 2)
            {

                //unit.addHP(-3);
                unit.addHP(-1*StageStartData.ENEMY_ATK);
            }
            else {
                this.caster.attackTarget(unit, 2.5f);
            }
            Destroy(gameObject);
        }

    }
}
