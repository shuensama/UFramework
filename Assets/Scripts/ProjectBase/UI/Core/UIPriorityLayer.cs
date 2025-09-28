using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class UILayerPriorityMap<TLayerPriority> 
{
    [Tooltip("自定义优先级到渲染优先级的映射")]
    [SerializeField]
    private List<PriorityLayer<TLayerPriority>> priorityMap = null;

    Dictionary<TLayerPriority, PriorityLayer<TLayerPriority>> priorityMapLookup;

    public int LayerPriorityToRenderPriority(TLayerPriority layerPriority)
    {
        if (priorityMapLookup == null)
            CacheLookup();
        return priorityMapLookup[layerPriority].RenderPriority;
    }
    private void CacheLookup()
    {
        priorityMapLookup = new Dictionary<TLayerPriority, PriorityLayer<TLayerPriority>>();
        foreach (var pair in priorityMap)
        {
            priorityMapLookup.Add(pair.LayerPriority, pair);
        }
    }
}

[Serializable]
public class PriorityLayer<TLayerPriority> : IUIRenderPriority
{
    [Tooltip("面板层自定义的优先级")]
    [SerializeField]
    private TLayerPriority layerPriority;

    [Tooltip("面板层自定义优先级所对应的渲染优先级")]
    [SerializeField]
    private int renderPriority;

    public TLayerPriority LayerPriority { get => layerPriority; set => layerPriority = value; }
    public int RenderPriority { get => renderPriority; set => renderPriority = value; }

}
