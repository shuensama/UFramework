using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Device;
using UnityEngine.UIElements;

public interface ILayer
{
    void RegisterUI(string uiId,IUIControl ui);
    void UnRegisterUI(string uiId);
    void ShowUI(IUIControl ui);
    void ShowUI<TUIProperties>(IUIControl ui, TUIProperties properties) where TUIProperties : IUIProperties;
    void ShowUIById(string uiId);
    void ShowUIById<TUIProperties>(string uiId, TUIProperties properties) where TUIProperties : IUIProperties;
    void HideUI(IUIControl ui);
    void HideUIById(string uiId);
    void HideAllUI();
    int GetUIRenderPriority(IUITransform ui);
}

public abstract class UILayer<TUIController> : MonoBehaviour , ILayer
    where TUIController : IUIControl 
{ 
    protected Dictionary<string, IUIControl> registeredUIs;

    private void Awake()
    {
        Initialize();
    }
    public virtual void Initialize()
    {
        registeredUIs = new Dictionary<string, IUIControl>();
    }

    public virtual void ShowUI<TUIProperties>(IUIControl ui, TUIProperties properties) where TUIProperties : IUIProperties
    {
        ui.Show(properties);
    }
    public virtual void ShowUI(IUIControl ui)
    {
        ui.Show();
    }

    public virtual void HideUI(IUIControl ui)
    {
   
        ui.Hide();
    }
    public virtual void HideAllUI()
    {
        foreach (var ui in registeredUIs.Values)
            HideUI(ui);
    }
    public void ShowUIById<TUIProperties>(string uiId, TUIProperties properties) where TUIProperties: IUIProperties
    {
        if (IsUIRegistered(uiId))
        {
            ShowUI(registeredUIs[uiId], properties);
        }
        else
        {
            Debug.LogError("[AUILayerController] UI controller not registered for id: " + uiId);
        }
    }
    public void ShowUIById(string uiId)
    {
        if (IsUIRegistered(uiId))
        {
            ShowUI(registeredUIs[uiId]);
        }
        else
        {
            Debug.LogError("[AUILayerController] UI controller not registered for id: " + uiId);
        }
    }

    public void HideUIById(string uiId)
    {
        if (IsUIRegistered(uiId))
        {
            HideUI(registeredUIs[uiId]);
        }
        else
        {
            Debug.LogError("[AUILayerController] UI controller not registered for id: " + uiId);
        }
    }


    public void RegisterUI(string uiId, IUIControl ui)
    {
        if (!IsUIRegistered(uiId))
        {
            //注册时，传入函数的id将赋值给Controller的Id属性
            ProcessUIRegister(uiId, (TUIController)ui);

            SetUIRenderPriority((TUIController)ui);
        }
        else
        {
            Debug.LogError("[AUILayerController] UI controller already registered for id: " + uiId);
        }
    }
    public abstract int GetUIRenderPriority(IUITransform ui);
    protected abstract void SetUIRenderPriority(TUIController ui);

    private bool IsUIRegistered(string uiId)
    {
        return registeredUIs.ContainsKey(uiId);
    }

    protected virtual void ProcessUIRegister(string uiId, TUIController ui)
    {
        ui.UIId = uiId;
        registeredUIs.Add(uiId, ui);
        ui.ActionOnUIDestroyed += OnUIDestroyed;
    }
    

    public virtual void OnUIDestroyed(IUIControl ui)
    {
        UnRegisterUI((TUIController)ui);
    }

    public void UnRegisterUI(string uiId)
    {
        if (IsUIRegistered(uiId))
        {
            ProcessUIUnregister((TUIController)registeredUIs[uiId]);
        }
        else
        {
            Debug.LogError("[AUILayerController] UI controller not registered for id: " + uiId);
        }
    }
    public void UnRegisterUI(IUIControl ui)
    {
        if (IsUIRegistered(ui.UIId))
        {
            ProcessUIUnregister((TUIController)ui);
        }
        else
        {
            Debug.LogError("[AUILayerController] UI controller not registered for id: " + ui.UIId);
        }
    }

    protected virtual void ProcessUIUnregister(TUIController ui)
    {
        ui.ActionOnUIDestroyed -= OnUIDestroyed;
        registeredUIs.Remove(ui.UIId);
    }



}


