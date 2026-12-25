using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class UIVirtualJoystickAutoMoveExtend : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{

    public UIVirtualJoystickExtend uIVirtualJoystickExtend;

    public void OnDrag(PointerEventData eventData)
    {
        uIVirtualJoystickExtend.OnDrag(eventData);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        uIVirtualJoystickExtend.OnPointerDown(eventData);
    }

    public void OnPointerUp(PointerEventData eventData)
    {

        uIVirtualJoystickExtend.OnPointerUp(eventData);
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
