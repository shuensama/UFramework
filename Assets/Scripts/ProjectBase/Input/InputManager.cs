using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InputManager : SingletonBase<InputManager>
{
    public InputManager()
    {
        MonoManager.Instance.AddUpdateListener(OnUpdate);
    }

    public void OnUpdate()
    {

    }
}
