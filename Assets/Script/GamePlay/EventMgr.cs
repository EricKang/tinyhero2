using System.Collections.Generic;
using UnityEngine;

public class EventMgr :MonoBehaviour
{

    public static EventMgr Instance {
        get {
            if (_instance == null) {
                GameObject go = new GameObject();// new EventMgr();
                _instance = go.AddComponent<EventMgr>();
                GameObject.DontDestroyOnLoad(go);
            }
                

            return _instance;
        }
    }

    static EventMgr _instance;

    // 定义事件处理函数的委托类型
    public delegate void EventHandler(string eventName, object eventData);

    // 存储事件名称和对应的事件处理函数委托链
    private Dictionary<string, EventHandler> eventHandlers = new Dictionary<string, EventHandler>();

    public void AddListener(int eventCode, EventHandler handler) {
        AddListener(eventCode.ToString(),handler);
    }
    // 添加事件监听器
    public void AddListener(string eventName, EventHandler handler)
    {
        if (eventHandlers.ContainsKey(eventName))
        {
            eventHandlers[eventName] += handler;
        }
        else
        {
            eventHandlers.Add(eventName, handler);
        }
    }

    public void RemoveAll() {
        eventHandlers = new Dictionary<string, EventHandler>();
    }

    // 移除事件监听器
    public void RemoveListener(string eventName, EventHandler handler)
    {
        if (eventHandlers.ContainsKey(eventName))
        {
            eventHandlers[eventName] -= handler;

            if (eventHandlers[eventName] == null)
            {
                eventHandlers.Remove(eventName);
            }
        }
    }

    public void Emit(int eventCode, object eventData) {
        Emit(eventCode.ToString(),eventData);
    }
    // 触发事件
    public void Emit(string eventName, object eventData)
    {
        if (eventHandlers.ContainsKey(eventName))
        {
            eventHandlers[eventName]?.Invoke(eventName, eventData);
        }
    }

    private void OnDestroy()
    {
        eventHandlers.Clear();
    }
}
