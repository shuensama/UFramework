using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MonoAutoSingletonBase<T> : MonoBehaviour where T : MonoAutoSingletonBase<T>
{
    private static T instance;

    /// <summary>
    /// 自动初始化
    /// </summary>
    public static T Instance
    { 
        get
        {
            // 调用时自动添加脚本
            if (instance == null)
            {
                GameObject go = new GameObject();
                go.name = typeof(T).Name;
                instance = go.AddComponent<T>();
                DontDestroyOnLoad(go);
            }

                return instance;
        } 
    }



}
