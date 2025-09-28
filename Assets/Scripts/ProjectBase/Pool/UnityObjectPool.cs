using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// ÄÚ´æ³Ø»ùÀà
/// </summary>
/// <typeparam name="T"></typeparam>
public class UnityObjectPool<T>
{
    public string PoolName;
    public GameObject PoolHandler;
    public bool IsAutoRelease = false;
    public float AutoReleaseTime = 1.0f;

    private readonly Stack<T> stack = new Stack<T>();
    private readonly UnityAction<T> actionOnGet;
    private readonly UnityAction<T> actionOnRelease;

    public int countAll { get; private set; }
    public int countActive { get { return countAll - countInactive; } }
    public int countInactive { get { return stack.Count; } }

    public UnityObjectPool(string poolName,GameObject poolHandler,UnityAction<T> actionOnGet, UnityAction<T> actionOnRelease, 
        bool isAutoRelease = false, float autoReleaseTime = 1.0f)
    {
        PoolName = poolName;
        PoolHandler = poolHandler;
        this.actionOnGet = actionOnGet;
        this.actionOnRelease = actionOnRelease;
        IsAutoRelease = isAutoRelease;
        AutoReleaseTime = autoReleaseTime;
    }

    
    public virtual T ObjectCreator()
    {
        return default(T);
    }

    public virtual void OnGet(T element)
    {

    }
    public virtual void OnRelease(T element)
    {

    }

    public T Get()
    {
        T element;
        if (stack.Count == 0)
        {
            element = ObjectCreator();
            countAll++;
        }
        else
        {
            element = stack.Pop();
        }

        OnGet(element);
        actionOnGet?.Invoke(element);
        if (IsAutoRelease)
        {
            MonoManager.Instance.StartCoroutine(DelayRelease(element));
        }
        return element;
    }

    public void Release(T element)
    {
        if (stack.Count > 0 && ReferenceEquals(stack.Peek(), element))
            Debug.LogError("Internal error. Trying to destroy object that is already released to pool.");

        OnRelease(element);
        actionOnRelease?.Invoke(element);

        stack.Push(element);
    }
    IEnumerator DelayRelease(T element)
    {
        yield return new WaitForSeconds(AutoReleaseTime);
        Release(element);
    }
    public void Clear()
    {
        stack.Clear();
    }
}
