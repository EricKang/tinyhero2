using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class IdleEnemy : MonoBehaviour
{

    public Transform moveTarget;
    public NavMeshAgent navMeshAgent;
    // Start is called before the first frame update
    async void Start()
    {
        List<string> randAvatar = new List<string>() {"Spider", "Seed", "Mushroom" };
        var avatarName = randAvatar[Random.Range(0, randAvatar.Count)];
        var handler = YooAsset.YooAssets.LoadAssetAsync<GameObject>(avatarName);
        await handler.Task;
        if (this == null)
            return;
        GameObject goNew = Instantiate((GameObject)handler.AssetObject);
        goNew.transform.SetParent(transform);
        goNew.transform.localPosition = new Vector3(0, -1, 0);
        goNew.transform.localRotation = Quaternion.Euler(Vector3.zero);

    }

    // Update is called once per frame
    void Update()
    {

        if (moveTarget != null)
            navMeshAgent.SetDestination(new Vector3(moveTarget.position.x,0f, moveTarget.position.z));
    }
}
