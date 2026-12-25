using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
public class HomeSceneBattleShow : MonoBehaviour
{

    public GameObject player;
    public GameObject expEffect;
    public GameObject rotationGO;
    public GameObject dirGO;

    public GameObject bulletPrefab;
    public GameObject impactPrefab;
    public GameObject enemy;
    private List<IdleEnemy> enemys;
    public Camera gameCamera;
    // Start is called before the first frame update
    void Start()
    {
        enemys = new List<IdleEnemy>();
        enemy.SetActive(false);
        expEffect.SetActive(false);
        StartCoroutine(CreateEnemy());
        StartCoroutine(DoHit());


    }

    IEnumerator CreateEnemy() {
        while (true) {

            float randomY = Random.Range(40f, 130.993f);
            
            rotationGO.transform.rotation = Quaternion.Euler(transform.eulerAngles.x, randomY, transform.eulerAngles.z);
            GameObject goNew = Instantiate(enemy);
            goNew.transform.position = new Vector3(dirGO.transform.position.x, 0, dirGO.transform.position.z);
            goNew.GetComponent<IdleEnemy>().moveTarget = this.player.transform;
            goNew.SetActive(true);

            enemys.Add(goNew.GetComponent<IdleEnemy>());
            yield return new WaitForSeconds(Random.Range(1f, 3f));
        }
    }

    IEnumerator DoHit() {
        while (true) {
            while (true) {
                if (enemys.Count == 0)
                {
                    yield return 1;
                }
                else {
                    break;
                }
            }
            IdleEnemy idleEnemy = enemys[0];

            Animator playerAnimator = player.GetComponent<Animator>();

            Vector3 dir = -player.transform.position + idleEnemy.transform.position;
            dir.y = 0; // 消除高度差，只水平旋转
            player.transform.rotation = Quaternion.LookRotation(dir);

            playerAnimator.CrossFade("Cast",0.2f);
            expEffect.SetActive(true);
            yield return new WaitForSeconds(1.5f);
            playerAnimator.CrossFade("Shoot", 0.2f);

            yield return ShootEnemy(idleEnemy);
            //StartCoroutine();
            var killedEnemys = enemys.FindAll((t) =>
            {
                return Vector3.Distance(t.transform.position, idleEnemy.transform.position) < 3f;
            });
            
            gameCamera.DOShakePosition(0.3f, strength:0.2f);
            killedEnemys.ForEach((t) =>
            {

                GameObject newImp = Instantiate(impactPrefab);

                newImp.transform.position = t.transform.position;
                newImp.SetActive(true);

                enemys.Remove(t);
                Destroy(t.gameObject);
            });

            //yield return new WaitForSeconds(0.5f);


            yield return new WaitForSeconds(0.5f);
            expEffect.SetActive(false);

            //Destroy(newBullet);

        }
    }

    IEnumerator ShootEnemy(IdleEnemy idleEnemy) {

        GameObject newBullet = Instantiate(bulletPrefab);
        newBullet.transform.position = player.transform.position;
        newBullet.gameObject.SetActive(true);
        Vector3 tarPos = idleEnemy.transform.position;
        float speed = 15f;
        while (true) {
            if (idleEnemy != null) { 
                tarPos = idleEnemy.transform.position;
            }

            Vector3 dir = -newBullet.transform.position + tarPos;
            dir.y = 0; // 消除高度差，只水平旋转
            newBullet.transform.rotation = Quaternion.LookRotation(dir);
            float moveDis = speed * Time.deltaTime;
            float distance = Vector3.Distance(tarPos, newBullet.transform.position);
            if (distance <= moveDis)
            {
                newBullet.transform.position = tarPos;
                
                Destroy(newBullet);
                break;
            }
            else {
                newBullet.transform.position = newBullet.transform.position + (tarPos - newBullet.transform.position).normalized * moveDis;
            }
            yield return 1;
        }


        newBullet.transform.DOMove(idleEnemy.transform.position, 0.5f);
        yield return null;
    }


    // Update is called once per frame
    void Update()
    {
        
    }
}
