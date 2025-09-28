using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// 给未继承MonoBehavior的类提供Update方法以及协程的调用
/// </summary>
public class MonoManager : MonoAutoSingletonBase<MonoManager>
{
    public event UnityAction OnUpdate;

    // Update is called once per frame
    void Update()
    {
        OnUpdate?.Invoke();
    }

    public void AddUpdateListener(UnityAction onUpdate)
    {
        OnUpdate += onUpdate;
    }
}
