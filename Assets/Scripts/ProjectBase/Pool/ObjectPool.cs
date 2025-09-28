using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// 缓存池的一个示例代码
/// </summary>
/// <typeparam name="T"></typeparam>
public class ObjectPool<T> 
{
    private readonly Stack<T> m_Stack = new Stack<T>();
    private readonly UnityAction<T> m_ActionOnGet;
    private readonly UnityAction<T> m_ActionOnRelease;
    private readonly Func<T> m_ObjectCreator;

    public int countAll { get; private set; }
    public int countActive { get { return countAll - countInactive; } }
    public int countInactive { get { return m_Stack.Count; } }

    public ObjectPool(Func<T> ObjectCreator, UnityAction<T> actionOnGet, UnityAction<T> actionOnRelease)
    {
        m_ObjectCreator = ObjectCreator;
        m_ActionOnGet = actionOnGet;
        m_ActionOnRelease = actionOnRelease;
    }

    public T Get()
    {
        T element;
        if (m_Stack.Count == 0)
        {
            if(m_ObjectCreator == null)
                element = default(T);
            else
                element = m_ObjectCreator(); 
            countAll++;
        }
        else
        {
            element = m_Stack.Pop();
        }

        m_ActionOnGet?.Invoke(element);

        return element;
    }

    public void Release(T element)
    {
        if (m_Stack.Count > 0 && ReferenceEquals(m_Stack.Peek(), element))
            Debug.LogError("Internal error. Trying to destroy object that is already released to pool.");
        m_ActionOnRelease?.Invoke(element);
        m_Stack.Push(element);
    }

    public void Clear()
    {
        m_Stack.Clear();
    }
}
