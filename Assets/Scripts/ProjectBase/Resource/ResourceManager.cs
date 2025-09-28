using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class ResourceManager : SingletonBase<ResourceManager>
{
    public T Load<T>(string path) where T : Object
    {
        T resource = Resources.Load<T>(path);

        if(resource is GameObject)
            return GameObject.Instantiate(resource);
        return resource;
    }
    
    public void LoadAsync<T>(string path,UnityAction<T> onResourceLoaded) where T :Object
    {
        MonoManager.Instance.StartCoroutine(LoadAsyncReally<T>(path, onResourceLoaded));
    }

    IEnumerator LoadAsyncReally<T>(string path, UnityAction<T> onResourceLoaded) where T :Object
    {
        ResourceRequest resourceRequest = Resources.LoadAsync<T>(path);
        yield return resourceRequest;
        if (resourceRequest.asset is GameObject)
        {
            T gameObject = GameObject.Instantiate(resourceRequest.asset) as T;
            onResourceLoaded?.Invoke(gameObject);
        }
        onResourceLoaded?.Invoke(resourceRequest.asset as T);

    }
}
