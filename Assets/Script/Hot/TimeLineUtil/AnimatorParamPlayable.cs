using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

[System.Serializable]
public class AnimatorParamPlayable : PlayableBehaviour
{
    public Animator targetAnimator;
    public string animName;

    //Æ¬¶Î¿ªÊ¼Ö´ÐÐ
    public override void OnBehaviourPlay(Playable playable, FrameData info)
    {
        if (!string.IsNullOrEmpty(animName)) {
            targetAnimator.CrossFade(animName,0.1f);
        }
            //targetAnimator.SetTrigger(trigger);
    }
}