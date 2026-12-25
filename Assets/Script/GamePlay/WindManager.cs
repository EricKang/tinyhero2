using GamePlay;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WindManager : MonoBehaviour
{
    public GameObject windPrefab;

    public GameManager gameManager;

    private GameObject windIns;
    private Vector3 dir;
    // Start is called before the first frame update
    void Start()
    {
        
    }
    public void StartWind() {
        StartCoroutine(WindUpdate());
    }

    IEnumerator WindUpdate() {
        while (true) {
            yield return new WaitForSeconds(Random.Range(10f,30f));

            GameObject windGO = Instantiate(windPrefab);
            Vector3 pos = gameManager.gamePlayerController.transform.position + new Vector3(Random.Range(-10f, 10f), 0f, Random.Range(-10f, 10f));
            pos.y = 0.1f;
            windGO.transform.position = pos;
            windIns = windGO;

            dir = new Vector3(Random.Range(-10f, 10f), 0f, Random.Range(-10f, 10f));
            dir = dir.normalized;
            yield return new WaitForSeconds(Random.Range(10f, 30f));
            Destroy(windIns);
        }
    }

    

    // Update is called once per frame
    void Update()
    {
        if (windIns != null) {
            windIns.transform.position = windIns.transform.position + dir * 3f*Time.deltaTime;

            List<Unit> units = gameManager.GetAllUnits();

            units.ForEach((t)=> {
                if (t != null && !t.IgnoreWind()) {
                    Vector3 dir = windIns.transform.position - t.transform.position;
                    dir.y = 0;
                    dir = dir.normalized;
                    t.transform.position = t.transform.position + dir * 3f * Time.deltaTime;
                }

                
            });
        }
    }
}
