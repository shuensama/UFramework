using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoSingletonBase<UIManager>
{
    [SerializeField]
    private UIRenderLayerMap uiRenderLayerMap;
    [SerializeField]
    private PanelLayer panelLayer;
    [SerializeField]
    private WindowLayer windowLayer;

    private Dictionary<Type, ILayer> uiLayers;

    private Canvas mainCanvas;
    private GraphicRaycaster graphicRaycaster;

    protected override void Awake()
    {
        base.Awake();
        Initialize();
    }
    private void Initialize()
    {
        if(panelLayer == null)
        {
            panelLayer = GetComponentInChildren<PanelLayer>();
            if (panelLayer == null)
                Debug.LogError("[UIManager] UI Manager lacks Panel Layer!");
        }
        if (windowLayer == null)
        {
            windowLayer = GetComponentInChildren<WindowLayer>();
            if (panelLayer == null)
                Debug.LogError("[UIManager] UI Frame lacks Window Layer!");
        }

        windowLayer.RequestUIBlock += BlockUI;
        windowLayer.RequestUIUnblock += UnblockUI;

        uiLayers = new Dictionary<Type, ILayer>() 
        { 
            {typeof(PanelLayer), panelLayer },
            {typeof(WindowLayer), windowLayer },
        };

        
        mainCanvas = GetComponent<Canvas>();
        graphicRaycaster = GetComponent<GraphicRaycaster>();
    }
    public ILayer GetLayer<TUILayer>()  where TUILayer:ILayer
    {
        return uiLayers[typeof(TUILayer)];
    }
    public void RegisterUI<TUILayer>(string uiId, IUIControl ui) where TUILayer : ILayer 
    {
        GetLayer<TUILayer>().RegisterUI(uiId, ui);
        SetUIToRenderLayer<TUILayer>(ui);
    }
    public void UnRegisterUI<TUILayer>(string uiId) where TUILayer : ILayer
    {
        GetLayer<TUILayer>().UnRegisterUI(uiId);
    }
    public void SetUIToRenderLayer<TUILayer>(IUITransform ui) where TUILayer : ILayer
    {
        int renderPriority = GetLayer<TUILayer>().GetUIRenderPriority(ui);
        UIRenderLayer renderLayer = GetUIRenderLayer(renderPriority);
        renderLayer.SetUIParentToThisLayer(ui);
    }
    public void ShowUIById<TUILayer>(string uiId) where TUILayer : ILayer
    {
        GetLayer<TUILayer>().ShowUIById(uiId);
    }
    public void ShowUIById<TUILayer,TUIProperties>(string uiId,TUIProperties properties) where TUILayer : ILayer where TUIProperties : IUIProperties
    {
        GetLayer<TUILayer>().ShowUIById(uiId, properties);
    }
    public void HideUIById<TUILayer>(string uiId) where TUILayer : ILayer
    {
        GetLayer<TUILayer>().HideUIById(uiId);
    }

    public void HideAllUI()
    {
        foreach(var layer in uiLayers.Values)
        {
            layer.HideAllUI();
        }
    }
    public void HideAllUI<TUILayer>() where TUILayer : ILayer
    {
        GetLayer<TUILayer>().HideAllUI();
    }
    public UIRenderLayer GetUIRenderLayer(int renderPriority)
    {
        return uiRenderLayerMap.GetUIRenderLayer(renderPriority);
    }
    private void BlockUI()
    {
        if (graphicRaycaster != null)
        {
            graphicRaycaster.enabled = false;
        }
    }
    private void UnblockUI()
    {
        if (graphicRaycaster != null)
        {
            graphicRaycaster.enabled = true;
        }
    }
}
