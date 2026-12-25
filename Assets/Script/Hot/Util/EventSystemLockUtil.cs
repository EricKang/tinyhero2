using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EventSystemLockUtil
{

    private static int LOCK_NUM = 0;

    public static void LockUI() {
        LOCK_NUM++;
        if (LOCK_NUM == 1) {
            UnityEngine.EventSystems.EventSystem eventSystem = GameObject.Find("EventSystem").GetComponent<UnityEngine.EventSystems.EventSystem>();
            if (eventSystem != null) {
                eventSystem.enabled = false;
            }
            //GameObject.Find("EventSystem").GetComponent<UnityEngine.EventSystems.EventSystem>().enabled = false;
        }
    }

    public static void UnLockUI()
    {
        LOCK_NUM--;
        if (LOCK_NUM == 0)
        {
            UnityEngine.EventSystems.EventSystem eventSystem = GameObject.Find("EventSystem").GetComponent<UnityEngine.EventSystems.EventSystem>();
            if (eventSystem != null)
            {
                eventSystem.enabled = true;
            }
        }
    }

    public static bool IsLocked() {
        return LOCK_NUM != 0;
    }

}
