using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SingletonBase <TSingleton> where TSingleton : SingletonBase<TSingleton>,new()
{
    private static TSingleton instance;

    //单例创建的时机:调用时
    public static TSingleton Instance
    { 
        get 
        {
            if (instance == null)
            {
                instance = new TSingleton();
            }
            return instance;
        } 
    }
    
}

