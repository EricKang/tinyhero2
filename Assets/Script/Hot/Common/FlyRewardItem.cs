using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class FlyRewardItem : MonoBehaviour
{

    public AsyncImage asyncImage;

    public GameObject flyToPosition;

    public GameObject missEffect;
    GameObject cloneEffect;
    Vector3 flyPosV3;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void PlayFlyToPosition(int iconId,GameObject tarPos,int idx) {
        flyToPosition = tarPos;
        cloneEffect = Instantiate(missEffect);
        cloneEffect.SetActive(false);
        cloneEffect.transform.SetParent(transform,false);
        cloneEffect.transform.localPosition = Vector3.zero;
        asyncImage.ResetSpriteWithName("icon_" + iconId);
        flyPosV3 = flyToPosition.transform.position;
        StartCoroutine(DoPlay(idx));
    }

    IEnumerator DoPlay(int idx) {
        /*
        if (flyToPosition.transform.position.x < 0)
        {

        }
        else { 
        
        }*/
        Vector3 localScale = transform.localScale;
        transform.localScale = Vector3.zero;
        yield return new WaitForSeconds(idx*0.1f);
        transform.DOScale(localScale, Random.Range(0.4f, 0.6f)).SetEase(Ease.OutBounce);
        yield return new WaitForSeconds(Random.Range(0.2f,0.4f));
        transform.DOMoveX(flyPosV3.x, Random.Range(0.4f, 0.6f)) ;
        transform.DOMoveY(flyPosV3.y, 0.8f);

        yield return new WaitForSeconds(0.4f);
        cloneEffect.transform.SetParent(transform.parent);
        cloneEffect.transform.localScale = Vector3.one;
        cloneEffect.SetActive(true);
        cloneEffect.transform.position = flyPosV3;
        transform.DOScale(localScale*0.2f, Random.Range(0.4f, 0.6f)).SetEase(Ease.OutBounce);
        yield return new WaitForSeconds(0.4f);
        Destroy(cloneEffect);
        Destroy(gameObject);
        
    }
}
