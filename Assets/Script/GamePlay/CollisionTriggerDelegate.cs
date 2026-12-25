using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class CollisionTriggerDelegate : MonoBehaviour
{

    public UnityAction<Collider> onEnterTrigger;
    public UnityAction<Collider> onExitTrigger;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        //print("OnTriggerEnterOnTriggerEnter  collision trigger");
        if (onEnterTrigger != null) {
            onEnterTrigger(other);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (onExitTrigger != null) {
            onExitTrigger(other);
        }
    }
}
