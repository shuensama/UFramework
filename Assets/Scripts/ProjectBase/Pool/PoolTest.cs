using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class PoolTest : MonoBehaviour
{
    private ObjectPool<GameObject> objectPool;

    public void Start()
    {
        Func<GameObject> objectCreator = () => { return Instantiate(Resources.Load<GameObject>("Bullet")); };
        UnityAction<GameObject> OnGet = (obj) => { obj.SetActive(true); StartCoroutine(DelayRelease<GameObject>(objectPool, obj,1)); };
        UnityAction<GameObject> OnRelease = (obj) => { obj.SetActive(false); };
        objectPool = new ObjectPool<GameObject>(objectCreator, OnGet, OnRelease);
    }
    public void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            objectPool.Get();
        }
    }
    public void Test()
    {

        
    }

    public IEnumerator DelayRelease<T>(ObjectPool<T> objectPool, T obj,float waitForSeconds) where T : new()
    {
        yield return new WaitForSeconds(waitForSeconds);
        objectPool.Release(obj);
    }
}