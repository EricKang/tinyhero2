using GamePlay;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AIBase : MonoBehaviour
{
    protected Unit unit;
    public GameManager gameManager;
    private List<GameObject> refObjs = new List<GameObject>();
    protected enum AIType
    {
        Normal = 1,
        Skill = 2
    }

    protected AIType aiType = AIType.Normal;


    private void Awake()
    {
        unit = GetComponent<Unit>();
        unit.SetBossType();
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    protected void AddRefObjs(GameObject go) {

        refObjs.Add(go);


    }

    // Update is called once per frame
    protected virtual void Update()
    {
        
    }

    private void OnDestroy()
    {
        refObjs.ForEach((t)=> {
            if (t != null)
                Destroy(t);
        });
    }
}
