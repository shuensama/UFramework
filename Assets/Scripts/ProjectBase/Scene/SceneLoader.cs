using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class SceneLoader : SingletonBase<SceneLoader>
{
    public void LoadScene(string sceneName, UnityAction onSceneLoaded)
    {
        SceneManager.LoadScene(sceneName);
        onSceneLoaded?.Invoke();
    }

    public void LoadSceneAsync(string sceneName, UnityAction onSceneLoaded)
    {
        MonoManager.Instance.StartCoroutine(LoadSceneAsyncReally(sceneName,onSceneLoaded));
    }

    IEnumerator LoadSceneAsyncReally(string sceneName, UnityAction onSceneLoaded) 
    {
        AsyncOperation asyncOperation = SceneManager.LoadSceneAsync(sceneName);
        while(!asyncOperation.isDone)
        {
            //Using EventCenter to dispatch loading event
            EventManager.Instance.EventTrigger<float>("Loading Scene", asyncOperation.progress);
            yield return null;
        }
        
        onSceneLoaded?.Invoke();
    }
}



