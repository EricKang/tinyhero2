using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

public class TimeLineDelegate : MonoBehaviour, INotificationReceiver
{
    public Animator animator;

    public string animName;

    public PlayableDirector playableDirector;

    public void OnNotify(Playable origin, INotification notification, object context)
    {

    }

    private void Awake()
    {
        playableDirector.stopped += (pd) =>
        {
            if (!string.IsNullOrEmpty(animName) && animator != null) {
                animator.CrossFade(animName,0.2f);
            }
        };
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
