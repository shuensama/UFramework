using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[Serializable]
public class UIRenderLayerMap 
{
    [SerializeField]
    private List<UIRenderLayer> uiRenderLayers = null;
    private Dictionary<int, UIRenderLayer> uiRenderLayersLookup;
    public UIRenderLayer GetUIRenderLayer(int renderPriority)
    {
        if (uiRenderLayersLookup == null)
            CacheLookup();
        if (uiRenderLayersLookup.ContainsKey(renderPriority))
            return uiRenderLayersLookup[renderPriority];
        else
            Debug.LogError("[UIRenderLayerMap]UI RenderLayerMap doesn't contain this render layer :" + renderPriority);
        return null;
    }

    private void CacheLookup()
    {
        uiRenderLayersLookup = new Dictionary<int, UIRenderLayer>();
        foreach (var layer in uiRenderLayers)
        {
            uiRenderLayersLookup.Add(layer.RenderPriority, layer);
        }
    }
}


[Serializable]
public class UIRenderLayer: IUITransform 
{
    [Tooltip("äÖÈ¾²ãµÄ²ã¼¶")]
    [SerializeField]
    private int renderPriority;
    public int RenderPriority { get => renderPriority; set => renderPriority = value; }
    public string LayerName { get => layerTransform.name; set {  layerTransform.name = value; } }

    [Tooltip("äÖÈ¾²ãµÄ¸¸¶ÔÏó")]
    [SerializeField]
    private Transform layerTransform;
    public Transform UITransform { get => layerTransform; }

    public void SetUIParentToThisLayer(IUITransform uiTransform)
    {
        uiTransform.UITransform.SetParent(UITransform,false);
    }    

}

