
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Signals 
{ 
    private static Dictionary<Type,ISignal> signalDic = new Dictionary<Type, ISignal>();

    public Signals()
    {
        signalDic = new Dictionary<Type, ISignal>();
    }

    public static TSignal Get<TSignal>() where TSignal:ISignal,new()
    {
        ISignal signal;
        if(signalDic.TryGetValue(typeof(TSignal),out signal))
        {
            return (TSignal)signal;
        }

        return Register<TSignal>();

    }

    private static TSignal Register<TSignal>() where TSignal : ISignal, new()
    {
        ISignal signal = new TSignal();
        signalDic.Add(typeof(TSignal), signal);
        return (TSignal)signal;
    }
}


public interface ISignal
{
    
}
public abstract class ASignalBase : ISignal
{

}
public abstract class ASignal : ASignalBase
{
    private Action m_Callbacks;

    public void AddListener(Action callback)
    {
#if UNITY_EDITOR
        UnityEngine.Debug.Assert(
            callback.Method.GetCustomAttributes(typeof(System.Runtime.CompilerServices.CompilerGeneratedAttribute),
                inherit: false).Length == 0,
            "Adding anonymous delegates as Signal callbacks is not supported (you wouldn't be able to unregister them later).");
#endif
        m_Callbacks += callback;
    }

    public void RemoveListener(Action callback)
    {
        m_Callbacks -= callback;
    }
    
    public void Dispatch()
    {
        m_Callbacks?.Invoke();
    }
}

public abstract class ASignal<T> : ASignalBase
{
    private Action<T> m_Callbacks;

    public void AddListener(Action<T> callback)
    {
#if UNITY_EDITOR
        UnityEngine.Debug.Assert(
            callback.Method.GetCustomAttributes(typeof(System.Runtime.CompilerServices.CompilerGeneratedAttribute),
                inherit: false).Length == 0,
            "Adding anonymous delegates as Signal callbacks is not supported (you wouldn't be able to unregister them later).");
#endif
        m_Callbacks += callback;
    }

    public void RemoveListener(Action<T> callback)
    {
        m_Callbacks -= callback;
    }

    public void Dispatch(T arg)
    {
        m_Callbacks?.Invoke(arg);
    }
}

public abstract class ASignal<T,U> :ASignalBase
{
     Action<T,U> m_Callbacks;


    public void AddListener(Action<T,U> callback)
    {
#if UNITY_EDITOR
        UnityEngine.Debug.Assert(
            callback.Method.GetCustomAttributes(typeof(System.Runtime.CompilerServices.CompilerGeneratedAttribute),
                inherit: false).Length == 0,
            "Adding anonymous delegates as Signal callbacks is not supported (you wouldn't be able to unregister them later).");
#endif
        m_Callbacks += callback;
    }

    public void RemoveListener(Action<T,U> callback)
    {
        m_Callbacks -= callback;
    }

    public void Dispatch(T arg1,U arg2)
    {
        m_Callbacks?.Invoke(arg1,arg2);
    }
}
