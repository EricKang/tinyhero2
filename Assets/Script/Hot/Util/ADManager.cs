using System.Collections;
using System.Collections.Generic;
using TTSDK;
using UnityEngine;
using UnityEngine.Events;

public class ADManager 
{

    public static   void WatchAD(UnityAction onSuccess,UnityAction onCancel) {
        /*
        var ui = await UIManager.CreateUI<ADTestUI>(null, "ADTestUI", () => { });

        ui.OnCloseAdvanceClickAction = () => {
            onCancel();
        };
        ui.OnCloseNormalClickAction = () => {
            SocketDelegate.Instance.SendAck(GameOP.C2S_MISSION_WATCH_AD,null, (data) => {
                onSuccess();
            }, (msg) => { 
            
            });
            
        };
        */

        if (Application.isEditor)
        {
            onSuccess();
        }
        else { 
            var param = new CreateRewardedVideoAdParam { AdUnitId = "1ip2e31v7m3403dd5i" };
            TTRewardedVideoAd ad1 = TT.CreateRewardedVideoAd(param);

            ad1.OnLoad += () =>
            {

            };
            ad1.OnClose += (succ, code) =>
            {
                if (succ)
                    onSuccess();
                else
                    onCancel();
            };
            ad1.Show();
        }
        
    }

}
