using System;
using System.Collections;
using System.Collections.Generic;
using System.Xml.Linq;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Pool;

/// <summary>
/// 内存池管理器，提供GameObject的调用方法
/// </summary>
public class PoolManager : SingletonBase<PoolManager>
{ 
    private Dictionary<string, GameObjectPool> gameObjectPoolDic = new Dictionary<string, GameObjectPool>();
    GameObject poolManagerGameObject;
    public PoolManager() 
    {
        poolManagerGameObject = new GameObject("PoolManager");
        GameObject.DontDestroyOnLoad(poolManagerGameObject);
    }
    public void RegisterGameObjectPool(string name, string loadPath, UnityAction<GameObject> actionOnGet, UnityAction<GameObject> actionOnRelease,
        bool isAutoRelease = false, float autoReleaseTime = 1.0f)
    {
        GameObject poolObject = new GameObject(name);
        poolObject.transform.parent = poolManagerGameObject.transform;
        GameObjectPool gameObjectPool = new GameObjectPool(name, loadPath, poolObject, actionOnGet, actionOnRelease, isAutoRelease, autoReleaseTime);
        gameObjectPoolDic.Add(name, gameObjectPool);
    }

    public GameObject Get(string name)
    {
        if (gameObjectPoolDic.ContainsKey(name))
            return gameObjectPoolDic[name].Get();
        return null;
    }
}
