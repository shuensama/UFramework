using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
public class GameObjectPool : UnityObjectPool<GameObject>
{
    public string LoadPath;

    public GameObjectPool(string poolName, string loadPath,GameObject poolHandler, UnityAction<GameObject> actionOnGet, UnityAction<GameObject> actionOnRelease,
        bool isAutoRelease = false, float autoReleaseTime = 1.0f) 
        :base(poolName, poolHandler, actionOnGet,actionOnRelease,isAutoRelease,autoReleaseTime)
    {
        LoadPath = loadPath;
    }
    public override GameObject ObjectCreator()
    {
        return ResourceManager.Instance.Load<GameObject>(LoadPath + PoolName);
    }

    public override void OnGet(GameObject gameObject)
    {
        gameObject.transform.SetParent(null);
        gameObject.SetActive(true);
    }
    public override void OnRelease(GameObject gameObject)
    {
        gameObject.transform.SetParent(PoolHandler.transform);
        gameObject.SetActive(false);
    }

}
