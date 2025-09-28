using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// 重云産贋学
/// </summary>
/// <typeparam name="T">重云</typeparam>
public class MonoComponentPool<T> : UnityObjectPool<T> where T : Behaviour
{
    public MonoComponentPool(string poolName, GameObject poolHandler, UnityAction<T> actionOnGet, UnityAction<T> actionOnRelease, bool isAutoRelease = false, float autoReleaseTime = 1) 
        : base(poolName, poolHandler, actionOnGet, actionOnRelease, isAutoRelease, autoReleaseTime)
    {

    }
    public override T ObjectCreator()
    {
        return PoolHandler.AddComponent<T>();
    }

    public override void OnGet(T monoScript)
    {
        monoScript.enabled = true;  
    }
    public override void OnRelease(T monoScript)
    {
        monoScript.enabled = false;
    }

}
