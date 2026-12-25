using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class SoundButton : MonoBehaviour
{

    public string sound = "BasicSoundEffect";

    // Start is called before the first frame update
    void Start()
    {
        GetComponent<Button>().onClick.AddListener(() => { PlaySound(); });
    }

    async void PlaySound() {

        //print("playSound");
        /*
        var handler = YooAsset.YooAssets.LoadAssetAsync<AudioClip>(sound);
        if (handler.IsValid) {

            await handler.Task;
            if (this == null)
                return;
            AudioSource audioSource = GetComponent<AudioSource>();
            if (audioSource == null) {
                audioSource = this.gameObject.AddComponent<AudioSource>();
            }
            audioSource.PlayOneShot( (AudioClip) handler.AssetObject,SoundManager.Instance().GetSEVal());
        }*/
        SoundManager.Instance().PlaySE(sound);

        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
