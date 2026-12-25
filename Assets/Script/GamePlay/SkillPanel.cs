using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkillPanel : MonoBehaviour
{

    public GameObject panelNode;

    private void Awake()
    {
        panelNode.SetActive(false);
        EventMgr.Instance.AddListener("OnNewSkill",OnNewSkill);
    }
    void OnNewSkill(string eventName, object obj) {
        GameObject newNode = Instantiate(panelNode);
        newNode.SetActive(true);
        newNode.transform.SetParent(transform, false);

        newNode.GetComponentInChildren<SkillPanelNode>().InitWithSkillBase((SkillBase)obj);
    }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnDestroy()
    {

        EventMgr.Instance.RemoveListener("OnNewSkill", OnNewSkill);
    }
}
