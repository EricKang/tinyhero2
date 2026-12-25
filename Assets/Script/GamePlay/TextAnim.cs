using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class TextAnim : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(runAnim());
    }

    public IEnumerator runAnim() {

        this.transform.localScale = new Vector3(0.3f,0.3f,0.3f);
        this.GetComponent<RectTransform>().DOBlendableLocalMoveBy(new Vector3(0f,100f,0f),0.3f);
        var color = GetComponent<TMPro.TextMeshProUGUI>().color;
        GetComponent<TMPro.TextMeshProUGUI>().color = new Color(color.r, color.g, color.b, 0f);
        GetComponent<TMPro.TextMeshProUGUI>().DOColor(new Color(color.r, color.g, color.b, 1f),0.3f);
        transform.DOScale(Vector3.one, 0.3f).SetEase(Ease.OutBounce);
        yield return new WaitForSeconds(0.3f);
        transform.DOScale(new Vector3(0.5f, 0.5f, 0.5f), 0.1f);
        GetComponent<TMPro.TextMeshProUGUI>().DOFade(0, 0.3f);
        yield return new WaitForSeconds(0.3f);
        
        //yield return new WaitForSeconds(0.3f);
        Destroy(gameObject);
        //GetComponent<TMPro.TextMeshProUGUI>().

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
