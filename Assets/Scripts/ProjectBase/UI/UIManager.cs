using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoSingletonBase<UIManager>
{
    private UILayer uILayer;
    
    protected override void Awake()
    {
        base.Awake();
        Initialize();
    }
    private void Initialize()
    {
        uILayer = new PanelLayer();
    }

    public void RegisterUI(string uiId, IUIControl ui)
    {
        uILayer.RegisterUI(uiId, ui);
    }
    public void UnRegisterUI<TUILayer>(string uiId) where TUILayer : ILayer
    {
        uILayer.UnRegisterUI(uiId);
    }

    public void ShowUIById<TUILayer>(string uiId) where TUILayer : ILayer
    {
        uILayer.ShowUIById(uiId);
    }
    public void ShowUIById<TUILayer,TUIProperties>(string uiId,TUIProperties properties) where TUILayer : ILayer where TUIProperties : IUIProperties
    {
        uILayer.ShowUIById(uiId, properties);
    }
    public void HideUIById<TUILayer>(string uiId) where TUILayer : ILayer
    {
        uILayer.HideUIById(uiId);
    }

    public void HideAllUI()
    {
        uILayer.HideAllUI();
    }
    public void HideAllUI<TUILayer>() where TUILayer : ILayer
    {
        uILayer.HideAllUI();
    }
}
