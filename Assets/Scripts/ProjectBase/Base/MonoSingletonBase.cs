using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class MonoSingletonBase<T> : MonoBehaviour where T : MonoSingletonBase<T>
{
    private static T instance;

    public static T Instance {  get { return instance; } }

    /// <summary>
    /// MonoScripts cant use New keyword to initialize.Initialize itself in Awake;
    /// </summary>
    protected virtual void Awake()
    {
        //When create a new Script,it will destroy itself if Scene already has initialized a MonoScript
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }
        instance = this as T;
        DontDestroyOnLoad(gameObject);
       
    }
}
